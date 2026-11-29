using System.Diagnostics;

namespace API
{
    public partial class Form1 : Form
    {
        private static readonly Color Verde = Color.FromArgb(22, 163, 74);
        private static readonly Color Vermelho = Color.FromArgb(220, 38, 38);
        private static readonly Color Azul = Color.FromArgb(37, 99, 235);
        private static readonly Color Desligado = Color.FromArgb(203, 213, 225);

        private SessaoCaptura? sessao;

        public Form1()
        {
            InitializeComponent();
            notifyIcon.Icon = SystemIcons.Information;
            txtPasta.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "RegistroDeTela");
            toolTip.SetToolTip(btnEnviar, "Envia pelo servidor do Gmail usando a senha de app.");
            toolTip.SetToolTip(btnGmail, "Abre o Gmail no navegador já preenchido. Não precisa de senha, é só anexar o .zip.");

            var config = ConfiguracaoLocal.Carregar();
            txtEmail.Text = config.Email;
            txtSenha.Text = config.SenhaApp;
            chkLembrar.Checked = config.SenhaApp.Length > 0;

            AtualizarBotoes();
        }

        private bool Capturando => sessao != null && sessao.Ativa;

        private void Form1_Load(object sender, EventArgs e) => AjustarUltimaColuna();

        private void lvCapturas_Resize(object sender, EventArgs e) => AjustarUltimaColuna();

        private void AjustarUltimaColuna()
        {
            int resto = lvCapturas.ClientSize.Width - colHorario.Width - colPrograma.Width;
            if (resto > 80)
                colJanela.Width = resto;
        }

        private void picPrevia_Paint(object sender, PaintEventArgs e)
        {
            if (picPrevia.Image != null) return;

            string texto = sessao == null
                ? "As capturas aparecem aqui depois que a sessão começar"
                : "Clique em uma captura da lista para ver a imagem";
            TextRenderer.DrawText(e.Graphics, texto, Font, picPrevia.ClientRectangle, Color.Gray,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        private void btnPasta_Click(object sender, EventArgs e)
        {
            using var dialogo = new FolderBrowserDialog
            {
                Description = "Escolha onde as sessões de captura serão salvas",
                UseDescriptionForTitle = true,
                SelectedPath = txtPasta.Text
            };
            if (dialogo.ShowDialog(this) == DialogResult.OK)
                txtPasta.Text = dialogo.SelectedPath;
        }

        private void chkConsentimento_CheckedChanged(object sender, EventArgs e) => AtualizarBotoes();

        private void chkLembrar_CheckedChanged(object sender, EventArgs e)
        {
            if (!chkLembrar.Checked)
                ConfiguracaoLocal.EsquecerSenha();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (!chkConsentimento.Checked) return;

            try
            {
                sessao = new SessaoCaptura(txtPasta.Text, (int)numIntervalo.Value);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Avisar("Não consegui criar a pasta da sessão:\n" + ex.Message);
                return;
            }

            lvCapturas.Items.Clear();
            TrocarPrevia(null);

            timerCaptura.Interval = sessao.IntervaloSegundos * 1000;
            timerCaptura.Start();

            notifyIcon.Visible = true;
            notifyIcon.ShowBalloonTip(3000, "Registro de Tela",
                $"Capturando a tela a cada {sessao.IntervaloSegundos}s. Clique em Parar para encerrar.", ToolTipIcon.Info);

            AtualizarBotoes();
            FazerCaptura();
        }

        private void timerCaptura_Tick(object sender, EventArgs e) => FazerCaptura();

        private void FazerCaptura()
        {
            if (!Capturando) return;

            try
            {
                RegistroCaptura registro = sessao!.Capturar();

                var item = new ListViewItem(registro.Horario.ToString("HH:mm:ss")) { Tag = registro, Checked = true };
                item.SubItems.Add(registro.Programa);
                item.SubItems.Add(registro.Janela);
                lvCapturas.Items.Add(item);
                item.EnsureVisible();
                AjustarUltimaColuna();

                if (lvCapturas.SelectedItems.Count == 0)
                    TrocarPrevia(registro);

                Text = $"Registro de Tela - gravando ({sessao.Capturas.Count})";
                lblStatus.Text = $"Gravando desde {sessao.Inicio:HH:mm:ss}. Última captura: {registro.Arquivo}";
                lblContagem.Text = $"{sessao.Capturas.Count} capturas";
                if (sessao.Capturas.Count == 1) AtualizarBotoes();
            }
            catch (Exception ex)
            {
                PararSessao();
                Avisar("A captura falhou e a sessão foi encerrada:\n" + ex.Message);
            }
        }

        private void btnParar_Click(object sender, EventArgs e) => PararSessao();

        private void PararSessao()
        {
            timerCaptura.Stop();
            if (sessao == null || !sessao.Ativa) return;

            sessao.Encerrar();
            notifyIcon.Visible = false;
            Text = "Registro de Tela";
            lblStatus.Text = $"Sessão encerrada: {sessao.Capturas.Count} captura(s) em {sessao.Duracao():hh\\:mm\\:ss}.";
            AtualizarBotoes();
        }

        private void btnAbrirPasta_Click(object sender, EventArgs e)
        {
            if (sessao != null && Directory.Exists(sessao.Pasta))
                Process.Start("explorer.exe", sessao.Pasta);
        }

        private void lvCapturas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvCapturas.SelectedItems.Count > 0)
                TrocarPrevia((RegistroCaptura)lvCapturas.SelectedItems[0].Tag!);
        }

