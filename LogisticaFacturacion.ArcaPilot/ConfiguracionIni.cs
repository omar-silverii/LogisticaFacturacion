using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace LogisticaFacturacion.ArcaPilot
{
    internal static class ConfiguracionIni
    {
        public const string NombreArchivo = "LogisticaFacturacion.ini";

        public static ConfiguracionAplicacion CargarDesdeDirectorioAplicacion()
        {
            return Cargar(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, NombreArchivo));
        }

        public static ConfiguracionAplicacion Cargar(string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
                throw new ConfiguracionAplicacionException("La ruta del archivo INI es obligatoria.");
            string ruta = Path.GetFullPath(rutaArchivo);
            if (!File.Exists(ruta))
                throw new ConfiguracionAplicacionException("No se encontró " + NombreArchivo + " junto al ejecutable.");

            var valores = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string seccion = string.Empty;
            string[] lineas;
            try { lineas = File.ReadAllLines(ruta, new UTF8Encoding(false, true)); }
            catch (DecoderFallbackException ex)
            { throw new ConfiguracionAplicacionException("El archivo INI no contiene UTF-8 válido.", ex); }

            for (int indice = 0; indice < lineas.Length; indice++)
            {
                string linea = lineas[indice].Trim();
                if (linea.Length == 0 || linea.StartsWith(";", StringComparison.Ordinal) ||
                    linea.StartsWith("#", StringComparison.Ordinal)) continue;
                if (linea.StartsWith("[", StringComparison.Ordinal) && linea.EndsWith("]", StringComparison.Ordinal))
                {
                    seccion = linea.Substring(1, linea.Length - 2).Trim();
                    if (seccion.Length == 0) throw ErrorLinea(indice, "La sección está vacía.");
                    continue;
                }
                int separador = linea.IndexOf('=');
                if (separador <= 0 || seccion.Length == 0)
                    throw ErrorLinea(indice, "La entrada INI no tiene formato Sección/Clave=Valor.");
                string clave = linea.Substring(0, separador).Trim();
                string valor = linea.Substring(separador + 1).Trim();
                string claveCompleta = seccion + "/" + clave;
                if (clave.Length == 0 || valores.ContainsKey(claveCompleta))
                    throw ErrorLinea(indice, "La clave está vacía o repetida.");
                valores.Add(claveCompleta, TextoFacturacionNormalizer.Normalizar(claveCompleta, valor));
            }

            return new ConfiguracionAplicacion(
                Obtener(valores, "General/NombreProyecto"), Obtener(valores, "Rutas/Logs"),
                Obtener(valores, "Rutas/DocumentosFacturas"), Obtener(valores, "Rutas/DatosAplicacion"),
                Obtener(valores, "Rutas/Trabajo"), Obtener(valores, "BaseDatos/ConnectionString"));
        }

        private static string Obtener(IDictionary<string, string> valores, string clave)
        {
            string valor;
            if (!valores.TryGetValue(clave, out valor))
                throw new ConfiguracionAplicacionException("Falta la clave obligatoria " + clave + ".");
            return valor;
        }

        private static ConfiguracionAplicacionException ErrorLinea(int indice, string detalle)
        { return new ConfiguracionAplicacionException("INI inválido en la línea " + (indice + 1) + ". " + detalle); }
    }
}
