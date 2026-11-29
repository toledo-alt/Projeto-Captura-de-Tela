using System.Diagnostics;
using System.IO.Compression;
using System.Net.Sockets;
using System.Text;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace API
{
    internal static class RelatorioEmail
    {
        private const long LimiteAnexoGmail = 24L * 1024 * 1024;

        public static string Compactar(SessaoCaptura sessao, IReadOnlyCollection<RegistroCaptura> capturas)
        {
            string zip = Path.Combine(sessao.Pasta, Path.GetFileName(sessao.Pasta) + ".zip");
            if (File.Exists(zip))
                File.Delete(zip);

            using (ZipArchive arquivo = ZipFile.Open(zip, ZipArchiveMode.Create))
            {
                arquivo.CreateEntryFromFile(sessao.ArquivoLog, "registro.txt");
                foreach (RegistroCaptura c in capturas)
                    arquivo.CreateEntryFromFile(c.Caminho, c.Arquivo, CompressionLevel.Fastest);
            }

            long tamanho = new FileInfo(zip).Length;
            if (tamanho > LimiteAnexoGmail)
                throw new InvalidOperationException(
                    $"O .zip ficou com {tamanho / 1048576.0:F1} MB e o Gmail só aceita anexos de até 25 MB.\n" +
                    "Marque menos capturas na lista e envie só as marcadas.");

            return zip;
        }

        public static async Task EnviarAsync(string gmail, string senhaApp, SessaoCaptura sessao,
                                             IReadOnlyCollection<RegistroCaptura> enviadas, string zip)
        {
            var mensagem = new MimeMessage();
            mensagem.From.Add(MailboxAddress.Parse(gmail));
            mensagem.To.Add(MailboxAddress.Parse(gmail));
            mensagem.Subject = Assunto(sessao);

            var corpo = new BodyBuilder
            {
                TextBody = MontarCorpo(sessao, enviadas) + Environment.NewLine + "As imagens e o registro.txt estão no .zip anexado."
            };
            await corpo.Attachments.AddAsync(zip);
            mensagem.Body = corpo.ToMessageBody();

            using var smtp = new SmtpClient();

            try
            {
                await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            }
            catch (Exception ex) when (ex is SocketException or SslHandshakeException or SmtpProtocolException or IOException)
            {
                throw new FalhaEnvioEmail("Não consegui conectar ao smtp.gmail.com. Confira a internet ou se algum antivírus/firewall bloqueia a porta 587.", ex);
            }

            try
            {
                await smtp.AuthenticateAsync(gmail, senhaApp.Replace(" ", ""));
            }
            catch (Exception ex) when (ex is AuthenticationException or SmtpCommandException or SmtpProtocolException or IOException)
            {
                throw new FalhaEnvioEmail(
                    "O Gmail recusou o login.\n\n" +
                    "Ele só aceita uma senha de app de 16 letras, nunca a senha normal da conta. Para gerar uma:\n" +
                    "1. Ative a verificação em duas etapas na conta Google.\n" +
                    "2. Abra myaccount.google.com/apppasswords e crie uma senha para \"Registro de Tela\".\n" +
                    "3. Cole aqui as 16 letras (pode ser com ou sem espaços).\n\n" +
                    "Se preferir não usar senha, clique em \"Abrir no Gmail\".\n\n" +
                    $"Resposta do servidor: {ex.Message}", ex);
            }

            await smtp.SendAsync(new SmtpSendRequest(mensagem));
            await smtp.DisconnectAsync(true);
        }

        public static void AbrirNoGmail(string gmail, SessaoCaptura sessao, IReadOnlyCollection<RegistroCaptura> enviadas, string zip)
        {
            var url = new StringBuilder("https://mail.google.com/mail/?view=cm&fs=1");
            if (gmail.Length > 0)
                url.Append("&to=").Append(Uri.EscapeDataString(gmail));
            url.Append("&su=").Append(Uri.EscapeDataString(Assunto(sessao)));
            url.Append("&body=").Append(Uri.EscapeDataString(
                MontarCorpo(sessao, enviadas) + Environment.NewLine + $"Anexo: {Path.GetFileName(zip)}"));

            Process.Start(new ProcessStartInfo(url.ToString()) { UseShellExecute = true });
            Process.Start("explorer.exe", $"/select,\"{zip}\"");
        }

        private static string Assunto(SessaoCaptura sessao) =>
            $"Registro de tela - sessão de {sessao.Inicio:dd/MM/yyyy HH:mm}";

        private static string MontarCorpo(SessaoCaptura sessao, IReadOnlyCollection<RegistroCaptura> enviadas)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Resumo da sessão de captura de tela");
            sb.AppendLine();
            sb.AppendLine($"Início:     {sessao.Inicio:dd/MM/yyyy HH:mm:ss}");
            sb.AppendLine($"Fim:        {(sessao.Fim.HasValue ? sessao.Fim.Value.ToString("dd/MM/yyyy HH:mm:ss") : "ainda em andamento")}");
            sb.AppendLine($"Duração:    {sessao.Duracao():hh\\:mm\\:ss}");
            sb.AppendLine($"Intervalo:  {sessao.IntervaloSegundos} s");
            sb.AppendLine($"Capturas:   {sessao.Capturas.Count} feitas, {enviadas.Count} no anexo");
            sb.AppendLine();
            sb.AppendLine("Programas que mais apareceram em primeiro plano:");
            foreach (var (programa, vezes) in sessao.ProgramasMaisVistos(5))
                sb.AppendLine($"  {programa,-20} {vezes} captura(s)");
            return sb.ToString();
        }
    }

    internal sealed class FalhaEnvioEmail : Exception
    {
        public FalhaEnvioEmail(string mensagem, Exception causa) : base(mensagem, causa) { }
    }
}
