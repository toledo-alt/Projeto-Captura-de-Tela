using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;

namespace API
{
    internal sealed class ConfiguracaoLocal
    {
        private const int CRYPTPROTECT_UI_FORBIDDEN = 0x1;

        [StructLayout(LayoutKind.Sequential)]
        private struct DATA_BLOB
        {
            public int cbData;
            public IntPtr pbData;
        }

        [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool CryptProtectData(ref DATA_BLOB entrada, string? descricao, IntPtr entropia,
            IntPtr reservado, IntPtr prompt, int flags, ref DATA_BLOB saida);

        [DllImport("crypt32.dll", SetLastError = true)]
        private static extern bool CryptUnprotectData(ref DATA_BLOB entrada, IntPtr descricao, IntPtr entropia,
            IntPtr reservado, IntPtr prompt, int flags, ref DATA_BLOB saida);

        [DllImport("kernel32.dll")]
        private static extern IntPtr LocalFree(IntPtr memoria);

        private static readonly string Arquivo = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RegistroDeTela", "email.dat");

        public string Email { get; set; } = "";
        public string SenhaApp { get; set; } = "";

        public static ConfiguracaoLocal Carregar()
        {
            var config = new ConfiguracaoLocal();
            if (!File.Exists(Arquivo))
                return config;

            try
            {
                string[] linhas = File.ReadAllLines(Arquivo);
                config.Email = linhas.ElementAtOrDefault(0) ?? "";
                string cifrada = linhas.ElementAtOrDefault(1) ?? "";
                if (cifrada.Length > 0)
                    config.SenhaApp = Encoding.UTF8.GetString(Transformar(Convert.FromBase64String(cifrada), proteger: false));
            }
            catch (Exception ex) when (ex is FormatException or Win32Exception or IOException)
            {
                config.SenhaApp = "";
            }

            return config;
        }

        public void Salvar()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Arquivo)!);
            string cifrada = SenhaApp.Length == 0
                ? ""
                : Convert.ToBase64String(Transformar(Encoding.UTF8.GetBytes(SenhaApp), proteger: true));
            File.WriteAllLines(Arquivo, new[] { Email, cifrada });
        }

        public static void EsquecerSenha()
        {
            if (!File.Exists(Arquivo)) return;
            var config = Carregar();
            config.SenhaApp = "";
            config.Salvar();
        }

        private static byte[] Transformar(byte[] dados, bool proteger)
        {
            GCHandle fixado = GCHandle.Alloc(dados, GCHandleType.Pinned);
            var entrada = new DATA_BLOB { cbData = dados.Length, pbData = fixado.AddrOfPinnedObject() };
            var saida = new DATA_BLOB();

            try
            {
                bool ok = proteger
                    ? CryptProtectData(ref entrada, "RegistroDeTela", IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, CRYPTPROTECT_UI_FORBIDDEN, ref saida)
                    : CryptUnprotectData(ref entrada, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, CRYPTPROTECT_UI_FORBIDDEN, ref saida);

                if (!ok)
                    throw new Win32Exception(Marshal.GetLastWin32Error());

                var resultado = new byte[saida.cbData];
                Marshal.Copy(saida.pbData, resultado, 0, saida.cbData);
                return resultado;
            }
            finally
            {
                fixado.Free();
                if (saida.pbData != IntPtr.Zero)
                    LocalFree(saida.pbData);
            }
        }
    }
}
