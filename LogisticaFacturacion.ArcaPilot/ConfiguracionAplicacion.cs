using System;
using System.IO;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class ConfiguracionAplicacion
    {
        public ConfiguracionAplicacion(string nombreProyecto, string rutaLogs,
            string rutaDocumentosFacturas, string rutaDatosAplicacion,
            string rutaTrabajo, string connectionString)
        {
            NombreProyecto = ValidarNombreProyecto(nombreProyecto);
            RutaLogs = ValidarRuta("Rutas/Logs", rutaLogs);
            RutaDocumentosFacturas = ValidarRuta("Rutas/DocumentosFacturas", rutaDocumentosFacturas);
            RutaDatosAplicacion = ValidarRuta("Rutas/DatosAplicacion", rutaDatosAplicacion);
            RutaTrabajo = ValidarRuta("Rutas/Trabajo", rutaTrabajo);
            ConnectionString = connectionString ?? string.Empty;
        }

        public string NombreProyecto { get; private set; }
        public string RutaLogs { get; private set; }
        public string RutaDocumentosFacturas { get; private set; }
        public string RutaDatosAplicacion { get; private set; }
        public string RutaTrabajo { get; private set; }
        public string ConnectionString { get; private set; }

        private static string ValidarNombreProyecto(string valor)
        {
            string nombre = TextoFacturacionNormalizer.Normalizar("General/NombreProyecto", valor);
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ConfiguracionAplicacionException("La clave General/NombreProyecto es obligatoria.");
            if (nombre.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                nombre.IndexOf(Path.DirectorySeparatorChar) >= 0 ||
                nombre.IndexOf(Path.AltDirectorySeparatorChar) >= 0)
                throw new ConfiguracionAplicacionException("General/NombreProyecto no es válido para nombrar archivos.");
            return nombre;
        }

        private static string ValidarRuta(string clave, string valor)
        {
            string ruta = TextoFacturacionNormalizer.Normalizar(clave, valor);
            if (string.IsNullOrWhiteSpace(ruta))
                throw new ConfiguracionAplicacionException("La clave " + clave + " es obligatoria.");
            ruta = ruta.Trim();
            if (!Path.IsPathRooted(ruta))
                throw new ConfiguracionAplicacionException("La clave " + clave + " debe contener una ruta absoluta.");
            try { return Path.GetFullPath(ruta); }
            catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is PathTooLongException)
            { throw new ConfiguracionAplicacionException("La clave " + clave + " contiene una ruta inválida.", ex); }
        }
    }

    internal sealed class ConfiguracionAplicacionException : InvalidOperationException
    {
        public ConfiguracionAplicacionException(string mensaje) : base(mensaje) { }
        public ConfiguracionAplicacionException(string mensaje, Exception innerException)
            : base(mensaje, innerException) { }
    }
}
