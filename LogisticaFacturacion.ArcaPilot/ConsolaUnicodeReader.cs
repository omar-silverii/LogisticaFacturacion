using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace LogisticaFacturacion.ArcaPilot
{
    internal static class ConsolaUnicodeReader
    {
        private const int StdInputHandle = -10;
        private static readonly IntPtr InvalidHandleValue = new IntPtr(-1);

        public static string LeerLinea()
        {
            IntPtr entrada = GetStdHandle(StdInputHandle);
            uint modo;
            if (Console.IsInputRedirected || entrada == IntPtr.Zero || entrada == InvalidHandleValue ||
                !GetConsoleMode(entrada, out modo))
                return Console.In.ReadLine();

            var resultado = new StringBuilder();
            var buffer = new char[512];
            while (true)
            {
                uint charsRead;
                if (!ReadConsoleW(entrada, buffer, (uint)buffer.Length, out charsRead, IntPtr.Zero))
                    throw new IOException("No se pudo leer la entrada Unicode de la consola.",
                        new Win32Exception(Marshal.GetLastWin32Error()));

                if (charsRead == 0) return resultado.Length == 0 ? null : resultado.ToString();
                string fragmento = new string(buffer, 0, checked((int)charsRead));
                resultado.Append(fragmento);
                if (fragmento.EndsWith("\n", StringComparison.Ordinal) ||
                    fragmento.EndsWith("\r", StringComparison.Ordinal))
                    break;
            }

            while (resultado.Length > 0 &&
                (resultado[resultado.Length - 1] == '\r' || resultado[resultado.Length - 1] == '\n'))
                resultado.Length--;
            return resultado.ToString();
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetStdHandle(int nStdHandle);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

        [DllImport("kernel32.dll", EntryPoint = "ReadConsoleW", CharSet = CharSet.Unicode,
            ExactSpelling = true, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ReadConsoleW(IntPtr hConsoleInput, [Out] char[] lpBuffer,
            uint nNumberOfCharsToRead, out uint lpNumberOfCharsRead, IntPtr pInputControl);
    }
}
