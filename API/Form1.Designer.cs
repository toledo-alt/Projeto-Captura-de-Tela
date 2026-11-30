namespace API
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlTopo = new Panel();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            grpSessao = new GroupBox();
            btnParar = new Button();
            btnIniciar = new Button();
            chkConsentimento = new CheckBox();
            btnPasta = new Button();
            txtPasta = new TextBox();
            lblPasta = new Label();
            numIntervalo = new NumericUpDown();
            lblIntervalo = new Label();
            grpEmail = new GroupBox();
            linkSenhaApp = new LinkLabel();
            btnEnviar = new Button();
            chkSomenteMarcadas = new CheckBox();
            chkLembrar = new CheckBox();
            txtSenha = new TextBox();
            lblSenha = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            btnAbrirPasta = new Button();
            lblCapturas = new Label();
            lvCapturas = new ListView();
            colHorario = new ColumnHeader();
            colPrograma = new ColumnHeader();
            colJanela = new ColumnHeader();
            lblPrevia = new Label();
            picPrevia = new PictureBox();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblContagem = new ToolStripStatusLabel();
            timerCaptura = new System.Windows.Forms.Timer(components);
            notifyIcon = new NotifyIcon(components);
            toolTip = new ToolTip(components);
            pnlTopo.SuspendLayout();
            grpSessao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numIntervalo).BeginInit();
            grpEmail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPrevia).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();

            pnlTopo.BackColor = Color.FromArgb(30, 41, 59);
            pnlTopo.Controls.Add(lblSubtitulo);
            pnlTopo.Controls.Add(lblTitulo);
            pnlTopo.Dock = DockStyle.Top;
            pnlTopo.Location = new Point(0, 0);
            pnlTopo.Name = "pnlTopo";
            pnlTopo.Size = new Size(900, 60);
            pnlTopo.TabIndex = 0;

            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 14F);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(12, 6);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(147, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Captura de Tela";

            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitulo.Location = new Point(14, 34);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(380, 17);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Captura a tela em intervalos e envia o relatório para o seu e-mail";

            grpSessao.Controls.Add(btnParar);
            grpSessao.Controls.Add(btnIniciar);
            grpSessao.Controls.Add(chkConsentimento);
            grpSessao.Controls.Add(btnPasta);
            grpSessao.Controls.Add(txtPasta);
            grpSessao.Controls.Add(lblPasta);
            grpSessao.Controls.Add(numIntervalo);
            grpSessao.Controls.Add(lblIntervalo);
            grpSessao.BackColor = Color.White;
            grpSessao.ForeColor = Color.FromArgb(30, 41, 59);
            grpSessao.Location = new Point(12, 72);
            grpSessao.Name = "grpSessao";
            grpSessao.Size = new Size(280, 207);
            grpSessao.TabIndex = 1;
            grpSessao.TabStop = false;
            grpSessao.Text = "Sessão";

            lblIntervalo.AutoSize = true;
            lblIntervalo.Location = new Point(12, 30);
            lblIntervalo.Name = "lblIntervalo";
            lblIntervalo.Size = new Size(140, 17);
            lblIntervalo.TabIndex = 0;
            lblIntervalo.Text = "Intervalo (segundos):";

            numIntervalo.Location = new Point(176, 27);
            numIntervalo.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            numIntervalo.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numIntervalo.Name = "numIntervalo";
            numIntervalo.Size = new Size(92, 25);
            numIntervalo.TabIndex = 1;
            numIntervalo.Value = new decimal(new int[] { 30, 0, 0, 0 });

            lblPasta.AutoSize = true;
            lblPasta.Location = new Point(12, 62);
            lblPasta.Name = "lblPasta";
            lblPasta.Size = new Size(70, 17);
            lblPasta.TabIndex = 2;
            lblPasta.Text = "Salvar em:";

            txtPasta.Location = new Point(12, 82);
            txtPasta.Name = "txtPasta";
            txtPasta.ReadOnly = true;
            txtPasta.Size = new Size(218, 25);
            txtPasta.TabIndex = 3;

            btnPasta.BackColor = Color.White;
            btnPasta.Cursor = Cursors.Hand;
            btnPasta.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            btnPasta.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            btnPasta.FlatStyle = FlatStyle.Flat;
            btnPasta.ForeColor = Color.FromArgb(37, 99, 235);
            btnPasta.Location = new Point(234, 81);
            btnPasta.Name = "btnPasta";
            btnPasta.Size = new Size(34, 27);
            btnPasta.TabIndex = 4;
            btnPasta.Text = "...";
            btnPasta.UseVisualStyleBackColor = false;
            btnPasta.Click += btnPasta_Click;

            chkConsentimento.AutoSize = true;
            chkConsentimento.Location = new Point(12, 124);
            chkConsentimento.Name = "chkConsentimento";
            chkConsentimento.Size = new Size(229, 21);
            chkConsentimento.TabIndex = 5;
            chkConsentimento.Text = "Autorizo a captura da minha tela";
            chkConsentimento.UseVisualStyleBackColor = true;
            chkConsentimento.CheckedChanged += chkConsentimento_CheckedChanged;

            btnIniciar.Cursor = Cursors.Hand;
            btnIniciar.FlatAppearance.BorderSize = 0;
            btnIniciar.FlatStyle = FlatStyle.Flat;
            btnIniciar.Font = new Font("Segoe UI Semibold", 9.75F);
            btnIniciar.ForeColor = Color.White;
            btnIniciar.Location = new Point(12, 161);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(125, 34);
            btnIniciar.TabIndex = 6;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Click += btnIniciar_Click;

            btnParar.Cursor = Cursors.Hand;
            btnParar.FlatAppearance.BorderSize = 0;
            btnParar.FlatStyle = FlatStyle.Flat;
            btnParar.Font = new Font("Segoe UI Semibold", 9.75F);
            btnParar.ForeColor = Color.White;
            btnParar.Location = new Point(143, 161);
            btnParar.Name = "btnParar";
            btnParar.Size = new Size(125, 34);
            btnParar.TabIndex = 7;
            btnParar.Text = "Parar";
            btnParar.UseVisualStyleBackColor = false;
            btnParar.Click += btnParar_Click;

            grpEmail.Controls.Add(linkSenhaApp);
            grpEmail.Controls.Add(btnEnviar);
            grpEmail.Controls.Add(chkSomenteMarcadas);
            grpEmail.Controls.Add(chkLembrar);
            grpEmail.Controls.Add(txtSenha);
            grpEmail.Controls.Add(lblSenha);
            grpEmail.Controls.Add(txtEmail);
            grpEmail.Controls.Add(lblEmail);
            grpEmail.BackColor = Color.White;
            grpEmail.ForeColor = Color.FromArgb(30, 41, 59);
            grpEmail.Location = new Point(12, 287);
            grpEmail.Name = "grpEmail";
            grpEmail.Size = new Size(280, 226);
            grpEmail.TabIndex = 2;
            grpEmail.TabStop = false;
            grpEmail.Text = "Relatório por e-mail";

            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(12, 28);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(46, 17);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Gmail:";

            txtEmail.Location = new Point(12, 48);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "voce@gmail.com";
            txtEmail.Size = new Size(256, 25);
            txtEmail.TabIndex = 1;

            lblSenha.AutoSize = true;
            lblSenha.Location = new Point(12, 80);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(91, 17);
            lblSenha.TabIndex = 2;
            lblSenha.Text = "Senha de app:";

            linkSenhaApp.ActiveLinkColor = Color.FromArgb(29, 78, 216);
            linkSenhaApp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            linkSenhaApp.AutoSize = true;
            linkSenhaApp.LinkBehavior = LinkBehavior.HoverUnderline;
            linkSenhaApp.LinkColor = Color.FromArgb(37, 99, 235);
            linkSenhaApp.Location = new Point(193, 80);
            linkSenhaApp.Name = "linkSenhaApp";
            linkSenhaApp.Size = new Size(75, 17);
            linkSenhaApp.TabIndex = 8;
            linkSenhaApp.TabStop = true;
            linkSenhaApp.Text = "Como criar?";
            linkSenhaApp.TextAlign = ContentAlignment.TopRight;
            linkSenhaApp.LinkClicked += linkSenhaApp_LinkClicked;

            txtSenha.Location = new Point(12, 100);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(256, 25);
            txtSenha.TabIndex = 3;
            txtSenha.UseSystemPasswordChar = true;

            chkLembrar.AutoSize = true;
            chkLembrar.Location = new Point(12, 132);
            chkLembrar.Name = "chkLembrar";
            chkLembrar.Size = new Size(236, 21);
            chkLembrar.TabIndex = 4;
            chkLembrar.Text = "Lembrar a senha neste computador";
            chkLembrar.UseVisualStyleBackColor = true;
            chkLembrar.CheckedChanged += chkLembrar_CheckedChanged;

            chkSomenteMarcadas.AutoSize = true;
            chkSomenteMarcadas.Location = new Point(12, 156);
            chkSomenteMarcadas.Name = "chkSomenteMarcadas";
            chkSomenteMarcadas.Size = new Size(214, 21);
            chkSomenteMarcadas.TabIndex = 5;
            chkSomenteMarcadas.Text = "Enviar só as capturas marcadas";
            chkSomenteMarcadas.UseVisualStyleBackColor = true;

            btnEnviar.Cursor = Cursors.Hand;
            btnEnviar.FlatAppearance.BorderSize = 0;
            btnEnviar.FlatStyle = FlatStyle.Flat;
            btnEnviar.Font = new Font("Segoe UI Semibold", 9.75F);
            btnEnviar.ForeColor = Color.White;
            btnEnviar.Location = new Point(12, 184);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(256, 32);
            btnEnviar.TabIndex = 6;
            btnEnviar.Text = "Enviar relatório";
            btnEnviar.UseVisualStyleBackColor = false;
            btnEnviar.Click += btnEnviar_Click;

            btnAbrirPasta.BackColor = Color.White;
            btnAbrirPasta.Cursor = Cursors.Hand;
            btnAbrirPasta.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            btnAbrirPasta.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            btnAbrirPasta.FlatStyle = FlatStyle.Flat;
            btnAbrirPasta.ForeColor = Color.FromArgb(37, 99, 235);
            btnAbrirPasta.Location = new Point(12, 523);
            btnAbrirPasta.Name = "btnAbrirPasta";
            btnAbrirPasta.Size = new Size(280, 32);
            btnAbrirPasta.TabIndex = 3;
            btnAbrirPasta.Text = "Abrir pasta da sessão";
            btnAbrirPasta.UseVisualStyleBackColor = false;
            btnAbrirPasta.Click += btnAbrirPasta_Click;

            lblCapturas.AutoSize = true;
            lblCapturas.Font = new Font("Segoe UI Semibold", 9.75F);
            lblCapturas.ForeColor = Color.FromArgb(30, 41, 59);
            lblCapturas.Location = new Point(303, 74);
            lblCapturas.Name = "lblCapturas";
            lblCapturas.Size = new Size(62, 17);
            lblCapturas.TabIndex = 4;
            lblCapturas.Text = "Capturas";

            lvCapturas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lvCapturas.CheckBoxes = true;
            lvCapturas.Columns.AddRange(new ColumnHeader[] { colHorario, colPrograma, colJanela });
            lvCapturas.FullRowSelect = true;
            lvCapturas.Location = new Point(305, 96);
            lvCapturas.MultiSelect = false;
            lvCapturas.Name = "lvCapturas";
            lvCapturas.Size = new Size(583, 196);
            lvCapturas.TabIndex = 5;
            lvCapturas.UseCompatibleStateImageBehavior = false;
            lvCapturas.View = View.Details;
            lvCapturas.SelectedIndexChanged += lvCapturas_SelectedIndexChanged;
            lvCapturas.Resize += lvCapturas_Resize;

            colHorario.Text = "Horário";
            colHorario.Width = 90;

            colPrograma.Text = "Programa";
            colPrograma.Width = 120;

            colJanela.Text = "Janela ativa";
            colJanela.Width = 350;

            lblPrevia.AutoEllipsis = true;
            lblPrevia.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblPrevia.Font = new Font("Segoe UI Semibold", 9.75F);
            lblPrevia.ForeColor = Color.FromArgb(30, 41, 59);
            lblPrevia.Location = new Point(303, 302);
            lblPrevia.Name = "lblPrevia";
            lblPrevia.Size = new Size(585, 20);
            lblPrevia.TabIndex = 6;
            lblPrevia.Text = "Pré-visualização";

            picPrevia.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            picPrevia.BackColor = Color.FromArgb(248, 250, 252);
            picPrevia.BorderStyle = BorderStyle.FixedSingle;
            picPrevia.Location = new Point(305, 324);
            picPrevia.Name = "picPrevia";
            picPrevia.Size = new Size(583, 231);
            picPrevia.SizeMode = PictureBoxSizeMode.Zoom;
            picPrevia.TabIndex = 7;
            picPrevia.TabStop = false;
            picPrevia.Paint += picPrevia_Paint;

            statusStrip.BackColor = Color.FromArgb(30, 41, 59);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, lblContagem });
            statusStrip.Location = new Point(0, 568);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(900, 22);
            statusStrip.SizingGrip = false;
            statusStrip.TabIndex = 8;

            lblStatus.ForeColor = Color.FromArgb(226, 232, 240);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(800, 17);
            lblStatus.Spring = true;
            lblStatus.Text = "Aguardando início.";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;

            lblContagem.Font = new Font("Segoe UI Semibold", 9F);
            lblContagem.ForeColor = Color.White;
            lblContagem.Name = "lblContagem";
            lblContagem.Size = new Size(70, 17);
            lblContagem.Text = "0 capturas";

            timerCaptura.Tick += timerCaptura_Tick;

            notifyIcon.Text = "Captura de Tela - capturando";

            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(900, 590);
            Controls.Add(statusStrip);
            Controls.Add(picPrevia);
            Controls.Add(lblPrevia);
            Controls.Add(lvCapturas);
            Controls.Add(lblCapturas);
            Controls.Add(btnAbrirPasta);
            Controls.Add(grpEmail);
            Controls.Add(grpSessao);
            Controls.Add(pnlTopo);
            Font = new Font("Segoe UI", 9.75F);
            MinimumSize = new Size(860, 625);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Captura de Tela";
            Load += Form1_Load;
            FormClosing += Form1_FormClosing;
            pnlTopo.ResumeLayout(false);
            pnlTopo.PerformLayout();
            grpSessao.ResumeLayout(false);
            grpSessao.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numIntervalo).EndInit();
            grpEmail.ResumeLayout(false);
            grpEmail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPrevia).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTopo;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private GroupBox grpSessao;
        private Label lblIntervalo;
        private NumericUpDown numIntervalo;
        private Label lblPasta;
        private TextBox txtPasta;
        private Button btnPasta;
        private CheckBox chkConsentimento;
        private Button btnIniciar;
        private Button btnParar;
        private GroupBox grpEmail;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblSenha;
        private TextBox txtSenha;
        private CheckBox chkLembrar;
        private CheckBox chkSomenteMarcadas;
        private Button btnEnviar;
        private LinkLabel linkSenhaApp;
        private Button btnAbrirPasta;
        private Label lblCapturas;
        private ListView lvCapturas;
        private ColumnHeader colHorario;
        private ColumnHeader colPrograma;
        private ColumnHeader colJanela;
        private Label lblPrevia;
        private PictureBox picPrevia;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblContagem;
        private System.Windows.Forms.Timer timerCaptura;
        private NotifyIcon notifyIcon;
        private ToolTip toolTip;
    }
}
