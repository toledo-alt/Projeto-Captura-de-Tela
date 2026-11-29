using System.Text;

namespace API
{
    internal sealed record RegistroCaptura(DateTime Horario, string Arquivo, string Caminho, string Programa, string Janela);

    internal sealed class SessaoCaptura
    {
        private static readonly Encoding Utf8 = new UTF8Encoding(true);

        public string Pasta { get; }
        public string ArquivoLog { get; }
        public DateTime Inicio { get; }
        public DateTime? Fim { get; private set; }
        public int IntervaloSegundos { get; }
        public List<RegistroCaptura> Capturas { get; } = new();
        public bool Ativa => Fim == null;

        public SessaoCaptura(string pastaBase, int intervaloSegundos)
        {
            Inicio = DateTime.Now;
            IntervaloSegundos = intervaloSegundos;
            Pasta = Path.Combine(pastaBase, "sessao_" + Inicio.ToString("yyyy-MM-dd_HH-mm-ss"));
            Directory.CreateDirectory(Pasta);

            ArquivoLog = Path.Combine(Pasta, "registro.txt");
            File.WriteAllText(ArquivoLog,
                $"Sessão iniciada em {Inicio:dd/MM/yyyy HH:mm:ss} - captura a cada {intervaloSegundos}s{Environment.NewLine}" +
                $"Usuário: {Environment.UserName} @ {Environment.MachineName}{Environment.NewLine}" +
                new string('-', 70) + Environment.NewLine, Utf8);
        }

        public RegistroCaptura Capturar()
        {
            DateTime agora = DateTime.Now;
            string nome = agora.ToString("yyyy-MM-dd_HH-mm-ss") + ".jpg";
            string caminho = Path.Combine(Pasta, nome);

            var (programa, titulo) = CapturaTela.JanelaAtiva();

            using (Bitmap tela = CapturaTela.TelaInteira())
                CapturaTela.SalvarJpeg(tela, caminho, 70L);

            var registro = new RegistroCaptura(agora, nome, caminho, programa, titulo);
            Capturas.Add(registro);

            File.AppendAllText(ArquivoLog,
                $"{agora:dd/MM/yyyy HH:mm:ss} | {nome} | {programa} | {titulo}{Environment.NewLine}", Utf8);

            return registro;
        }

        public void Encerrar()
        {
            if (!Ativa) return;

            Fim = DateTime.Now;
            File.AppendAllText(ArquivoLog,
                new string('-', 70) + Environment.NewLine +
                $"Sessão encerrada em {Fim:dd/MM/yyyy HH:mm:ss} - {Capturas.Count} captura(s) em {Duracao():hh\\:mm\\:ss}{Environment.NewLine}", Utf8);
        }

        public TimeSpan Duracao() => (Fim ?? DateTime.Now) - Inicio;

        public IEnumerable<(string Programa, int Vezes)> ProgramasMaisVistos(int quantos) =>
            Capturas.GroupBy(c => c.Programa)
                    .Select(g => (g.Key, g.Count()))
                    .OrderByDescending(p => p.Item2)
                    .Take(quantos);
    }
}