        private void TrocarPrevia(RegistroCaptura? registro)
        {
            Image? antiga = picPrevia.Image;
            picPrevia.Image = null;
            antiga?.Dispose();

            if (registro == null || !File.Exists(registro.Caminho))
            {
                lblPrevia.Text = "Pré-visualização";
                picPrevia.Invalidate();
                return;
            }

            using var original = Image.FromFile(registro.Caminho);
            picPrevia.Image = new Bitmap(original);
            lblPrevia.Text = $"Pré-visualização - {registro.Arquivo}";
        }

        private bool PrepararEnvio(out List<RegistroCaptura> escolhidas)
        {
            escolhidas = new List<RegistroCaptura>();

            if (sessao == null || sessao.Capturas.Count == 0)
            {
                Avisar("Ainda não há capturas para enviar.");
                return false;
            }

            escolhidas = chkSomenteMarcadas.Checked
                ? lvCapturas.CheckedItems.Cast<ListViewItem>().Select(i => (RegistroCaptura)i.Tag!).ToList()
                : sessao.Capturas.ToList();

            if (escolhidas.Count == 0)
            {
                Avisar("Nenhuma captura está marcada na lista.");
                return false;
            }

            if (Capturando)
            {
                var resposta = MessageBox.Show(this, "A sessão ainda está capturando. Parar agora e enviar?",
                    "Registro de Tela", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resposta != DialogResult.Yes)
                    return false;
                PararSessao();
            }

            return true;
        }

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            string gmail = txtEmail.Text.Trim();
            if (!gmail.Contains('@') || string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                Avisar("Para enviar direto, preencha o seu Gmail e a senha de app.\n\n" +
                       "Se não quiser usar senha, clique em \"Abrir no Gmail\".");
                return;
            }

            string senhaLimpa = txtSenha.Text.Replace(" ", "");
            if (senhaLimpa.Length != 16 || !senhaLimpa.All(char.IsLetter))
            {
                Avisar($"A senha digitada tem {senhaLimpa.Length} caracteres, então não é uma senha de app.\n\n" +
                       "A senha de app do Google tem sempre 16 letras (ex.: abcd efgh ijkl mnop) e é criada em " +
                       "myaccount.google.com/apppasswords, com a verificação em duas etapas ativada.\n\n" +
                       "A senha normal da conta o Gmail não aceita. Se preferir, use \"Abrir no Gmail\".");
                txtSenha.Focus();
                txtSenha.SelectAll();
                return;
            }

