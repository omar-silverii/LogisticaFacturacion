using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace LogisticaFacturacion.ArcaPilot
{
    internal static class Logs
    {
        private static readonly object Sincronizacion = new object();
        private static readonly UTF8Encoding Utf8SinBom = new UTF8Encoding(false, true);
        private static string carpeta;
        private static string nombreProyecto;

        public static void Inicializar(ConfiguracionAplicacion configuracion)
        {
            if (configuracion == null) throw new ArgumentNullException("configuracion");
            lock (Sincronizacion)
            {
                Directory.CreateDirectory(configuracion.RutaLogs);
                string prueba = Path.Combine(configuracion.RutaLogs,
                    ".log-write-test-" + Guid.NewGuid().ToString("N") + ".tmp");
                try
                {
                    using (var flujo = new FileStream(prueba, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    using (var escritor = new StreamWriter(flujo, Utf8SinBom))
                    { escritor.Write("OK"); }
                }
                finally { if (File.Exists(prueba)) File.Delete(prueba); }
                carpeta = configuracion.RutaLogs;
                nombreProyecto = configuracion.NombreProyecto;
            }
        }

        public static void LogProc(string mensaje) { Escribir("Proc", mensaje); }
        public static void LogError(string mensaje) { Escribir("Error", mensaje); }

        private static void Escribir(string tipo, string mensaje)
        {
            if (mensaje == null) throw new ArgumentNullException("mensaje");
            TextoFacturacionValidator.Validar("MensajeLog", mensaje);
            lock (Sincronizacion)
            {
                if (carpeta == null || nombreProyecto == null)
                    throw new InvalidOperationException("El módulo de logs no fue inicializado.");
                DateTime ahora = DateTime.Now;
                string archivo = nombreProyecto + "_" + tipo + "_" +
                    ahora.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + ".txt";
                string linea = ahora.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture) +
                    " | " + mensaje.Replace("\r", " ").Replace("\n", " ");
                using (var flujo = new FileStream(Path.Combine(carpeta, archivo), FileMode.Append,
                    FileAccess.Write, FileShare.Read))
                using (var escritor = new StreamWriter(flujo, Utf8SinBom))
                { escritor.WriteLine(linea); }
            }
        }
    }
}
