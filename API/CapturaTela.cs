using System.Diagnostics;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;

namespace API
{
    internal static class CapturaTela
    {
        private const int SM_XVIRTUALSCREEN = 76;
        private const int SM_YVIRTUALSCREEN = 77;
        private const int SM_CXVIRTUALSCREEN = 78;
        private const int SM_CYVIRTUALSCREEN = 79;
        private const int SRCCOPY = 0x00CC0020;
        private const int CAPTUREBLT = 0x40000000;

        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int nIndex);

        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder texto, int tamanhoMaximo);

        [DllImport("user32.dll")]
        private static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateCompatibleDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int largura, int altura);

        [DllImport("gdi32.dll")]
        private static extern IntPtr SelectObject(IntPtr hdc, IntPtr objeto);

        [DllImport("gdi32.dll")]
        private static extern bool BitBlt(IntPtr hdcDestino, int xDestino, int yDestino, int largura, int altura,
                                          IntPtr hdcOrigem, int xOrigem, int yOrigem, int operacao);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr objeto);

        public static Bitmap TelaInteira()
        {
            int x = GetSystemMetrics(SM_XVIRTUALSCREEN);
            int y = GetSystemMetrics(SM_YVIRTUALSCREEN);
            int largura = GetSystemMetrics(SM_CXVIRTUALSCREEN);
            int altura = GetSystemMetrics(SM_CYVIRTUALSCREEN);

            IntPtr dcTela = GetDC(IntPtr.Zero);
            IntPtr dcMemoria = CreateCompatibleDC(dcTela);
            IntPtr hBitmap = CreateCompatibleBitmap(dcTela, largura, altura);
            IntPtr anterior = SelectObject(dcMemoria, hBitmap);

            try
            {
                if (!BitBlt(dcMemoria, 0, 0, largura, altura, dcTela, x, y, SRCCOPY | CAPTUREBLT))
                    throw new InvalidOperationException("Não foi possível copiar a tela (BitBlt retornou falso).");

                SelectObject(dcMemoria, anterior);
                return Image.FromHbitmap(hBitmap);
            }
            finally
            {
                DeleteObject(hBitmap);
                DeleteDC(dcMemoria);
                ReleaseDC(IntPtr.Zero, dcTela);
            }
        }

        public static (string Programa, string Titulo) JanelaAtiva()
        {
            IntPtr janela = GetForegroundWindow();
            if (janela == IntPtr.Zero)
                return ("-", "(nenhuma janela em foco)");

            int tamanho = GetWindowTextLength(janela);
            var titulo = new StringBuilder(tamanho + 1);
            GetWindowText(janela, titulo, titulo.Capacity);

            GetWindowThreadProcessId(janela, out uint pid);
            string programa;
            try
            {
                using var processo = Process.GetProcessById((int)pid);
                programa = processo.ProcessName;
            }
            catch (ArgumentException)
            {
                programa = "pid " + pid;
            }

            return (programa, titulo.Length > 0 ? titulo.ToString() : "(sem título)");
        }

        public static void SalvarJpeg(Bitmap imagem, string caminho, long qualidade)
        {
            var codec = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
            using var parametros = new EncoderParameters(1);
            parametros.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, qualidade);
            imagem.Save(caminho, codec, parametros);
        }
    }
}