            if (!PrepararEnvio(out var escolhidas)) return;

            SessaoCaptura atual = sessao!;
            Ocupado(true);
            try
            {
                lblStatus.Text = $"Compactando {escolhidas.Count} captura(s)...";
                string zip = await Task.Run(() => RelatorioEmail.Compactar(atual, escolhidas));

                lblStatus.Text = $"Enviando {new FileInfo(zip).Length / 1048576.0:F1} MB para {gmail}...";
                await RelatorioEmail.EnviarAsync(gmail, txtSenha.Text, atual, escolhidas, zip);

                new ConfiguracaoLocal { Email = gmail, SenhaApp = chkLembrar.Checked ? txtSenha.Text : "" }.Salvar();

                lblStatus.Text = $"Relatório enviado para {gmail} às {DateTime.Now:HH:mm}.";
                MessageBox.Show(this, "Relatório enviado.", "Registro de Tela", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FalhaEnvioEmail ex)
            {
                lblStatus.Text = "O envio falhou.";
                Avisar(ex.Message);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "O envio falhou.";
                Avisar(ex.Message);
            }
            finally
            {
                Ocupado(false);
            }
        }

        private async void btnGmail_Click(object sender, EventArgs e)
        {
            if (!PrepararEnvio(out var escolhidas)) return;

            SessaoCaptura atual = sessao!;
            string gmail = txtEmail.Text.Trim();
            Ocupado(true);
            try
            {
                lblStatus.Text = $"Compactando {escolhidas.Count} captura(s)...";
                string zip = await Task.Run(() => RelatorioEmail.Compactar(atual, escolhidas));

                RelatorioEmail.AbrirNoGmail(gmail, atual, escolhidas, zip);

                if (gmail.Contains('@'))
                    new ConfiguracaoLocal { Email = gmail, SenhaApp = chkLembrar.Checked ? txtSenha.Text : "" }.Salvar();

                lblStatus.Text = "Gmail aberto no navegador. Arraste o .zip selecionado no Explorer para o e-mail e clique em Enviar.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Não foi possível preparar o e-mail.";
                Avisar(ex.Message);
            }
            finally
            {
                Ocupado(false);
            }
        }

        private void Ocupado(bool sim)
        {
            UseWaitCursor = sim;
            btnEnviar.Enabled = btnGmail.Enabled = !sim;
            if (!sim) AtualizarBotoes();
        }

        private void Avisar(string texto) =>
            MessageBox.Show(this, texto, "Registro de Tela", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void AtualizarBotoes()
        {
            bool capturando = Capturando;
            bool temCapturas = sessao != null && sessao.Capturas.Count > 0;

            btnIniciar.Enabled = !capturando && chkConsentimento.Checked;
            btnParar.Enabled = capturando;
            numIntervalo.Enabled = !capturando;
            btnPasta.Enabled = !capturando;
            chkConsentimento.Enabled = !capturando;
            btnAbrirPasta.Enabled = sessao != null;
            btnEnviar.Enabled = temCapturas;
            btnGmail.Enabled = temCapturas;

            btnIniciar.BackColor = btnIniciar.Enabled ? Verde : Desligado;
            btnParar.BackColor = btnParar.Enabled ? Vermelho : Desligado;
            btnEnviar.BackColor = btnEnviar.Enabled ? Azul : Desligado;
            foreach (var botao in new[] { btnGmail, btnAbrirPasta, btnPasta })
            {
                botao.ForeColor = botao.Enabled ? Azul : Desligado;
                botao.FlatAppearance.BorderColor = botao.Enabled ? Azul : Desligado;
            }
            lblContagem.Text = $"{sessao?.Capturas.Count ?? 0} capturas";
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            PararSessao();
            picPrevia.Image?.Dispose();
        }
    }
}
