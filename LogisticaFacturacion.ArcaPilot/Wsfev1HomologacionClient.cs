using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class Wsfev1HomologacionClient
    {
        public const string Endpoint = "https://wswhomo.afip.gov.ar/wsfev1/service.asmx";

        private const string HostHomologacion = "wswhomo.afip.gov.ar";
        private const string RutaServicio = "/wsfev1/service.asmx";
        private const string SoapEnvelopeNamespace = "http://schemas.xmlsoap.org/soap/envelope/";
        private const string Wsfev1Namespace = "http://ar.gov.afip.dif.FEV1/";
        private const string FedummySoapAction = "http://ar.gov.afip.dif.FEV1/FEDummy";
        private const string PuntosVentaSoapAction =
            "http://ar.gov.afip.dif.FEV1/FEParamGetPtosVenta";
        private const string TiposCbteSoapAction =
            "http://ar.gov.afip.dif.FEV1/FEParamGetTiposCbte";
        private const string UltimoAutorizadoSoapAction =
            "http://ar.gov.afip.dif.FEV1/FECompUltimoAutorizado";
        private const string CondicionIvaReceptorSoapAction =
            "http://ar.gov.afip.dif.FEV1/FEParamGetCondicionIvaReceptor";
        private const string CaeSolicitarSoapAction =
            "http://ar.gov.afip.dif.FEV1/FECAESolicitar";
        private const string ComprobanteConsultarSoapAction =
            "http://ar.gov.afip.dif.FEV1/FECompConsultar";

        public FedummyResult Fedummy()
        {
            Uri endpoint = ObtenerEndpointHomologacion();
            byte[] solicitudSoap = CrearSolicitudSoap();

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            var solicitud = (HttpWebRequest)WebRequest.Create(endpoint);
            solicitud.Method = "POST";
            solicitud.ContentType = "text/xml; charset=utf-8";
            solicitud.Accept = "text/xml";
            solicitud.Headers["SOAPAction"] = "\"" + FedummySoapAction + "\"";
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
                        Wsfev1SoapFaultException soapFault = IntentarLeerSoapFault(respuesta);

                        if (soapFault != null)
                        {
                            throw soapFault;
                        }

                        throw new Wsfev1InvalidResponseException(
                            string.Format(
                                "WSFEv1 devolvió HTTP {0} sin un SOAP Fault válido.",
                                (int)respuesta.StatusCode));
                    }
                }

                bool esTls = ex.Status == WebExceptionStatus.SecureChannelFailure
                    || ex.Status == WebExceptionStatus.TrustFailure;

                string mensaje = esTls
                    ? "No se pudo establecer el canal TLS con WSFEv1 homologación."
                    : string.Format(
                        "No se pudo completar la comunicación con WSFEv1 homologación ({0}).",
                        ex.Status);

                throw new Wsfev1TransportException(mensaje, esTls, ex);
            }
        }

        public PuntosVentaConsultaResult FeParamGetPtosVenta(string token, string sign, long cuit)
        {
            ValidarAutenticacion(token, sign, cuit);
            byte[] solicitudSoap = CrearSolicitudAutenticada(
                "FEParamGetPtosVenta",
                token,
                sign,
                cuit);
            XmlDocument respuesta = EnviarSolicitudAutenticada(
                solicitudSoap,
                PuntosVentaSoapAction);
            return ExtraerPuntosVenta(respuesta);
        }

        public TiposComprobanteConsultaResult FeParamGetTiposCbte(
            string token,
            string sign,
            long cuit)
        {
            ValidarAutenticacion(token, sign, cuit);
            byte[] solicitudSoap = CrearSolicitudAutenticada(
                "FEParamGetTiposCbte",
                token,
                sign,
                cuit);
            XmlDocument respuesta = EnviarSolicitudAutenticada(
                solicitudSoap,
                TiposCbteSoapAction);
            return ExtraerTiposComprobante(respuesta);
        }

        public UltimoAutorizadoConsultaResult FeCompUltimoAutorizado(
            string token,
            string sign,
            long cuit,
            int puntoVenta,
            int tipoComprobante)
        {
            ValidarAutenticacion(token, sign, cuit);

            if (puntoVenta <= 0)
            {
                throw new InvalidOperationException("El punto de venta debe ser mayor que cero.");
            }

            if (tipoComprobante <= 0)
            {
                throw new InvalidOperationException("El tipo de comprobante debe ser mayor que cero.");
            }

            byte[] solicitudSoap = CrearSolicitudAutenticada(
                "FECompUltimoAutorizado",
                token,
                sign,
                cuit,
                delegate(XmlWriter xml)
                {
                    xml.WriteElementString(
                        "wsfe",
                        "PtoVta",
                        Wsfev1Namespace,
                        puntoVenta.ToString(CultureInfo.InvariantCulture));
                    xml.WriteElementString(
                        "wsfe",
                        "CbteTipo",
                        Wsfev1Namespace,
                        tipoComprobante.ToString(CultureInfo.InvariantCulture));
                });

            XmlDocument respuesta = EnviarSolicitudAutenticada(
                solicitudSoap,
                UltimoAutorizadoSoapAction);
            return ExtraerUltimoAutorizado(respuesta);
        }

        public CondicionesIvaReceptorConsultaResult FeParamGetCondicionIvaReceptor(
            string token, string sign, long cuit, string claseComprobante)
        {
            ValidarAutenticacion(token, sign, cuit);

            if (string.IsNullOrWhiteSpace(claseComprobante))
            {
                throw new InvalidOperationException("La clase de comprobante es obligatoria.");
            }

            byte[] solicitudSoap = CrearSolicitudAutenticada(
                "FEParamGetCondicionIvaReceptor", token, sign, cuit,
                delegate(XmlWriter xml)
                {
                    xml.WriteElementString("wsfe", "ClaseCmp", Wsfev1Namespace, claseComprobante);
                });

            return ExtraerCondicionesIvaReceptor(
                EnviarSolicitudAutenticada(solicitudSoap, CondicionIvaReceptorSoapAction));
        }

        public FeCaeResultado FeCaeSolicitar(
            string token, string sign, long cuit, FeCaeSolicitud solicitud)
        {
            ValidarAutenticacion(token, sign, cuit);
            if (solicitud == null) throw new ArgumentNullException("solicitud");
            solicitud.Validar();

            byte[] solicitudSoap = CrearSolicitudAutenticada(
                "FECAESolicitar", token, sign, cuit,
                delegate(XmlWriter xml) { EscribirSolicitudCae(xml, solicitud); });

            return ExtraerCaeResultado(
                EnviarSolicitudAutenticada(solicitudSoap, CaeSolicitarSoapAction));
        }

        public ComprobanteConsultaResult FeCompConsultar(
            string token, string sign, long cuit,
            int tipoComprobante, long numeroComprobante, int puntoVenta)
        {
            ValidarAutenticacion(token, sign, cuit);
            if (tipoComprobante <= 0 || numeroComprobante <= 0 || puntoVenta <= 0)
                throw new InvalidOperationException("Los datos del comprobante a consultar no son válidos.");

            byte[] solicitudSoap = CrearSolicitudAutenticada(
                "FECompConsultar", token, sign, cuit,
                delegate(XmlWriter xml)
                {
                    xml.WriteStartElement("wsfe", "FeCompConsReq", Wsfev1Namespace);
                    EscribirEntero(xml, "CbteTipo", tipoComprobante);
                    EscribirEntero(xml, "CbteNro", numeroComprobante);
                    EscribirEntero(xml, "PtoVta", puntoVenta);
                    xml.WriteEndElement();
                });

            return ExtraerComprobanteConsulta(
                EnviarSolicitudAutenticada(solicitudSoap, ComprobanteConsultarSoapAction));
        }

        private static void EscribirSolicitudCae(XmlWriter xml, FeCaeSolicitud s)
        {
            xml.WriteStartElement("wsfe", "FeCAEReq", Wsfev1Namespace);
            xml.WriteStartElement("wsfe", "FeCabReq", Wsfev1Namespace);
            EscribirEntero(xml, "CantReg", 1);
            EscribirEntero(xml, "PtoVta", s.PuntoVenta);
            EscribirEntero(xml, "CbteTipo", s.TipoComprobante);
            xml.WriteEndElement();
            xml.WriteStartElement("wsfe", "FeDetReq", Wsfev1Namespace);
            xml.WriteStartElement("wsfe", "FECAEDetRequest", Wsfev1Namespace);
            EscribirEntero(xml, "Concepto", s.Concepto);
            EscribirEntero(xml, "DocTipo", s.DocTipo);
            EscribirEntero(xml, "DocNro", s.DocNro);
            EscribirEntero(xml, "CbteDesde", s.NumeroComprobante);
            EscribirEntero(xml, "CbteHasta", s.NumeroComprobante);
            EscribirTexto(xml, "CbteFch", s.Fecha);
            EscribirDecimal(xml, "ImpTotal", s.ImporteTotal);
            EscribirDecimal(xml, "ImpTotConc", s.ImporteNoGravado);
            EscribirDecimal(xml, "ImpNeto", s.ImporteNeto);
            EscribirDecimal(xml, "ImpOpEx", s.ImporteExento);
            EscribirDecimal(xml, "ImpTrib", s.ImporteTributos);
            EscribirDecimal(xml, "ImpIVA", s.ImporteIva);
            EscribirTexto(xml, "FchServDesde", s.FechaServicioDesde);
            EscribirTexto(xml, "FchServHasta", s.FechaServicioHasta);
            EscribirTexto(xml, "FchVtoPago", s.FechaVencimientoPago);
            EscribirTexto(xml, "MonId", s.Moneda);
            EscribirDecimal(xml, "MonCotiz", s.CotizacionMoneda);
            EscribirEntero(xml, "CondicionIVAReceptorId", s.CondicionIvaReceptorId);
            xml.WriteEndElement();
            xml.WriteEndElement();
            xml.WriteEndElement();
        }

        private static void EscribirEntero(XmlWriter xml, string nombre, long valor)
        {
            xml.WriteElementString("wsfe", nombre, Wsfev1Namespace,
                valor.ToString(CultureInfo.InvariantCulture));
        }

        private static void EscribirDecimal(XmlWriter xml, string nombre, decimal valor)
        {
            xml.WriteElementString("wsfe", nombre, Wsfev1Namespace,
                valor.ToString("0.00######", CultureInfo.InvariantCulture));
        }

        private static void EscribirTexto(XmlWriter xml, string nombre, string valor)
        {
            xml.WriteElementString("wsfe", nombre, Wsfev1Namespace, valor);
        }

        private static void ValidarAutenticacion(string token, string sign, long cuit)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new InvalidOperationException("El Token requerido por WSFEv1 está vacío.");
            }

            if (string.IsNullOrWhiteSpace(sign))
            {
                throw new InvalidOperationException("El Sign requerido por WSFEv1 está vacío.");
            }

            if (cuit <= 0 || cuit.ToString(CultureInfo.InvariantCulture).Length != 11)
            {
                throw new InvalidOperationException("La CUIT requerida por WSFEv1 no es válida.");
            }
        }

        private static XmlDocument EnviarSolicitudAutenticada(
            byte[] solicitudSoap,
            string soapAction)
        {
            Uri endpoint = ObtenerEndpointHomologacion();
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            var solicitud = (HttpWebRequest)WebRequest.Create(endpoint);
            solicitud.Method = "POST";
            solicitud.ContentType = "text/xml; charset=utf-8";
            solicitud.Accept = "text/xml";
            solicitud.Headers["SOAPAction"] = "\"" + soapAction + "\"";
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
                    XmlDocument documento;

                    try
                    {
                        documento = CargarXml(respuesta.GetResponseStream());
                    }
                    catch (XmlException)
                    {
                        throw new Wsfev1InvalidResponseException(
                            "La respuesta SOAP de WSFEv1 no contiene XML válido.");
                    }

                    Wsfev1SoapFaultException soapFault = CrearSoapFault(documento);

                    if (soapFault != null)
                    {
                        throw soapFault;
                    }

                    return documento;
                }
            }
            catch (WebException ex)
            {
                var respuesta = ex.Response as HttpWebResponse;

                if (respuesta != null)
                {
                    using (respuesta)
                    {
                        Wsfev1SoapFaultException soapFault = IntentarLeerSoapFault(respuesta);

                        if (soapFault != null)
                        {
                            throw soapFault;
                        }

                        throw new Wsfev1InvalidResponseException(
                            string.Format(
                                "WSFEv1 devolvió HTTP {0} sin un SOAP Fault válido.",
                                (int)respuesta.StatusCode));
                    }
                }

                bool esTls = ex.Status == WebExceptionStatus.SecureChannelFailure
                    || ex.Status == WebExceptionStatus.TrustFailure;

                string mensaje = esTls
                    ? "No se pudo establecer el canal TLS con WSFEv1 homologación."
                    : string.Format(
                        "No se pudo completar la comunicación con WSFEv1 homologación ({0}).",
                        ex.Status);

                throw new Wsfev1TransportException(mensaje, esTls, ex);
            }
        }

        private static byte[] CrearSolicitudAutenticada(
            string operacion,
            string token,
            string sign,
            long cuit)
        {
            return CrearSolicitudAutenticada(
                operacion,
                token,
                sign,
                cuit,
                null);
        }

        private static byte[] CrearSolicitudAutenticada(
            string operacion,
            string token,
            string sign,
            long cuit,
            Action<XmlWriter> escribirParametros)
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
                    xml.WriteStartElement("soap", "Header", SoapEnvelopeNamespace);
                    xml.WriteEndElement();
                    xml.WriteStartElement("soap", "Body", SoapEnvelopeNamespace);
                    xml.WriteStartElement("wsfe", operacion, Wsfev1Namespace);
                    xml.WriteStartElement("wsfe", "Auth", Wsfev1Namespace);
                    xml.WriteElementString("wsfe", "Token", Wsfev1Namespace, token);
                    xml.WriteElementString("wsfe", "Sign", Wsfev1Namespace, sign);
                    xml.WriteElementString(
                        "wsfe",
                        "Cuit",
                        Wsfev1Namespace,
                        cuit.ToString(CultureInfo.InvariantCulture));
                    xml.WriteEndElement();

                    if (escribirParametros != null)
                    {
                        escribirParametros(xml);
                    }

                    xml.WriteEndElement();
                    xml.WriteEndElement();
                    xml.WriteEndElement();
                    xml.WriteEndDocument();
                }

                return memoria.ToArray();
            }
        }

        private static PuntosVentaConsultaResult ExtraerPuntosVenta(XmlDocument documento)
        {
            var namespaces = new XmlNamespaceManager(documento.NameTable);
            namespaces.AddNamespace("soap", SoapEnvelopeNamespace);
            namespaces.AddNamespace("wsfe", Wsfev1Namespace);

            XmlNode respuesta = ObtenerNodoUnico(
                documento,
                "/soap:Envelope/soap:Body/wsfe:FEParamGetPtosVentaResponse",
                namespaces,
                "La respuesta SOAP no contiene exactamente un FEParamGetPtosVentaResponse.");

            XmlNode resultado = ObtenerNodoUnico(
                respuesta,
                "wsfe:FEParamGetPtosVentaResult",
                namespaces,
                "FEParamGetPtosVentaResponse no contiene exactamente un FEParamGetPtosVentaResult.");

            PuntoVenta[] puntosVenta = LeerPuntosVenta(resultado, namespaces);
            WsfeMensaje[] errores = LeerMensajes(resultado, "Errors", "Err", namespaces);
            WsfeMensaje[] eventos = LeerMensajes(resultado, "Events", "Evt", namespaces);

            return new PuntosVentaConsultaResult(puntosVenta, errores, eventos);
        }

        private static TiposComprobanteConsultaResult ExtraerTiposComprobante(
            XmlDocument documento)
        {
            var namespaces = new XmlNamespaceManager(documento.NameTable);
            namespaces.AddNamespace("soap", SoapEnvelopeNamespace);
            namespaces.AddNamespace("wsfe", Wsfev1Namespace);

            XmlNode respuesta = ObtenerNodoUnico(
                documento,
                "/soap:Envelope/soap:Body/wsfe:FEParamGetTiposCbteResponse",
                namespaces,
                "La respuesta SOAP no contiene exactamente un FEParamGetTiposCbteResponse.");

            XmlNode resultado = ObtenerNodoUnico(
                respuesta,
                "wsfe:FEParamGetTiposCbteResult",
                namespaces,
                "FEParamGetTiposCbteResponse no contiene exactamente un FEParamGetTiposCbteResult.");

            WsfeMensaje[] errores = LeerMensajes(resultado, "Errors", "Err", namespaces);
            WsfeMensaje[] eventos = LeerMensajes(resultado, "Events", "Evt", namespaces);
            TipoComprobante[] tiposComprobante = LeerTiposComprobante(
                resultado,
                namespaces,
                errores.Length > 0);

            return new TiposComprobanteConsultaResult(
                tiposComprobante,
                errores,
                eventos);
        }

        private static UltimoAutorizadoConsultaResult ExtraerUltimoAutorizado(
            XmlDocument documento)
        {
            var namespaces = new XmlNamespaceManager(documento.NameTable);
            namespaces.AddNamespace("soap", SoapEnvelopeNamespace);
            namespaces.AddNamespace("wsfe", Wsfev1Namespace);

            XmlNode respuesta = ObtenerNodoUnico(
                documento,
                "/soap:Envelope/soap:Body/wsfe:FECompUltimoAutorizadoResponse",
                namespaces,
                "La respuesta SOAP no contiene exactamente un FECompUltimoAutorizadoResponse.");

            XmlNode resultado = ObtenerNodoUnico(
                respuesta,
                "wsfe:FECompUltimoAutorizadoResult",
                namespaces,
                "FECompUltimoAutorizadoResponse no contiene exactamente un FECompUltimoAutorizadoResult.");

            WsfeMensaje[] errores = LeerMensajes(resultado, "Errors", "Err", namespaces);
            WsfeMensaje[] eventos = LeerMensajes(resultado, "Events", "Evt", namespaces);
            long? puntoVentaValor = ObtenerNumeroOpcionalUnico(
                resultado,
                "PtoVta",
                namespaces);
            long? tipoComprobanteValor = ObtenerNumeroOpcionalUnico(
                resultado,
                "CbteTipo",
                namespaces);
            long? numeroComprobante = ObtenerNumeroOpcionalUnico(
                resultado,
                "CbteNro",
                namespaces);

            if (errores.Length == 0
                && (!puntoVentaValor.HasValue || !tipoComprobanteValor.HasValue))
            {
                throw new Wsfev1InvalidResponseException(
                    "La respuesta sin errores no informa PtoVta y CbteTipo.");
            }

            if (puntoVentaValor.HasValue
                && (puntoVentaValor.Value < 0 || puntoVentaValor.Value > int.MaxValue))
            {
                throw new Wsfev1InvalidResponseException(
                    "FECompUltimoAutorizadoResult contiene un PtoVta inválido.");
            }

            if (tipoComprobanteValor.HasValue
                && (tipoComprobanteValor.Value < 0 || tipoComprobanteValor.Value > int.MaxValue))
            {
                throw new Wsfev1InvalidResponseException(
                    "FECompUltimoAutorizadoResult contiene un CbteTipo inválido.");
            }

            if (numeroComprobante.HasValue && numeroComprobante.Value < 0)
            {
                throw new Wsfev1InvalidResponseException(
                    "FECompUltimoAutorizadoResult contiene un CbteNro inválido.");
            }

            return new UltimoAutorizadoConsultaResult(
                puntoVentaValor.HasValue ? (int?)puntoVentaValor.Value : null,
                tipoComprobanteValor.HasValue ? (int?)tipoComprobanteValor.Value : null,
                numeroComprobante,
                errores,
                eventos);
        }

        private static CondicionesIvaReceptorConsultaResult ExtraerCondicionesIvaReceptor(
            XmlDocument documento)
        {
            XmlNamespaceManager ns = CrearNamespaces(documento);
            XmlNode respuesta = ObtenerNodoUnico(documento,
                "/soap:Envelope/soap:Body/wsfe:FEParamGetCondicionIvaReceptorResponse", ns,
                "La respuesta SOAP no contiene exactamente un FEParamGetCondicionIvaReceptorResponse.");
            XmlNode resultado = ObtenerNodoUnico(respuesta,
                "wsfe:FEParamGetCondicionIvaReceptorResult", ns,
                "La respuesta no contiene exactamente un FEParamGetCondicionIvaReceptorResult.");
            WsfeMensaje[] errores = LeerMensajes(resultado, "Errors", "Err", ns);
            WsfeMensaje[] eventos = LeerMensajes(resultado, "Events", "Evt", ns);
            var condiciones = new List<CondicionIvaReceptor>();
            XmlNode resultGet = resultado.SelectSingleNode("wsfe:ResultGet", ns);

            if (resultGet == null && errores.Length == 0)
                throw new Wsfev1InvalidResponseException("La consulta de condición IVA no contiene ResultGet.");

            if (resultGet != null)
            {
                foreach (XmlNode nodo in resultGet.SelectNodes("wsfe:CondicionIvaReceptor", ns))
                {
                    int id = ObtenerIntObligatorio(nodo, "Id", ns);
                    string desc = ObtenerTextoObligatorioUnico(nodo, "Desc", ns);
                    string clase = ObtenerTextoObligatorioUnico(nodo, "Cmp_Clase", ns);
                    condiciones.Add(new CondicionIvaReceptor(id, desc, clase));
                }
            }

            return new CondicionesIvaReceptorConsultaResult(condiciones.ToArray(), errores, eventos);
        }

        private static FeCaeResultado ExtraerCaeResultado(XmlDocument documento)
        {
            XmlNamespaceManager ns = CrearNamespaces(documento);
            XmlNode respuesta = ObtenerNodoUnico(documento,
                "/soap:Envelope/soap:Body/wsfe:FECAESolicitarResponse", ns,
                "La respuesta SOAP no contiene exactamente un FECAESolicitarResponse.");
            XmlNode resultado = ObtenerNodoUnico(respuesta, "wsfe:FECAESolicitarResult", ns,
                "FECAESolicitarResponse no contiene exactamente un FECAESolicitarResult.");
            WsfeMensaje[] errores = LeerMensajes(resultado, "Errors", "Err", ns);
            WsfeMensaje[] eventos = LeerMensajes(resultado, "Events", "Evt", ns);
            XmlNode cab = resultado.SelectSingleNode("wsfe:FeCabResp", ns);
            if (cab == null)
                throw new Wsfev1InvalidResponseException("FECAESolicitarResult no contiene FeCabResp.");

            int ptoVta = ObtenerIntObligatorio(cab, "PtoVta", ns);
            int cbteTipo = ObtenerIntObligatorio(cab, "CbteTipo", ns);
            int cantReg = ObtenerIntObligatorio(cab, "CantReg", ns);
            string fchProceso = ObtenerTextoObligatorioUnico(cab, "FchProceso", ns);
            string resultadoCab = ObtenerTextoObligatorioUnico(cab, "Resultado", ns);
            var detalles = new List<FeCaeDetalleResultado>();
            XmlNode contenedor = resultado.SelectSingleNode("wsfe:FeDetResp", ns);
            if (contenedor != null)
            {
                foreach (XmlNode det in contenedor.SelectNodes("wsfe:FECAEDetResponse", ns))
                {
                    detalles.Add(new FeCaeDetalleResultado(
                        ObtenerIntObligatorio(det, "Concepto", ns),
                        ObtenerIntObligatorio(det, "DocTipo", ns),
                        ObtenerLongObligatorio(det, "DocNro", ns),
                        ObtenerLongObligatorio(det, "CbteDesde", ns),
                        ObtenerLongObligatorio(det, "CbteHasta", ns),
                        ObtenerTextoOpcionalUnico(det, "CbteFch", ns),
                        ObtenerTextoOpcionalUnico(det, "Resultado", ns),
                        ObtenerTextoOpcionalUnico(det, "CAE", ns),
                        ObtenerTextoOpcionalUnico(det, "CAEFchVto", ns),
                        LeerMensajes(det, "Observaciones", "Obs", ns)));
                }
            }

            return new FeCaeResultado(ptoVta, cbteTipo, cantReg, fchProceso,
                resultadoCab, detalles.ToArray(), errores, eventos);
        }

        private static ComprobanteConsultaResult ExtraerComprobanteConsulta(XmlDocument documento)
        {
            XmlNamespaceManager ns = CrearNamespaces(documento);
            XmlNode respuesta = ObtenerNodoUnico(documento,
                "/soap:Envelope/soap:Body/wsfe:FECompConsultarResponse", ns,
                "La respuesta SOAP no contiene exactamente un FECompConsultarResponse.");
            XmlNode resultado = ObtenerNodoUnico(respuesta, "wsfe:FECompConsultarResult", ns,
                "FECompConsultarResponse no contiene exactamente un FECompConsultarResult.");
            WsfeMensaje[] errores = LeerMensajes(resultado, "Errors", "Err", ns);
            WsfeMensaje[] eventos = LeerMensajes(resultado, "Events", "Evt", ns);
            XmlNode det = resultado.SelectSingleNode("wsfe:ResultGet", ns);
            if (det == null)
                return new ComprobanteConsultaResult(null, errores, eventos);

            var comprobante = new ComprobanteConsultado(
                ObtenerIntObligatorio(det, "Concepto", ns),
                ObtenerIntObligatorio(det, "DocTipo", ns),
                ObtenerLongObligatorio(det, "DocNro", ns),
                ObtenerLongObligatorio(det, "CbteDesde", ns),
                ObtenerLongObligatorio(det, "CbteHasta", ns),
                ObtenerTextoOpcionalUnico(det, "CbteFch", ns),
                ObtenerDecimalObligatorio(det, "ImpTotal", ns),
                ObtenerDecimalObligatorio(det, "ImpTotConc", ns),
                ObtenerDecimalObligatorio(det, "ImpNeto", ns),
                ObtenerDecimalObligatorio(det, "ImpOpEx", ns),
                ObtenerDecimalObligatorio(det, "ImpTrib", ns),
                ObtenerDecimalObligatorio(det, "ImpIVA", ns),
                ObtenerTextoOpcionalUnico(det, "FchServDesde", ns),
                ObtenerTextoOpcionalUnico(det, "FchServHasta", ns),
                ObtenerTextoOpcionalUnico(det, "FchVtoPago", ns),
                ObtenerTextoObligatorioUnico(det, "MonId", ns),
                ObtenerDecimalObligatorio(det, "MonCotiz", ns),
                ObtenerTextoOpcionalUnico(det, "Resultado", ns),
                ObtenerTextoOpcionalUnico(det, "CodAutorizacion", ns),
                ObtenerTextoOpcionalUnico(det, "EmisionTipo", ns),
                ObtenerTextoOpcionalUnico(det, "FchVto", ns),
                ObtenerTextoOpcionalUnico(det, "FchProceso", ns),
                ObtenerIntObligatorio(det, "PtoVta", ns),
                ObtenerIntObligatorio(det, "CbteTipo", ns),
                LeerMensajes(det, "Observaciones", "Obs", ns));
            return new ComprobanteConsultaResult(comprobante, errores, eventos);
        }

        private static XmlNamespaceManager CrearNamespaces(XmlDocument documento)
        {
            var ns = new XmlNamespaceManager(documento.NameTable);
            ns.AddNamespace("soap", SoapEnvelopeNamespace);
            ns.AddNamespace("wsfe", Wsfev1Namespace);
            return ns;
        }

        private static int ObtenerIntObligatorio(XmlNode padre, string nombre, XmlNamespaceManager ns)
        {
            long valor = ObtenerLongObligatorio(padre, nombre, ns);
            if (valor < int.MinValue || valor > int.MaxValue)
                throw new Wsfev1InvalidResponseException("El elemento " + nombre + " está fuera de rango.");
            return (int)valor;
        }

        private static long ObtenerLongObligatorio(XmlNode padre, string nombre, XmlNamespaceManager ns)
        {
            string texto = ObtenerTextoObligatorioUnico(padre, nombre, ns);
            long valor;
            if (!long.TryParse(texto, NumberStyles.Integer, CultureInfo.InvariantCulture, out valor))
                throw new Wsfev1InvalidResponseException("El elemento " + nombre + " no es un entero válido.");
            return valor;
        }

        private static decimal ObtenerDecimalObligatorio(XmlNode padre, string nombre, XmlNamespaceManager ns)
        {
            string texto = ObtenerTextoObligatorioUnico(padre, nombre, ns);
            decimal valor;
            if (!decimal.TryParse(texto, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out valor))
                throw new Wsfev1InvalidResponseException("El elemento " + nombre + " no es un decimal válido.");
            return valor;
        }

        private static TipoComprobante[] LeerTiposComprobante(
            XmlNode resultado,
            XmlNamespaceManager namespaces,
            bool permitirResultadoAusente)
        {
            XmlNodeList contenedores = resultado.SelectNodes("wsfe:ResultGet", namespaces);

            if (contenedores == null || contenedores.Count == 0)
            {
                if (permitirResultadoAusente)
                {
                    return new TipoComprobante[0];
                }

                throw new Wsfev1InvalidResponseException(
                    "FEParamGetTiposCbteResult no contiene ResultGet.");
            }

            if (contenedores.Count != 1)
            {
                throw new Wsfev1InvalidResponseException(
                    "FEParamGetTiposCbteResult contiene más de un ResultGet.");
            }

            var tiposComprobante = new List<TipoComprobante>();
            XmlNodeList nodos = contenedores[0].SelectNodes("wsfe:CbteTipo", namespaces);

            if (nodos == null)
            {
                return tiposComprobante.ToArray();
            }

            foreach (XmlNode nodo in nodos)
            {
                string idTexto = ObtenerTextoObligatorioUnico(nodo, "Id", namespaces);
                int id;

                if (!int.TryParse(
                    idTexto,
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out id)
                    || id <= 0)
                {
                    throw new Wsfev1InvalidResponseException(
                        "Un tipo de comprobante contiene un Id inválido.");
                }

                string descripcion = ObtenerTextoObligatorioUnico(
                    nodo,
                    "Desc",
                    namespaces);
                string fechaDesde = ObtenerTextoObligatorioUnico(
                    nodo,
                    "FchDesde",
                    namespaces);
                string fechaHasta = ObtenerTextoOpcionalUnico(
                    nodo,
                    "FchHasta",
                    namespaces);

                ValidarFechaParametro(fechaDesde, "FchDesde");

                tiposComprobante.Add(
                    new TipoComprobante(id, descripcion, fechaDesde, fechaHasta));
            }

            return tiposComprobante.ToArray();
        }

        private static void ValidarFechaParametro(string valor, string nombre)
        {
            DateTime fecha;

            if (!DateTime.TryParseExact(
                valor,
                "yyyyMMdd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out fecha))
            {
                throw new Wsfev1InvalidResponseException(
                    string.Format(
                        "Un tipo de comprobante contiene un valor {0} inválido.",
                        nombre));
            }
        }

        private static PuntoVenta[] LeerPuntosVenta(
            XmlNode resultado,
            XmlNamespaceManager namespaces)
        {
            XmlNodeList contenedores = resultado.SelectNodes("wsfe:ResultGet", namespaces);

            if (contenedores == null || contenedores.Count == 0)
            {
                return new PuntoVenta[0];
            }

            if (contenedores.Count != 1)
            {
                throw new Wsfev1InvalidResponseException(
                    "FEParamGetPtosVentaResult contiene más de un ResultGet.");
            }

            var puntosVenta = new List<PuntoVenta>();
            XmlNodeList nodos = contenedores[0].SelectNodes("wsfe:PtoVenta", namespaces);

            if (nodos == null)
            {
                return puntosVenta.ToArray();
            }

            foreach (XmlNode nodo in nodos)
            {
                string nroTexto = ObtenerTextoObligatorioUnico(nodo, "Nro", namespaces);
                int nro;

                if (!int.TryParse(
                    nroTexto,
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out nro)
                    || nro <= 0)
                {
                    throw new Wsfev1InvalidResponseException(
                        "Un punto de venta contiene un Nro inválido.");
                }

                string emisionTipo = ObtenerTextoObligatorioUnico(
                    nodo,
                    "EmisionTipo",
                    namespaces);
                string bloqueado = ObtenerTextoObligatorioUnico(
                    nodo,
                    "Bloqueado",
                    namespaces);

                if (!string.Equals(bloqueado, "S", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(bloqueado, "N", StringComparison.OrdinalIgnoreCase))
                {
                    throw new Wsfev1InvalidResponseException(
                        "Un punto de venta contiene un valor Bloqueado inválido.");
                }

                string fechaBaja = ObtenerTextoOpcionalUnico(nodo, "FchBaja", namespaces);
                puntosVenta.Add(new PuntoVenta(nro, emisionTipo, bloqueado, fechaBaja));
            }

            return puntosVenta.ToArray();
        }

        private static WsfeMensaje[] LeerMensajes(
            XmlNode resultado,
            string nombreContenedor,
            string nombreElemento,
            XmlNamespaceManager namespaces)
        {
            XmlNodeList contenedores = resultado.SelectNodes(
                "wsfe:" + nombreContenedor,
                namespaces);

            if (contenedores == null || contenedores.Count == 0)
            {
                return new WsfeMensaje[0];
            }

            if (contenedores.Count != 1)
            {
                throw new Wsfev1InvalidResponseException(
                    string.Format(
                        "La respuesta contiene más de un elemento {0}.",
                        nombreContenedor));
            }

            var mensajes = new List<WsfeMensaje>();
            XmlNodeList nodos = contenedores[0].SelectNodes(
                "wsfe:" + nombreElemento,
                namespaces);

            if (nodos == null)
            {
                return mensajes.ToArray();
            }

            foreach (XmlNode nodo in nodos)
            {
                string codigoTexto = ObtenerTextoObligatorioUnico(nodo, "Code", namespaces);
                int codigo;

                if (!int.TryParse(
                    codigoTexto,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out codigo))
                {
                    throw new Wsfev1InvalidResponseException(
                        string.Format("Un elemento {0} contiene un Code inválido.", nombreElemento));
                }

                string mensaje = ObtenerTextoOpcionalUnico(nodo, "Msg", namespaces);
                mensajes.Add(new WsfeMensaje(codigo, mensaje));
            }

            return mensajes.ToArray();
        }

        private static XmlNode ObtenerNodoUnico(
            XmlNode padre,
            string xpath,
            XmlNamespaceManager namespaces,
            string mensajeError)
        {
            XmlNodeList nodos = padre.SelectNodes(xpath, namespaces);

            if (nodos == null || nodos.Count != 1)
            {
                throw new Wsfev1InvalidResponseException(mensajeError);
            }

            return nodos[0];
        }

        private static string ObtenerTextoObligatorioUnico(
            XmlNode padre,
            string nombre,
            XmlNamespaceManager namespaces)
        {
            string valor = ObtenerTextoOpcionalUnico(padre, nombre, namespaces);

            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new Wsfev1InvalidResponseException(
                    string.Format("El elemento {0} es obligatorio y está vacío.", nombre));
            }

            return valor;
        }

        private static string ObtenerTextoOpcionalUnico(
            XmlNode padre,
            string nombre,
            XmlNamespaceManager namespaces)
        {
            XmlNodeList nodos = padre.SelectNodes("wsfe:" + nombre, namespaces);

            if (nodos == null || nodos.Count == 0)
            {
                return null;
            }

            if (nodos.Count != 1)
            {
                throw new Wsfev1InvalidResponseException(
                    string.Format("La respuesta contiene más de un elemento {0}.", nombre));
            }

            string valor = nodos[0].InnerText;
            return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
        }

        private static long? ObtenerNumeroOpcionalUnico(
            XmlNode padre,
            string nombre,
            XmlNamespaceManager namespaces)
        {
            string valor = ObtenerTextoOpcionalUnico(padre, nombre, namespaces);

            if (valor == null)
            {
                return null;
            }

            long numero;

            if (!long.TryParse(
                valor,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out numero))
            {
                throw new Wsfev1InvalidResponseException(
                    string.Format("El elemento {0} no contiene un entero válido.", nombre));
            }

            return numero;
        }

        private static Uri ObtenerEndpointHomologacion()
        {
            var endpoint = new Uri(Endpoint, UriKind.Absolute);

            bool esSeguro = string.Equals(endpoint.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
                && string.Equals(endpoint.Host, HostHomologacion, StringComparison.OrdinalIgnoreCase)
                && endpoint.IsDefaultPort
                && string.Equals(endpoint.AbsolutePath, RutaServicio, StringComparison.Ordinal)
                && string.IsNullOrEmpty(endpoint.Query)
                && string.IsNullOrEmpty(endpoint.UserInfo);

            if (!esSeguro)
            {
                throw new InvalidOperationException(
                    "El endpoint configurado no corresponde exclusivamente a WSFEv1 homologación.");
            }

            return endpoint;
        }

        private static byte[] CrearSolicitudSoap()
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
                    xml.WriteStartElement("soap", "Header", SoapEnvelopeNamespace);
                    xml.WriteEndElement();
                    xml.WriteStartElement("soap", "Body", SoapEnvelopeNamespace);
                    xml.WriteStartElement("wsfe", "FEDummy", Wsfev1Namespace);
                    xml.WriteEndElement();
                    xml.WriteEndElement();
                    xml.WriteEndElement();
                    xml.WriteEndDocument();
                }

                return memoria.ToArray();
            }
        }

        private static FedummyResult ExtraerResultado(HttpWebResponse respuesta)
        {
            XmlDocument documento;

            try
            {
                documento = CargarXml(respuesta.GetResponseStream());
            }
            catch (XmlException)
            {
                throw new Wsfev1InvalidResponseException(
                    "La respuesta SOAP de WSFEv1 no contiene XML válido.");
            }

            Wsfev1SoapFaultException soapFault = CrearSoapFault(documento);

            if (soapFault != null)
            {
                throw soapFault;
            }

            var namespaces = new XmlNamespaceManager(documento.NameTable);
            namespaces.AddNamespace("soap", SoapEnvelopeNamespace);
            namespaces.AddNamespace("wsfe", Wsfev1Namespace);

            XmlNode respuestaFedummy = documento.SelectSingleNode(
                "/soap:Envelope/soap:Body/wsfe:FEDummyResponse",
                namespaces);

            if (respuestaFedummy == null)
            {
                throw new Wsfev1InvalidResponseException(
                    "La respuesta SOAP no contiene FEDummyResponse.");
            }

            XmlNode resultado = respuestaFedummy.SelectSingleNode("wsfe:FEDummyResult", namespaces);

            if (resultado == null)
            {
                throw new Wsfev1InvalidResponseException(
                    "FEDummyResponse no contiene FEDummyResult.");
            }

            string appServer = ObtenerTextoObligatorio(resultado, "AppServer", namespaces);
            string dbServer = ObtenerTextoObligatorio(resultado, "DbServer", namespaces);
            string authServer = ObtenerTextoObligatorio(resultado, "AuthServer", namespaces);

            return new FedummyResult(appServer, dbServer, authServer);
        }

        private static string ObtenerTextoObligatorio(
            XmlNode padre,
            string nombre,
            XmlNamespaceManager namespaces)
        {
            XmlNodeList elementos = padre.SelectNodes("wsfe:" + nombre, namespaces);

            if (elementos == null || elementos.Count != 1)
            {
                throw new Wsfev1InvalidResponseException(
                    string.Format("FEDummyResult no contiene exactamente un elemento {0}.", nombre));
            }

            string valor = elementos[0].InnerText;

            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new Wsfev1InvalidResponseException(
                    string.Format("El elemento {0} está vacío.", nombre));
            }

            return valor.Trim();
        }

        private static Wsfev1SoapFaultException IntentarLeerSoapFault(HttpWebResponse respuesta)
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

        private static Wsfev1SoapFaultException CrearSoapFault(XmlDocument documento)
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

            return new Wsfev1SoapFaultException(
                codigo == null ? "SOAP Fault" : codigo.InnerText,
                mensaje == null ? "WSFEv1 devolvió un SOAP Fault sin descripción." : mensaje.InnerText);
        }

        private static XmlDocument CargarXml(Stream contenido)
        {
            if (contenido == null)
            {
                throw new Wsfev1InvalidResponseException(
                    "WSFEv1 devolvió una respuesta sin contenido.");
            }

            var configuracion = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersInDocument = 1024 * 1024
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

    internal sealed class FedummyResult
    {
        public FedummyResult(string appServer, string dbServer, string authServer)
        {
            AppServer = appServer;
            DbServer = dbServer;
            AuthServer = authServer;
        }

        public string AppServer { get; private set; }

        public string DbServer { get; private set; }

        public string AuthServer { get; private set; }
    }

    internal sealed class PuntosVentaConsultaResult
    {
        public PuntosVentaConsultaResult(
            PuntoVenta[] puntosVenta,
            WsfeMensaje[] errores,
            WsfeMensaje[] eventos)
        {
            PuntosVenta = puntosVenta;
            Errores = errores;
            Eventos = eventos;
        }

        public PuntoVenta[] PuntosVenta { get; private set; }

        public WsfeMensaje[] Errores { get; private set; }

        public WsfeMensaje[] Eventos { get; private set; }
    }

    internal sealed class TiposComprobanteConsultaResult
    {
        public TiposComprobanteConsultaResult(
            TipoComprobante[] tiposComprobante,
            WsfeMensaje[] errores,
            WsfeMensaje[] eventos)
        {
            TiposComprobante = tiposComprobante;
            Errores = errores;
            Eventos = eventos;
        }

        public TipoComprobante[] TiposComprobante { get; private set; }

        public WsfeMensaje[] Errores { get; private set; }

        public WsfeMensaje[] Eventos { get; private set; }
    }

    internal sealed class UltimoAutorizadoConsultaResult
    {
        public UltimoAutorizadoConsultaResult(
            int? puntoVenta,
            int? tipoComprobante,
            long? numeroComprobante,
            WsfeMensaje[] errores,
            WsfeMensaje[] eventos)
        {
            PuntoVenta = puntoVenta;
            TipoComprobante = tipoComprobante;
            NumeroComprobante = numeroComprobante;
            Errores = errores;
            Eventos = eventos;
        }

        public int? PuntoVenta { get; private set; }

        public int? TipoComprobante { get; private set; }

        public long? NumeroComprobante { get; private set; }

        public WsfeMensaje[] Errores { get; private set; }

        public WsfeMensaje[] Eventos { get; private set; }
    }

    internal sealed class TipoComprobante
    {
        public TipoComprobante(
            int id,
            string descripcion,
            string fchDesde,
            string fchHasta)
        {
            Id = id;
            Descripcion = descripcion;
            FchDesde = fchDesde;
            FchHasta = fchHasta;
        }

        public int Id { get; private set; }

        public string Descripcion { get; private set; }

        public string FchDesde { get; private set; }

        public string FchHasta { get; private set; }
    }

    internal sealed class PuntoVenta
    {
        public PuntoVenta(int nro, string emisionTipo, string bloqueado, string fchBaja)
        {
            Nro = nro;
            EmisionTipo = emisionTipo;
            Bloqueado = bloqueado;
            FchBaja = fchBaja;
        }

        public int Nro { get; private set; }

        public string EmisionTipo { get; private set; }

        public string Bloqueado { get; private set; }

        public string FchBaja { get; private set; }
    }

    internal sealed class WsfeMensaje
    {
        public WsfeMensaje(int codigo, string mensaje)
        {
            Codigo = codigo;
            Mensaje = mensaje;
        }

        public int Codigo { get; private set; }

        public string Mensaje { get; private set; }
    }

    internal sealed class CondicionesIvaReceptorConsultaResult
    {
        public CondicionesIvaReceptorConsultaResult(CondicionIvaReceptor[] condiciones,
            WsfeMensaje[] errores, WsfeMensaje[] eventos)
        { Condiciones = condiciones; Errores = errores; Eventos = eventos; }
        public CondicionIvaReceptor[] Condiciones { get; private set; }
        public WsfeMensaje[] Errores { get; private set; }
        public WsfeMensaje[] Eventos { get; private set; }
    }

    internal sealed class CondicionIvaReceptor
    {
        public CondicionIvaReceptor(int id, string descripcion, string claseComprobante)
        { Id = id; Descripcion = descripcion; ClaseComprobante = claseComprobante; }
        public int Id { get; private set; }
        public string Descripcion { get; private set; }
        public string ClaseComprobante { get; private set; }
    }

    internal sealed class FeCaeSolicitud
    {
        public int PuntoVenta { get; set; }
        public int TipoComprobante { get; set; }
        public int Concepto { get; set; }
        public int DocTipo { get; set; }
        public long DocNro { get; set; }
        public int CondicionIvaReceptorId { get; set; }
        public long NumeroComprobante { get; set; }
        public string Fecha { get; set; }
        public decimal ImporteTotal { get; set; }
        public decimal ImporteNoGravado { get; set; }
        public decimal ImporteNeto { get; set; }
        public decimal ImporteExento { get; set; }
        public decimal ImporteTributos { get; set; }
        public decimal ImporteIva { get; set; }
        public string FechaServicioDesde { get; set; }
        public string FechaServicioHasta { get; set; }
        public string FechaVencimientoPago { get; set; }
        public string Moneda { get; set; }
        public decimal CotizacionMoneda { get; set; }

        public void Validar()
        {
            if (PuntoVenta <= 0 || TipoComprobante <= 0 || Concepto <= 0 ||
                DocTipo < 0 || DocNro < 0 || CondicionIvaReceptorId <= 0 || NumeroComprobante <= 0)
                throw new InvalidOperationException("La solicitud de CAE contiene identificadores inválidos.");
            if (string.IsNullOrWhiteSpace(Fecha) || string.IsNullOrWhiteSpace(FechaServicioDesde) ||
                string.IsNullOrWhiteSpace(FechaServicioHasta) || string.IsNullOrWhiteSpace(FechaVencimientoPago) ||
                string.IsNullOrWhiteSpace(Moneda))
                throw new InvalidOperationException("La solicitud de CAE contiene fechas o moneda vacías.");
            if (ImporteTotal < 0 || ImporteNoGravado < 0 || ImporteNeto < 0 || ImporteExento < 0 ||
                ImporteTributos < 0 || ImporteIva < 0 || CotizacionMoneda <= 0)
                throw new InvalidOperationException("La solicitud de CAE contiene importes inválidos.");
        }
    }

    internal sealed class FeCaeResultado
    {
        public FeCaeResultado(int pv, int tipo, int cant, string fecha, string resultado,
            FeCaeDetalleResultado[] detalles, WsfeMensaje[] errores, WsfeMensaje[] eventos)
        { PuntoVenta = pv; TipoComprobante = tipo; CantidadRegistros = cant; FechaProceso = fecha;
          Resultado = resultado; Detalles = detalles; Errores = errores; Eventos = eventos; }
        public int PuntoVenta { get; private set; }
        public int TipoComprobante { get; private set; }
        public int CantidadRegistros { get; private set; }
        public string FechaProceso { get; private set; }
        public string Resultado { get; private set; }
        public FeCaeDetalleResultado[] Detalles { get; private set; }
        public WsfeMensaje[] Errores { get; private set; }
        public WsfeMensaje[] Eventos { get; private set; }
    }

    internal sealed class FeCaeDetalleResultado
    {
        public FeCaeDetalleResultado(int concepto, int docTipo, long docNro, long desde, long hasta,
            string fecha, string resultado, string cae, string vencimiento, WsfeMensaje[] observaciones)
        { Concepto = concepto; DocTipo = docTipo; DocNro = docNro; CbteDesde = desde; CbteHasta = hasta;
          Fecha = fecha; Resultado = resultado; Cae = cae; VencimientoCae = vencimiento; Observaciones = observaciones; }
        public int Concepto { get; private set; }
        public int DocTipo { get; private set; }
        public long DocNro { get; private set; }
        public long CbteDesde { get; private set; }
        public long CbteHasta { get; private set; }
        public string Fecha { get; private set; }
        public string Resultado { get; private set; }
        public string Cae { get; private set; }
        public string VencimientoCae { get; private set; }
        public WsfeMensaje[] Observaciones { get; private set; }
    }

    internal sealed class ComprobanteConsultaResult
    {
        public ComprobanteConsultaResult(ComprobanteConsultado comprobante, WsfeMensaje[] errores, WsfeMensaje[] eventos)
        { Comprobante = comprobante; Errores = errores; Eventos = eventos; }
        public ComprobanteConsultado Comprobante { get; private set; }
        public WsfeMensaje[] Errores { get; private set; }
        public WsfeMensaje[] Eventos { get; private set; }
    }

    internal sealed class ComprobanteConsultado
    {
        public ComprobanteConsultado(int concepto, int docTipo, long docNro, long desde, long hasta,
            string fecha, decimal total, decimal noGravado, decimal neto, decimal exento,
            decimal tributos, decimal iva, string servicioDesde, string servicioHasta,
            string vencimientoPago, string moneda, decimal cotizacion,
            string resultado, string autorizacion, string emision,
            string vencimiento, string proceso, int pv, int tipo, WsfeMensaje[] observaciones)
        { Concepto=concepto; DocTipo=docTipo; DocNro=docNro; CbteDesde=desde; CbteHasta=hasta;
          Fecha=fecha; ImporteTotal=total; ImporteNoGravado=noGravado; ImporteNeto=neto;
          ImporteExento=exento; ImporteTributos=tributos; ImporteIva=iva;
          FechaServicioDesde=servicioDesde; FechaServicioHasta=servicioHasta;
          FechaVencimientoPago=vencimientoPago; Moneda=moneda; Cotizacion=cotizacion;
          Resultado=resultado; CodigoAutorizacion=autorizacion;
          EmisionTipo=emision; FechaVencimiento=vencimiento; FechaProceso=proceso; PuntoVenta=pv;
          TipoComprobante=tipo; Observaciones=observaciones; }
        public int Concepto { get; private set; }
        public int DocTipo { get; private set; }
        public long DocNro { get; private set; }
        public long CbteDesde { get; private set; }
        public long CbteHasta { get; private set; }
        public string Fecha { get; private set; }
        public decimal ImporteTotal { get; private set; }
        public decimal ImporteNoGravado { get; private set; }
        public decimal ImporteNeto { get; private set; }
        public decimal ImporteExento { get; private set; }
        public decimal ImporteTributos { get; private set; }
        public decimal ImporteIva { get; private set; }
        public string FechaServicioDesde { get; private set; }
        public string FechaServicioHasta { get; private set; }
        public string FechaVencimientoPago { get; private set; }
        public string Moneda { get; private set; }
        public decimal Cotizacion { get; private set; }
        public string Resultado { get; private set; }
        public string CodigoAutorizacion { get; private set; }
        public string EmisionTipo { get; private set; }
        public string FechaVencimiento { get; private set; }
        public string FechaProceso { get; private set; }
        public int PuntoVenta { get; private set; }
        public int TipoComprobante { get; private set; }
        public WsfeMensaje[] Observaciones { get; private set; }
    }

    internal sealed class Wsfev1TransportException : Exception
    {
        public Wsfev1TransportException(string message, bool esTls, Exception innerException)
            : base(message, innerException)
        {
            EsTls = esTls;
        }

        public bool EsTls { get; private set; }
    }

    internal sealed class Wsfev1SoapFaultException : Exception
    {
        public Wsfev1SoapFaultException(string codigo, string message)
            : base(message)
        {
            Codigo = codigo;
        }

        public string Codigo { get; private set; }
    }

    internal sealed class Wsfev1InvalidResponseException : Exception
    {
        public Wsfev1InvalidResponseException(string message)
            : base(message)
        {
        }
    }
}
