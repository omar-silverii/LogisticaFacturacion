using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace LogisticaFacturacion.ArcaPilot
{
    internal class Program
    {
        private const string Servicio = "wsfe";
        private const string Sha1Oid = "1.3.14.3.2.26";
        private const string RsaOid = "1.2.840.113549.1.1.1";
        private const string ResultadoAprobado = "RESULTADO H1.3: APROBADO";
        private const string ResultadoFalla = "RESULTADO H1.3: FALLA";
        private const string ResultadoH14Aprobado = "RESULTADO H1.4: APROBADO";
        private const string ResultadoH14Falla = "RESULTADO H1.4: FALLA";
        private const string ResultadoH15Aprobado = "RESULTADO H1.5: APROBADO";
        private const string ResultadoH15SinPuntos = "RESULTADO H1.5: SIN PUNTOS DE VENTA";
        private const string ResultadoH15Falla = "RESULTADO H1.5: FALLA";
        private const string ResultadoH15bAprobado = "RESULTADO H1.5b: APROBADO";
        private const string ResultadoH15bFalla = "RESULTADO H1.5b: FALLA";
        private const int PuntoVentaH16 = 4;
        private const int TipoComprobanteH16 = 11;
        private const string ResultadoH16Aprobado = "RESULTADO H1.6: APROBADO";
        private const string ResultadoH16Falla = "RESULTADO H1.6: FALLA";

        private static int Main(string[] args)
        {
            try
            {
                return EjecutarH16();
            }
            catch (WsaaSoapFaultException ex)
            {
                string categoria = EsErrorDeCertificadoOAutorizacion(ex)
                    ? "Error de certificado/autorización WSAA"
                    : "Error SOAP WSAA";

                return InformarFallaH16(string.Format(
                    "{0} [{1}]: {2}",
                    categoria,
                    SanitizarMensaje(ex.Codigo),
                    SanitizarMensaje(ex.Message)));
            }
            catch (WsaaTransportException ex)
            {
                string categoria = ex.EsTls ? "Error de transporte/TLS WSAA" : "Error de transporte WSAA";
                return InformarFallaH16(string.Format("{0}: {1}", categoria, ex.Message));
            }
            catch (WsaaInvalidResponseException ex)
            {
                return InformarFallaH16(string.Format("Respuesta inválida de WSAA: {0}", ex.Message));
            }
            catch (Wsfev1SoapFaultException ex)
            {
                return InformarFallaH16(string.Format(
                    "Error SOAP WSFEv1 [{0}]: {1}",
                    SanitizarMensaje(ex.Codigo),
                    SanitizarMensaje(ex.Message)));
            }
            catch (Wsfev1TransportException ex)
            {
                string categoria = ex.EsTls ? "Error de transporte/TLS WSFEv1" : "Error de transporte WSFEv1";
                return InformarFallaH16(string.Format("{0}: {1}", categoria, ex.Message));
            }
            catch (Wsfev1InvalidResponseException ex)
            {
                return InformarFallaH16(string.Format("Respuesta inválida de WSFEv1: {0}", ex.Message));
            }
            catch (CryptographicException)
            {
                return InformarFallaH16("No se pudo generar o validar la firma CMS.");
            }
            catch (UnauthorizedAccessException)
            {
                return InformarFallaH16("No se tienen permisos para leer el archivo PFX.");
            }
            catch (IOException)
            {
                return InformarFallaH16("Ocurrió un error al leer el archivo PFX.");
            }
            catch (InvalidOperationException ex)
            {
                return InformarFallaH16(ex.Message);
            }
            catch (Exception)
            {
                return InformarFallaH16("Ocurrió un error inesperado durante H1.6.");
            }
        }

        private static int EjecutarH14()
        {
            Console.WriteLine("Ambiente: HOMOLOGACION");
            Console.WriteLine("Servicio: WSFEv1");
            Console.WriteLine("Endpoint: {0}", Wsfev1HomologacionClient.Endpoint);
            Console.WriteLine("Método: FEDummy");

            var cliente = new Wsfev1HomologacionClient();
            FedummyResult resultado = cliente.Fedummy();

            Console.WriteLine("Conexión WSFEv1: OK");
            Console.WriteLine("AppServer: {0}", resultado.AppServer);
            Console.WriteLine("DbServer: {0}", resultado.DbServer);
            Console.WriteLine("AuthServer: {0}", resultado.AuthServer);
            Console.WriteLine();
            Console.WriteLine(ResultadoH14Aprobado);
            return 0;
        }

        private static int EjecutarH15b()
        {
            Console.Write("Ruta del archivo PFX: ");
            string rutaPfx = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(rutaPfx))
            {
                return InformarFallaH15b("La ruta del archivo PFX es obligatoria.");
            }

            rutaPfx = rutaPfx.Trim().Trim('"');

            if (!File.Exists(rutaPfx))
            {
                return InformarFallaH15b("El archivo PFX indicado no existe.");
            }

            Console.Write("Contraseña del PFX: ");

            using (SecureString contraseña = LeerContraseña())
            {
                X509Certificate2 certificado;

                try
                {
                    const X509KeyStorageFlags opciones = X509KeyStorageFlags.EphemeralKeySet;
                    certificado = new X509Certificate2(rutaPfx, contraseña, opciones);
                }
                catch (CryptographicException)
                {
                    return InformarFallaH15b(
                        "No se pudo abrir el PFX. Verifique que el archivo sea válido y que la contraseña sea correcta.");
                }

                using (certificado)
                {
                    ValidarCertificado(certificado);
                    long cuit = ObtenerCuitDesdeCertificado(certificado);

                    DateTimeOffset ahora = DateTimeOffset.Now;
                    uint uniqueId = ObtenerUniqueId(ahora);
                    string generationTime = FormatearFecha(ahora.AddMinutes(-10));
                    string expirationTime = FormatearFecha(ahora.AddMinutes(10));
                    byte[] xmlTra = GenerarXmlTra(uniqueId, generationTime, expirationTime);
                    string cmsBase64 = FirmarCms(xmlTra, certificado);
                    ValidarCms(cmsBase64, xmlTra, certificado);

                    Console.WriteLine();
                    Console.WriteLine("Ambiente: HOMOLOGACION");

                    var clienteWsaa = new WsaaHomologacionClient();
                    string loginTicketResponseXml = clienteWsaa.LoginCms(cmsBase64);
                    LoginTicketValidado ticket = ValidarLoginTicketResponse(loginTicketResponseXml);

                    Console.WriteLine("Servicio: WSFEv1");
                    Console.WriteLine("Metodo: FEParamGetTiposCbte");
                    Console.WriteLine("LoginCms: OK");
                    Console.WriteLine("Token: RECIBIDO");
                    Console.WriteLine("Sign: RECIBIDO");
                    Console.WriteLine("CUIT desde certificado: VALIDADA");

                    var clienteWsfev1 = new Wsfev1HomologacionClient();
                    TiposComprobanteConsultaResult consulta = clienteWsfev1.FeParamGetTiposCbte(
                        ticket.Token,
                        ticket.Sign,
                        cuit);

                    Console.WriteLine("Conexion WSFEv1: OK");

                    if (consulta.Errores.Length > 0)
                    {
                        foreach (WsfeMensaje error in consulta.Errores)
                        {
                            Console.WriteLine(
                                "Error WSFEv1: {0} - {1}",
                                error.Codigo,
                                SanitizarMensaje(error.Mensaje));
                        }

                        return InformarFallaH15b("WSFEv1 devolvió errores funcionales.");
                    }

                    if (consulta.TiposComprobante.Length == 0)
                    {
                        return InformarFallaH15b(
                            "WSFEv1 no devolvió ningún tipo de comprobante válido.");
                    }

                    Console.WriteLine(
                        "Tipos de comprobante recibidos: {0}",
                        consulta.TiposComprobante.Length);
                    Console.WriteLine();
                    Console.WriteLine(ResultadoH15bAprobado);
                    return 0;
                }
            }
        }

        private static int EjecutarH16()
        {
            Console.Write("Ruta del archivo PFX: ");
            string rutaPfx = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(rutaPfx))
            {
                return InformarFallaH16("La ruta del archivo PFX es obligatoria.");
            }

            rutaPfx = rutaPfx.Trim().Trim('"');

            if (!File.Exists(rutaPfx))
            {
                return InformarFallaH16("El archivo PFX indicado no existe.");
            }

            Console.Write("Contraseña del PFX: ");

            using (SecureString contraseña = LeerContraseña())
            {
                X509Certificate2 certificado;

                try
                {
                    const X509KeyStorageFlags opciones = X509KeyStorageFlags.EphemeralKeySet;
                    certificado = new X509Certificate2(rutaPfx, contraseña, opciones);
                }
                catch (CryptographicException)
                {
                    return InformarFallaH16(
                        "No se pudo abrir el PFX. Verifique que el archivo sea válido y que la contraseña sea correcta.");
                }

                using (certificado)
                {
                    ValidarCertificado(certificado);
                    long cuit = ObtenerCuitDesdeCertificado(certificado);

                    DateTimeOffset ahora = DateTimeOffset.Now;
                    uint uniqueId = ObtenerUniqueId(ahora);
                    string generationTime = FormatearFecha(ahora.AddMinutes(-10));
                    string expirationTime = FormatearFecha(ahora.AddMinutes(10));
                    byte[] xmlTra = GenerarXmlTra(uniqueId, generationTime, expirationTime);
                    string cmsBase64 = FirmarCms(xmlTra, certificado);
                    ValidarCms(cmsBase64, xmlTra, certificado);

                    Console.WriteLine();
                    Console.WriteLine("Ambiente: HOMOLOGACION");
                    Console.WriteLine("Servicio WSAA: {0}", Servicio);

                    var clienteWsaa = new WsaaHomologacionClient();
                    string loginTicketResponseXml = clienteWsaa.LoginCms(cmsBase64);
                    LoginTicketValidado ticket = ValidarLoginTicketResponse(loginTicketResponseXml);

                    Console.WriteLine("LoginCms: OK");
                    Console.WriteLine("Token: RECIBIDO");
                    Console.WriteLine("Sign: RECIBIDO");
                    Console.WriteLine("CUIT desde certificado: VALIDADA");
                    Console.WriteLine("Servicio: WSFEv1");

                    var clienteWsfev1 = new Wsfev1HomologacionClient();
                    TiposComprobanteConsultaResult tipos = clienteWsfev1.FeParamGetTiposCbte(
                        ticket.Token,
                        ticket.Sign,
                        cuit);

                    foreach (WsfeMensaje evento in tipos.Eventos)
                    {
                        Console.WriteLine(
                            "Evento WSFEv1: {0} - {1}",
                            evento.Codigo,
                            SanitizarMensaje(evento.Mensaje));
                    }

                    if (tipos.Errores.Length > 0)
                    {
                        foreach (WsfeMensaje error in tipos.Errores)
                        {
                            Console.WriteLine(
                                "Error WSFEv1: {0} - {1}",
                                error.Codigo,
                                SanitizarMensaje(error.Mensaje));
                        }

                        return InformarFallaH16(
                            "FEParamGetTiposCbte devolvió errores funcionales.");
                    }

                    bool facturaCHabilitada = false;

                    foreach (TipoComprobante tipo in tipos.TiposComprobante)
                    {
                        if (tipo.Id == TipoComprobanteH16)
                        {
                            facturaCHabilitada = true;
                            break;
                        }
                    }

                    Console.WriteLine(
                        "Tipo 11 Factura C: {0}",
                        facturaCHabilitada ? "HABILITADO" : "NO HABILITADO");

                    if (!facturaCHabilitada)
                    {
                        return InformarFallaH16(
                            "FEParamGetTiposCbte no informó el tipo de comprobante 11.");
                    }

                    Console.WriteLine("Metodo: FECompUltimoAutorizado");
                    Console.WriteLine("Punto de venta consultado: {0}", PuntoVentaH16);
                    Console.WriteLine(
                        "Tipo de comprobante consultado: {0}",
                        TipoComprobanteH16);

                    UltimoAutorizadoConsultaResult ultimo =
                        clienteWsfev1.FeCompUltimoAutorizado(
                            ticket.Token,
                            ticket.Sign,
                            cuit,
                            PuntoVentaH16,
                            TipoComprobanteH16);

                    Console.WriteLine("Conexion WSFEv1: OK");

                    foreach (WsfeMensaje evento in ultimo.Eventos)
                    {
                        Console.WriteLine(
                            "Evento WSFEv1: {0} - {1}",
                            evento.Codigo,
                            SanitizarMensaje(evento.Mensaje));
                    }

                    if (ultimo.Errores.Length > 0)
                    {
                        bool puntoVentaNoHabilitado = false;

                        foreach (WsfeMensaje error in ultimo.Errores)
                        {
                            Console.WriteLine(
                                "Error WSFEv1: {0} - {1}",
                                error.Codigo,
                                SanitizarMensaje(error.Mensaje));

                            if (error.Codigo == 11002)
                            {
                                puntoVentaNoHabilitado = true;
                            }
                        }

                        return InformarFallaH16(
                            puntoVentaNoHabilitado
                                ? "ARCA informó que el punto de venta no está habilitado en WSFEv1 (11002)."
                                : "FECompUltimoAutorizado devolvió errores funcionales.");
                    }

                    if (!ultimo.PuntoVenta.HasValue
                        || ultimo.PuntoVenta.Value != PuntoVentaH16)
                    {
                        throw new Wsfev1InvalidResponseException(
                            "FECompUltimoAutorizado no confirmó el punto de venta solicitado.");
                    }

                    if (!ultimo.TipoComprobante.HasValue
                        || ultimo.TipoComprobante.Value != TipoComprobanteH16)
                    {
                        throw new Wsfev1InvalidResponseException(
                            "FECompUltimoAutorizado no confirmó el tipo de comprobante solicitado.");
                    }

                    Console.WriteLine(
                        "Ultimo comprobante informado: {0}",
                        ultimo.NumeroComprobante.HasValue
                            ? ultimo.NumeroComprobante.Value.ToString(CultureInfo.InvariantCulture)
                            : "NO INFORMADO");
                    Console.WriteLine();
                    Console.WriteLine(ResultadoH16Aprobado);
                    return 0;
                }
            }
        }

        private static SecureString LeerContraseña()
        {
            var contraseña = new SecureString();

            while (true)
            {
                ConsoleKeyInfo tecla = Console.ReadKey(true);

                if (tecla.Key == ConsoleKey.Enter)
                {
                    break;
                }

                if (tecla.Key == ConsoleKey.Backspace)
                {
                    if (contraseña.Length > 0)
                    {
                        contraseña.RemoveAt(contraseña.Length - 1);
                    }

                    continue;
                }

                if (!char.IsControl(tecla.KeyChar))
                {
                    contraseña.AppendChar(tecla.KeyChar);
                }
            }

            Console.WriteLine();
            contraseña.MakeReadOnly();
            return contraseña;
        }

        private static void ValidarCertificado(X509Certificate2 certificado)
        {
            if (!certificado.HasPrivateKey)
            {
                throw new InvalidOperationException("El certificado no contiene una clave privada.");
            }

            DateTime ahora = DateTime.Now;

            if (ahora < certificado.NotBefore)
            {
                throw new InvalidOperationException("El certificado todavía no se encuentra vigente.");
            }

            if (ahora > certificado.NotAfter)
            {
                throw new InvalidOperationException("El certificado está vencido.");
            }

            if (!string.Equals(certificado.GetKeyAlgorithm(), RsaOid, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("El certificado no utiliza una clave RSA compatible con WSAA.");
            }
        }

        private static long ObtenerCuitDesdeCertificado(X509Certificate2 certificado)
        {
            string subject = certificado.SubjectName.Decode(X500DistinguishedNameFlags.UseNewLines);
            MatchCollection coincidencias = Regex.Matches(
                subject,
                "^[ \\t]*SERIALNUMBER[ \\t]*=[ \\t]*CUIT[ \\t]+([0-9]{11})[ \\t]*\\r?$",
                RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.CultureInvariant);

            if (coincidencias.Count != 1)
            {
                throw new InvalidOperationException(
                    "No se pudo obtener inequívocamente la CUIT desde el certificado.");
            }

            string cuitTexto = coincidencias[0].Groups[1].Value;
            long cuit;

            if (cuitTexto.Length != 11
                || !long.TryParse(
                    cuitTexto,
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out cuit)
                || cuit <= 0)
            {
                throw new InvalidOperationException(
                    "La CUIT del certificado no es un entero positivo de exactamente 11 dígitos.");
            }

            return cuit;
        }

        private static uint ObtenerUniqueId(DateTimeOffset ahora)
        {
            long segundosUnix = ahora.ToUnixTimeSeconds();

            if (segundosUnix < uint.MinValue || segundosUnix > uint.MaxValue)
            {
                throw new InvalidOperationException("No se pudo generar un uniqueId unsignedInt válido.");
            }

            return (uint)segundosUnix;
        }

        private static string FormatearFecha(DateTimeOffset fecha)
        {
            return fecha.ToString("yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture);
        }

        private static byte[] GenerarXmlTra(uint uniqueId, string generationTime, string expirationTime)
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
                    xml.WriteStartElement("loginTicketRequest");
                    xml.WriteAttributeString("version", "1.0");
                    xml.WriteStartElement("header");
                    xml.WriteElementString("uniqueId", uniqueId.ToString(CultureInfo.InvariantCulture));
                    xml.WriteElementString("generationTime", generationTime);
                    xml.WriteElementString("expirationTime", expirationTime);
                    xml.WriteEndElement();
                    xml.WriteElementString("service", Servicio);
                    xml.WriteEndElement();
                    xml.WriteEndDocument();
                }

                return memoria.ToArray();
            }
        }

        private static string FirmarCms(byte[] xmlTra, X509Certificate2 certificado)
        {
            var contenido = new ContentInfo(xmlTra);
            var cms = new SignedCms(contenido, false);
            var firmante = new CmsSigner(SubjectIdentifierType.IssuerAndSerialNumber, certificado)
            {
                DigestAlgorithm = new Oid(Sha1Oid),
                IncludeOption = X509IncludeOption.EndCertOnly
            };

            cms.ComputeSignature(firmante);
            return Convert.ToBase64String(cms.Encode());
        }

        private static void ValidarCms(
            string cmsBase64,
            byte[] xmlOriginal,
            X509Certificate2 certificadoOriginal)
        {
            byte[] cmsCodificado = Convert.FromBase64String(cmsBase64);
            var cms = new SignedCms();
            cms.Decode(cmsCodificado);

            if (cms.Detached)
            {
                throw new InvalidOperationException("El CMS generado contiene una firma detached.");
            }

            if (cms.SignerInfos.Count != 1)
            {
                throw new InvalidOperationException("El CMS no contiene exactamente un firmante.");
            }

            SignerInfo firmante = cms.SignerInfos[0];

            if (cms.Certificates.Count == 0 || firmante.Certificate == null)
            {
                throw new InvalidOperationException("El CMS no incluye el certificado firmante.");
            }

            if (!string.Equals(
                firmante.Certificate.Thumbprint,
                certificadoOriginal.Thumbprint,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("El certificado incluido en el CMS no coincide con el firmante.");
            }

            if (!string.Equals(firmante.DigestAlgorithm.Value, Sha1Oid, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("El CMS no utiliza el algoritmo SHA1 requerido por WSAA.");
            }

            cms.CheckSignature(true);

            if (!ContenidosIguales(cms.ContentInfo.Content, xmlOriginal))
            {
                throw new InvalidOperationException("El contenido recuperado del CMS no coincide con el XML firmado.");
            }
        }

        private static bool ContenidosIguales(byte[] primero, byte[] segundo)
        {
            if (primero == null || segundo == null || primero.Length != segundo.Length)
            {
                return false;
            }

            for (int indice = 0; indice < primero.Length; indice++)
            {
                if (primero[indice] != segundo[indice])
                {
                    return false;
                }
            }

            return true;
        }

        private static LoginTicketValidado ValidarLoginTicketResponse(string loginTicketResponseXml)
        {
            if (string.IsNullOrWhiteSpace(loginTicketResponseXml))
            {
                throw new WsaaInvalidResponseException("LoginTicketResponse está vacío.");
            }

            XmlDocument documento;

            try
            {
                var configuracion = new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null,
                    MaxCharactersInDocument = 4 * 1024 * 1024
                };

                documento = new XmlDocument
                {
                    XmlResolver = null
                };

                using (var texto = new StringReader(loginTicketResponseXml))
                using (XmlReader lector = XmlReader.Create(texto, configuracion))
                {
                    documento.Load(lector);
                }
            }
            catch (XmlException)
            {
                throw new WsaaInvalidResponseException("LoginTicketResponse no contiene XML válido.");
            }

            XmlElement raiz = documento.DocumentElement;

            if (raiz == null || !string.Equals(
                raiz.LocalName,
                "loginTicketResponse",
                StringComparison.Ordinal))
            {
                throw new WsaaInvalidResponseException(
                    "El elemento raíz no es loginTicketResponse.");
            }

            decimal version;

            if (!decimal.TryParse(
                raiz.GetAttribute("version"),
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out version)
                || version != 1.0m)
            {
                throw new WsaaInvalidResponseException(
                    "La versión de LoginTicketResponse no es 1.0.");
            }

            XmlElement header = ObtenerElementoObligatorio(raiz, "header");
            XmlElement credentials = ObtenerElementoObligatorio(raiz, "credentials");

            string source = ObtenerTextoObligatorio(header, "source");
            ObtenerTextoObligatorio(header, "destination");

            if (source.IndexOf("cn=wsaahomo", StringComparison.OrdinalIgnoreCase) < 0)
            {
                throw new WsaaInvalidResponseException(
                    "El source recibido no corresponde a WSAA homologación.");
            }

            string uniqueIdRecibidoTexto = ObtenerTextoObligatorio(header, "uniqueId");
            uint uniqueIdRecibido;

            if (!uint.TryParse(
                uniqueIdRecibidoTexto,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out uniqueIdRecibido))
            {
                throw new WsaaInvalidResponseException(
                    "El uniqueId recibido no es un entero de 32 bits sin signo.");
            }

            string generationTime = ObtenerTextoObligatorio(header, "generationTime");
            string expirationTime = ObtenerTextoObligatorio(header, "expirationTime");
            DateTimeOffset generationTimeValor = ParsearFechaWsaa(generationTime, "generationTime");
            DateTimeOffset expirationTimeValor = ParsearFechaWsaa(expirationTime, "expirationTime");

            if (generationTimeValor >= expirationTimeValor)
            {
                throw new WsaaInvalidResponseException(
                    "generationTime no es anterior a expirationTime.");
            }

            if (expirationTimeValor <= DateTimeOffset.Now)
            {
                throw new WsaaInvalidResponseException("El ticket recibido está vencido.");
            }

            string token = ObtenerTextoObligatorio(credentials, "token");
            string sign = ObtenerTextoObligatorio(credentials, "sign");

            return new LoginTicketValidado(generationTime, expirationTime, token, sign);
        }

        private static XmlElement ObtenerElementoObligatorio(XmlElement padre, string nombreLocal)
        {
            XmlElement encontrado = null;

            foreach (XmlNode nodo in padre.ChildNodes)
            {
                var elemento = nodo as XmlElement;

                if (elemento == null
                    || !string.Equals(elemento.LocalName, nombreLocal, StringComparison.Ordinal))
                {
                    continue;
                }

                if (encontrado != null)
                {
                    throw new WsaaInvalidResponseException(
                        string.Format("LoginTicketResponse contiene más de un elemento {0}.", nombreLocal));
                }

                encontrado = elemento;
            }

            if (encontrado == null)
            {
                throw new WsaaInvalidResponseException(
                    string.Format("LoginTicketResponse no contiene el elemento {0}.", nombreLocal));
            }

            return encontrado;
        }

        private static string ObtenerTextoObligatorio(XmlElement padre, string nombreLocal)
        {
            XmlElement elemento = ObtenerElementoObligatorio(padre, nombreLocal);
            string valor = elemento.InnerText;

            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new WsaaInvalidResponseException(
                    string.Format("El elemento {0} está vacío.", nombreLocal));
            }

            return valor.Trim();
        }

        private static DateTimeOffset ParsearFechaWsaa(string valor, string nombreCampo)
        {
            try
            {
                return XmlConvert.ToDateTimeOffset(valor);
            }
            catch (FormatException)
            {
                throw new WsaaInvalidResponseException(
                    string.Format("{0} no contiene una fecha XML válida.", nombreCampo));
            }
        }

        private static bool EsErrorDeCertificadoOAutorizacion(WsaaSoapFaultException ex)
        {
            string detalle = string.Concat(ex.Codigo, " ", ex.Message);

            return detalle.IndexOf("coe.", StringComparison.OrdinalIgnoreCase) >= 0
                || detalle.IndexOf("cms.cert.", StringComparison.OrdinalIgnoreCase) >= 0
                || detalle.IndexOf("cms.sign.", StringComparison.OrdinalIgnoreCase) >= 0
                || detalle.IndexOf("notAuthorized", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string SanitizarMensaje(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return "sin detalle";
            }

            string mensaje = valor.Replace('\r', ' ').Replace('\n', ' ').Trim();
            mensaje = Regex.Replace(
                mensaje,
                "[A-Za-z0-9+/=]{80,}",
                "[dato extenso omitido]",
                RegexOptions.CultureInvariant);
            mensaje = Regex.Replace(
                mensaje,
                "(?<![0-9])[0-9]{11}(?![0-9])",
                "[identificador omitido]",
                RegexOptions.CultureInvariant);

            const int longitudMaxima = 500;

            if (mensaje.Length > longitudMaxima)
            {
                mensaje = mensaje.Substring(0, longitudMaxima) + "...";
            }

            return mensaje;
        }

        private sealed class LoginTicketValidado
        {
            public LoginTicketValidado(
                string generationTime,
                string expirationTime,
                string token,
                string sign)
            {
                GenerationTime = generationTime;
                ExpirationTime = expirationTime;
                Token = token;
                Sign = sign;
            }

            public string GenerationTime { get; private set; }

            public string ExpirationTime { get; private set; }

            public string Token { get; private set; }

            public string Sign { get; private set; }
        }

        private static int InformarFalla(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", mensaje);
            Console.WriteLine(ResultadoFalla);
            return 1;
        }

        private static int InformarFallaH14(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", mensaje);
            Console.WriteLine(ResultadoH14Falla);
            return 1;
        }

        private static int InformarFallaH15(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", mensaje);
            Console.WriteLine(ResultadoH15Falla);
            return 1;
        }

        private static int InformarFallaH15b(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", mensaje);
            Console.WriteLine(ResultadoH15bFalla);
            return 1;
        }

        private static int InformarFallaH16(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", mensaje);
            Console.WriteLine(ResultadoH16Falla);
            return 1;
        }
    }
}
