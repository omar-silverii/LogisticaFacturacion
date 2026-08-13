using System;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class WsaaHomologacionClient
    {
        public const string Endpoint = "https://wsaahomo.afip.gov.ar/ws/services/LoginCms";

        private const string HostHomologacion = "wsaahomo.afip.gov.ar";
        private const string RutaLoginCms = "/ws/services/LoginCms";
        private const string SoapEnvelopeNamespace = "http://schemas.xmlsoap.org/soap/envelope/";
        private const string LoginCmsNamespace = "http://wsaa.view.sua.dvadac.desein.afip.gov";

        public string LoginCms(string cmsBase64)
        {
            if (string.IsNullOrWhiteSpace(cmsBase64))
            {
                throw new InvalidOperationException("El CMS Base64 requerido por loginCms está vacío.");
            }

            Uri endpoint = ObtenerEndpointHomologacion();
            byte[] solicitudSoap = CrearSolicitudSoap(cmsBase64);

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            var solicitud = (HttpWebRequest)WebRequest.Create(endpoint);
            solicitud.Method = "POST";
            solicitud.ContentType = "text/xml; charset=utf-8";
            solicitud.Accept = "text/xml";
            solicitud.Headers["SOAPAction"] = "\"\"";
            solicitud.ContentLength = solicitudSoap.Length;
            solicitud.Timeout = 60000;
            solicitud.ReadWriteTimeout = 60000;
            solicitud.AllowAutoRedirect = false;
            solicitud.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

            try
            {
                using (Stream cuerpo = solicitud.GetRequestStream())
                {
                    cuerpo.Write(solicitudSoap, 0, solicitudSoap.Length);
                }

                using (var respuesta = (HttpWebResponse)solicitud.GetResponse())
                {
                    return ExtraerResultado(respuesta);
                }
            }
            catch (WebException ex)
            {
                var respuesta = ex.Response as HttpWebResponse;

                if (respuesta != null)
                {
                    using (respuesta)
                    {
                        WsaaSoapFaultException soapFault = IntentarLeerSoapFault(respuesta);

                        if (soapFault != null)
                        {
                            throw soapFault;
                        }

                        throw new WsaaInvalidResponseException(
                            string.Format(
                                "WSAA devolvió HTTP {0} sin un SOAP Fault válido.",
                                (int)respuesta.StatusCode));
                    }
                }

                bool esTls = ex.Status == WebExceptionStatus.SecureChannelFailure
                    || ex.Status == WebExceptionStatus.TrustFailure;

                string mensaje = esTls
                    ? "No se pudo establecer el canal TLS con WSAA homologación."
                    : string.Format(
                        "No se pudo completar la comunicación con WSAA homologación ({0}).",
                        ex.Status);

                throw new WsaaTransportException(mensaje, esTls, ex);
            }
        }

        private static Uri ObtenerEndpointHomologacion()
        {
            var endpoint = new Uri(Endpoint, UriKind.Absolute);

            bool esSeguro = string.Equals(endpoint.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
                && string.Equals(endpoint.Host, HostHomologacion, StringComparison.OrdinalIgnoreCase)
                && endpoint.IsDefaultPort
                && string.Equals(endpoint.AbsolutePath, RutaLoginCms, StringComparison.Ordinal)
                && string.IsNullOrEmpty(endpoint.Query)
                && string.IsNullOrEmpty(endpoint.UserInfo);

            if (!esSeguro)
            {
                throw new InvalidOperationException(
                    "El endpoint configurado no corresponde exclusivamente a WSAA homologación.");
            }

            return endpoint;
        }

        private static byte[] CrearSolicitudSoap(string cmsBase64)
        {
            var configuracion = new XmlWriterSettings
            {
                Encoding = new UTF8Encoding(false),
                Indent = false,
                OmitXmlDeclaration = false
            };

            using (var memoria = new MemoryStream())
            {
                using (XmlWriter xml = XmlWriter.Create(memoria, configuracion))
                {
                    xml.WriteStartDocument();
                    xml.WriteStartElement("soap", "Envelope", SoapEnvelopeNamespace);
                    xml.WriteStartElement("soap", "Body", SoapEnvelopeNamespace);
                    xml.WriteStartElement("wsaa", "loginCms", LoginCmsNamespace);
                    xml.WriteElementString("wsaa", "in0", LoginCmsNamespace, cmsBase64);
                    xml.WriteEndElement();
                    xml.WriteEndElement();
                    xml.WriteEndElement();
                    xml.WriteEndDocument();
                }

                return memoria.ToArray();
            }
        }

        private static string ExtraerResultado(HttpWebResponse respuesta)
        {
            XmlDocument documento;

            try
            {
                documento = CargarXml(respuesta.GetResponseStream());
            }
            catch (XmlException)
            {
                throw new WsaaInvalidResponseException(
                    "La respuesta SOAP de WSAA no contiene XML válido.");
            }

            WsaaSoapFaultException soapFault = CrearSoapFault(documento);

            if (soapFault != null)
            {
                throw soapFault;
            }

            var namespaces = new XmlNamespaceManager(documento.NameTable);
            namespaces.AddNamespace("soap", SoapEnvelopeNamespace);
            namespaces.AddNamespace("wsaa", LoginCmsNamespace);

            XmlNode resultado = documento.SelectSingleNode(
                "/soap:Envelope/soap:Body/wsaa:loginCmsResponse/wsaa:loginCmsReturn",
                namespaces);

            if (resultado == null || string.IsNullOrWhiteSpace(resultado.InnerText))
            {
                throw new WsaaInvalidResponseException(
                    "La respuesta SOAP no contiene loginCmsReturn o está vacío.");
            }

            return resultado.InnerText;
        }

        private static WsaaSoapFaultException IntentarLeerSoapFault(HttpWebResponse respuesta)
        {
            try
            {
                XmlDocument documento = CargarXml(respuesta.GetResponseStream());
                return CrearSoapFault(documento);
            }
            catch (XmlException)
            {
                return null;
            }
        }

        private static WsaaSoapFaultException CrearSoapFault(XmlDocument documento)
        {
            var namespaces = new XmlNamespaceManager(documento.NameTable);
            namespaces.AddNamespace("soap", SoapEnvelopeNamespace);

            XmlNode fault = documento.SelectSingleNode(
                "/soap:Envelope/soap:Body/soap:Fault",
                namespaces);

            if (fault == null)
            {
                return null;
            }

            XmlNode codigo = fault.SelectSingleNode("*[local-name()='faultcode']");
            XmlNode mensaje = fault.SelectSingleNode("*[local-name()='faultstring']");

            return new WsaaSoapFaultException(
                codigo == null ? "SOAP Fault" : codigo.InnerText,
                mensaje == null ? "WSAA devolvió un SOAP Fault sin descripción." : mensaje.InnerText);
        }

        private static XmlDocument CargarXml(Stream contenido)
        {
            if (contenido == null)
            {
                throw new WsaaInvalidResponseException("WSAA devolvió una respuesta sin contenido.");
            }

            var configuracion = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersInDocument = 4 * 1024 * 1024
            };

            var documento = new XmlDocument
            {
                XmlResolver = null
            };

            using (XmlReader lector = XmlReader.Create(contenido, configuracion))
            {
                documento.Load(lector);
            }

            return documento;
        }
    }

    internal sealed class WsaaTransportException : Exception
    {
        public WsaaTransportException(string message, bool esTls, Exception innerException)
            : base(message, innerException)
        {
            EsTls = esTls;
        }

        public bool EsTls { get; private set; }
    }

    internal sealed class WsaaSoapFaultException : Exception
    {
        public WsaaSoapFaultException(string codigo, string message)
            : base(message)
        {
            Codigo = codigo;
        }

        public string Codigo { get; private set; }
    }

    internal sealed class WsaaInvalidResponseException : Exception
    {
        public WsaaInvalidResponseException(string message)
            : base(message)
        {
        }
    }
}
