using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class WsaaTicketCache
    {
        private const int VersionActual = 1;
        private static readonly byte[] Entropia =
            Encoding.UTF8.GetBytes("LogisticaFacturacion|WSAA|TA|v1");
        private static readonly TimeSpan MargenPreventivo = TimeSpan.FromMinutes(5);

        public WsaaTicketCache(string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
                throw new ArgumentException("La ruta del cache es obligatoria.", "rutaArchivo");
            RutaArchivo = Path.GetFullPath(rutaArchivo);
        }

        public string RutaArchivo { get; private set; }

        public void Guardar(WsaaTicketCacheEntry entrada)
        {
            ValidarEstructura(entrada);
            byte[] plano = Serializar(entrada);
            byte[] protegido = null;
            string temporal = null;
            try
            {
                protegido = ProtectedData.Protect(plano, Entropia, DataProtectionScope.CurrentUser);
                string carpeta = Path.GetDirectoryName(RutaArchivo);
                Directory.CreateDirectory(carpeta);
                temporal = Path.Combine(carpeta, Path.GetFileName(RutaArchivo) + ".tmp-" + Guid.NewGuid().ToString("N"));
                File.WriteAllBytes(temporal, protegido);
                if (File.Exists(RutaArchivo)) File.Replace(temporal, RutaArchivo, null);
                else File.Move(temporal, RutaArchivo);
                temporal = null;
            }
            finally
            {
                Array.Clear(plano, 0, plano.Length);
                if (protegido != null) Array.Clear(protegido, 0, protegido.Length);
                if (temporal != null && File.Exists(temporal)) File.Delete(temporal);
            }
        }

        public bool IntentarLeer(out WsaaTicketCacheEntry entrada)
        {
            entrada = null;
            if (!File.Exists(RutaArchivo)) return false;
            try
            {
                byte[] protegido = File.ReadAllBytes(RutaArchivo);
                byte[] plano = null;
                try
                {
                    plano = ProtectedData.Unprotect(protegido, Entropia, DataProtectionScope.CurrentUser);
                    entrada = Deserializar(plano);
                    ValidarEstructura(entrada);
                    return true;
                }
                finally
                {
                    Array.Clear(protegido, 0, protegido.Length);
                    if (plano != null) Array.Clear(plano, 0, plano.Length);
                }
            }
            catch (CryptographicException) { Eliminar(); return false; }
            catch (XmlException) { Eliminar(); return false; }
            catch (FormatException) { Eliminar(); return false; }
            catch (InvalidOperationException) { Eliminar(); return false; }
        }

        public WsaaTicketCacheVigencia EvaluarVigencia(WsaaTicketCacheEntry entrada,
            string ambienteEsperado, string servicioEsperado, string huellaEsperada,
            DateTimeOffset ahora)
        {
            try { ValidarEstructura(entrada); }
            catch (InvalidOperationException) { return WsaaTicketCacheVigencia.Invalido; }
            if (!string.Equals(entrada.Ambiente, ambienteEsperado, StringComparison.Ordinal) ||
                !string.Equals(entrada.Servicio, servicioEsperado, StringComparison.Ordinal) ||
                !string.Equals(entrada.CertificadoHuella, huellaEsperada, StringComparison.Ordinal))
                return WsaaTicketCacheVigencia.ContextoIncorrecto;
            if (ahora >= entrada.ExpirationTime) return WsaaTicketCacheVigencia.Expirado;
            if (ahora >= entrada.ExpirationTime.Subtract(MargenPreventivo))
                return WsaaTicketCacheVigencia.MargenPreventivo;
            return WsaaTicketCacheVigencia.Vigente;
        }

        public void Eliminar()
        {
            if (File.Exists(RutaArchivo)) File.Delete(RutaArchivo);
        }

        private static void ValidarEstructura(WsaaTicketCacheEntry e)
        {
            if (e == null || e.Version != VersionActual || string.IsNullOrWhiteSpace(e.Ambiente) ||
                string.IsNullOrWhiteSpace(e.Servicio) || string.IsNullOrWhiteSpace(e.CertificadoHuella) ||
                string.IsNullOrWhiteSpace(e.Token) || string.IsNullOrWhiteSpace(e.Sign) ||
                e.GenerationTime == default(DateTimeOffset) || e.ExpirationTime == default(DateTimeOffset) ||
                e.GenerationTime >= e.ExpirationTime)
                throw new InvalidOperationException("El cache TA tiene una estructura inválida.");
        }

        private static byte[] Serializar(WsaaTicketCacheEntry e)
        {
            using (var memoria = new MemoryStream())
            using (XmlWriter escritor = XmlWriter.Create(memoria, new XmlWriterSettings
            {
                Encoding = new UTF8Encoding(false), Indent = false, OmitXmlDeclaration = false
            }))
            {
                escritor.WriteStartDocument();
                escritor.WriteStartElement("wsaaTicketCache");
                escritor.WriteAttributeString("version", e.Version.ToString(CultureInfo.InvariantCulture));
                Escribir(escritor, "ambiente", e.Ambiente);
                Escribir(escritor, "servicio", e.Servicio);
                Escribir(escritor, "certificadoHuella", e.CertificadoHuella);
                Escribir(escritor, "generationTime", e.GenerationTime.ToString("O", CultureInfo.InvariantCulture));
                Escribir(escritor, "expirationTime", e.ExpirationTime.ToString("O", CultureInfo.InvariantCulture));
                Escribir(escritor, "token", e.Token);
                Escribir(escritor, "sign", e.Sign);
                escritor.WriteEndElement(); escritor.WriteEndDocument(); escritor.Flush();
                return memoria.ToArray();
            }
        }

        private static void Escribir(XmlWriter escritor, string nombre, string valor)
        {
            escritor.WriteElementString(nombre, valor);
        }

        private static WsaaTicketCacheEntry Deserializar(byte[] plano)
        {
            var documento = new XmlDocument { XmlResolver = null };
            var ajustes = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null,
                MaxCharactersInDocument = 1024 * 1024
            };
            using (var memoria = new MemoryStream(plano, false))
            using (XmlReader lector = XmlReader.Create(memoria, ajustes)) documento.Load(lector);
            XmlElement raiz = documento.DocumentElement;
            if (raiz == null || raiz.Name != "wsaaTicketCache" || raiz.Attributes.Count != 1)
                throw new InvalidOperationException("El formato del cache TA es inválido.");
            int elementos = 0;
            foreach (XmlNode nodo in raiz.ChildNodes)
            {
                if (nodo.NodeType == XmlNodeType.Element) elementos++;
                else if (nodo.NodeType != XmlNodeType.Whitespace &&
                    nodo.NodeType != XmlNodeType.SignificantWhitespace)
                    throw new InvalidOperationException("El formato del cache TA es inválido.");
            }
            if (elementos != 7)
                throw new InvalidOperationException("El formato del cache TA es inválido.");
            int version;
            if (!int.TryParse(raiz.GetAttribute("version"), NumberStyles.None,
                CultureInfo.InvariantCulture, out version)) throw new FormatException();
            DateTimeOffset generacion = ParsearFecha(ObtenerUnico(raiz, "generationTime"));
            DateTimeOffset expiracion = ParsearFecha(ObtenerUnico(raiz, "expirationTime"));
            return new WsaaTicketCacheEntry(version, ObtenerUnico(raiz, "ambiente"),
                ObtenerUnico(raiz, "servicio"), ObtenerUnico(raiz, "certificadoHuella"),
                generacion, expiracion, ObtenerUnico(raiz, "token"), ObtenerUnico(raiz, "sign"));
        }

        private static string ObtenerUnico(XmlElement raiz, string nombre)
        {
            XmlNodeList nodos = raiz.GetElementsByTagName(nombre);
            if (nodos.Count != 1 || nodos[0].ParentNode != raiz || string.IsNullOrWhiteSpace(nodos[0].InnerText))
                throw new InvalidOperationException("El formato del cache TA es inválido.");
            return nodos[0].InnerText;
        }

        private static DateTimeOffset ParsearFecha(string valor)
        {
            DateTimeOffset fecha;
            if (!DateTimeOffset.TryParseExact(valor, "O", CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out fecha)) throw new FormatException();
            return fecha;
        }
    }
}
