using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class OperacionEmisionStore
    {
        private static readonly byte[] Entropia = Encoding.UTF8.GetBytes("LogisticaFacturacion|EMISION|PILOTO|v1");
        private readonly string carpeta;

        public OperacionEmisionStore(string carpetaStore)
        { carpeta = Path.GetFullPath(carpetaStore ?? throw new ArgumentNullException("carpetaStore")); }

        public void Guardar(OperacionEmisionPiloto operacion)
        {
            Validar(operacion);
            Directory.CreateDirectory(carpeta);
            string destino = Ruta(operacion.IdOperacion);
            string temporal = destino + ".tmp-" + Guid.NewGuid().ToString("N");
            byte[] plano = Serializar(operacion); byte[] protegido = null;
            try
            {
                protegido = ProtectedData.Protect(plano, Entropia, DataProtectionScope.CurrentUser);
                using (var flujo = new FileStream(temporal, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                { flujo.Write(protegido, 0, protegido.Length); flujo.Flush(true); }
                if (File.Exists(destino)) File.Replace(temporal, destino, null); else File.Move(temporal, destino);
                temporal = null;
            }
            finally
            {
                Array.Clear(plano, 0, plano.Length); if (protegido != null) Array.Clear(protegido, 0, protegido.Length);
                if (temporal != null && File.Exists(temporal)) File.Delete(temporal);
            }
        }

        public bool IntentarLeer(Guid id, out OperacionEmisionPiloto operacion)
        { return IntentarLeerRuta(Ruta(id), out operacion); }

        public void ValidarParaPersistencia(OperacionEmisionPiloto operacion)
        { Validar(operacion); }

        public OperacionEmisionStoreInspection Inspeccionar()
        {
            if (!Directory.Exists(carpeta)) return new OperacionEmisionStoreInspection(new OperacionEmisionPiloto[0], false);
            var lista = new List<OperacionEmisionPiloto>(); bool corrupto = false;
            foreach (string archivo in Directory.GetFiles(carpeta, "op-*.dat", SearchOption.TopDirectoryOnly))
            {
                OperacionEmisionPiloto op;
                if (IntentarLeerRuta(archivo, out op)) lista.Add(op); else corrupto = true;
            }
            return new OperacionEmisionStoreInspection(lista.ToArray(), corrupto);
        }

        private bool IntentarLeerRuta(string ruta, out OperacionEmisionPiloto operacion)
        {
            operacion = null;
            try
            {
                byte[] cifrado = File.ReadAllBytes(ruta); byte[] plano = null;
                try { plano = ProtectedData.Unprotect(cifrado, Entropia, DataProtectionScope.CurrentUser);
                    operacion = Deserializar(plano); Validar(operacion); return true; }
                finally { Array.Clear(cifrado, 0, cifrado.Length); if (plano != null) Array.Clear(plano, 0, plano.Length); }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                ex is CryptographicException || ex is XmlException || ex is FormatException || ex is InvalidOperationException)
            { return false; }
        }

        private string Ruta(Guid id) { return Path.Combine(carpeta, "op-" + id.ToString("N") + ".dat"); }

        private static void Validar(OperacionEmisionPiloto o)
        {
            bool versionValida = o != null && (o.Version == 1 || o.Version == 2);
            bool estadoExistente = o != null && (o.Estado == "ENVIANDO" || o.Estado == "INDETERMINADA" ||
                o.Estado == "AUTORIZADA_PENDIENTE_DOCUMENTO" || o.Estado == "RECHAZADA");
            bool estadoValido = estadoExistente || (o != null && o.Version == 2 && o.Estado == "COMPLETADA");
            if (!versionValida || !estadoValido || o.IdOperacion == Guid.Empty || o.IdSolicitud == Guid.Empty ||
                string.IsNullOrWhiteSpace(o.Origen) || string.IsNullOrWhiteSpace(o.ReferenciaOrigen) ||
                string.IsNullOrWhiteSpace(o.Ambiente) || o.PuntoVenta <= 0 || o.TipoComprobante <= 0 ||
                o.NumeroComprobante <= 0 || o.FechaCreacion == default(DateTimeOffset) ||
                o.FechaActualizacion == default(DateTimeOffset))
                throw new InvalidOperationException("El registro durable de emisión es inválido.");

            ValidarTextoXml("Origen", o.Origen, false);
            ValidarTextoXml("ReferenciaOrigen", o.ReferenciaOrigen, false);
            ValidarTextoXml("Ambiente", o.Ambiente, false);
            ValidarTextoXml("Estado", o.Estado, false);
            ValidarTextoXml("DecididoPor", o.DecididoPor, false);
            ValidarTextoXml("Fecha", o.Fecha, false);
            ValidarTextoXml("FechaServicioDesde", o.FechaServicioDesde, false);
            ValidarTextoXml("FechaServicioHasta", o.FechaServicioHasta, false);
            ValidarTextoXml("FechaVencimientoPago", o.FechaVencimientoPago, false);
            ValidarTextoXml("Moneda", o.Moneda, false);
            ValidarTextoXml("Unidad", o.Unidad, false);
            ValidarTextoXml("Descripcion", o.Descripcion, false);
            ValidarTextoXml("CondicionVenta", o.CondicionVenta, false);
            ValidarTextoXml("ResultadoArca", o.ResultadoArca, true);
            ValidarTextoXml("CodigoAutorizacion", o.CodigoAutorizacion, true);
            ValidarTextoXml("VencimientoAutorizacion", o.VencimientoAutorizacion, true);
            ValidarTextoXml("FechaProceso", o.FechaProceso, true);
            ValidarTextoXml("Diagnostico", o.Diagnostico, true);
            ValidarTextoXml("RutaQrRelativa", o.RutaQrRelativa, true);
            ValidarTextoXml("HashQrSha256", o.HashQrSha256, true);
            ValidarTextoXml("RutaPdfRelativa", o.RutaPdfRelativa, true);
            ValidarTextoXml("HashPdfSha256", o.HashPdfSha256, true);

            bool tieneEvidencia = o.FechaDocumentacion != default(DateTimeOffset) ||
                !string.IsNullOrEmpty(o.RutaQrRelativa) || !string.IsNullOrEmpty(o.HashQrSha256) ||
                !string.IsNullOrEmpty(o.RutaPdfRelativa) || !string.IsNullOrEmpty(o.HashPdfSha256);
            if (o.Version == 1 && tieneEvidencia)
                throw new InvalidOperationException("Un registro V1 no puede contener evidencia documental.");
            if (o.Version == 2 && o.Estado != "COMPLETADA" && tieneEvidencia)
                throw new InvalidOperationException("La evidencia documental sólo corresponde al estado COMPLETADA.");
            if (o.Estado == "COMPLETADA")
            {
                if (o.FechaDocumentacion == default(DateTimeOffset) ||
                    string.IsNullOrEmpty(o.RutaQrRelativa) || string.IsNullOrEmpty(o.HashQrSha256) ||
                    string.IsNullOrEmpty(o.RutaPdfRelativa) || string.IsNullOrEmpty(o.HashPdfSha256))
                    throw new InvalidOperationException("Una operación COMPLETADA requiere evidencia documental íntegra.");
                ValidarRutaDocumentalRelativa("RutaQrRelativa", o.RutaQrRelativa);
                ValidarRutaDocumentalRelativa("RutaPdfRelativa", o.RutaPdfRelativa);
                ValidarHashSha256("HashQrSha256", o.HashQrSha256);
                ValidarHashSha256("HashPdfSha256", o.HashPdfSha256);
                if (o.ResultadoArca != "A" || string.IsNullOrWhiteSpace(o.CodigoAutorizacion) ||
                    string.IsNullOrWhiteSpace(o.VencimientoAutorizacion) || string.IsNullOrWhiteSpace(o.FechaProceso))
                    throw new InvalidOperationException("Una operación COMPLETADA debe conservar su autorización fiscal.");
            }
        }

        private static void ValidarRutaDocumentalRelativa(string campo, string ruta)
        {
            if (Path.IsPathRooted(ruta) || ruta.StartsWith("\\", StringComparison.Ordinal) ||
                ruta.StartsWith("/", StringComparison.Ordinal) || ruta.IndexOf(':') >= 0)
                throw new InvalidOperationException("El campo '" + campo + "' debe contener una ruta relativa segura.");
            string[] segmentos = ruta.Split(new[] { '\\', '/' }, StringSplitOptions.None);
            if (segmentos.Length == 0)
                throw new InvalidOperationException("El campo '" + campo + "' debe contener una ruta relativa segura.");
            foreach (string segmento in segmentos)
                if (string.IsNullOrWhiteSpace(segmento) || segmento == "." || segmento == ".." ||
                    segmento.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                    throw new InvalidOperationException("El campo '" + campo + "' debe contener una ruta relativa segura.");
        }

        private static void ValidarHashSha256(string campo, string hash)
        {
            if (hash.Length != 64)
                throw new InvalidOperationException("El campo '" + campo + "' debe ser SHA-256 hexadecimal canónico.");
            foreach (char caracter in hash)
                if (!((caracter >= '0' && caracter <= '9') || (caracter >= 'A' && caracter <= 'F')))
                    throw new InvalidOperationException("El campo '" + campo + "' debe ser SHA-256 hexadecimal canónico.");
        }

        private static void ValidarTextoXml(string nombreCampo, string valor, bool permitirVacio)
        {
            if (string.IsNullOrEmpty(valor))
            {
                if (permitirVacio) return;
                throw new InvalidOperationException("El campo '" + nombreCampo + "' es obligatorio para la persistencia.");
            }

            TextoFacturacionValidator.Validar(nombreCampo, valor);
        }

        private static byte[] Serializar(OperacionEmisionPiloto o)
        {
            using (var ms = new MemoryStream()) using (XmlWriter w = XmlWriter.Create(ms,
                new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = false }))
            {
                w.WriteStartElement("operacionEmision"); w.WriteAttributeString("version",o.Version.ToString(CultureInfo.InvariantCulture));
                Es(w,"idOperacion",o.IdOperacion.ToString("D")); Es(w,"idSolicitud",o.IdSolicitud.ToString("D"));
                Es(w,"origen",o.Origen); Es(w,"referenciaOrigen",o.ReferenciaOrigen); Es(w,"ambiente",o.Ambiente);
                Es(w,"estado",o.Estado); Es(w,"fechaCreacion",o.FechaCreacion.ToString("O",CultureInfo.InvariantCulture));
                Es(w,"fechaActualizacion",o.FechaActualizacion.ToString("O",CultureInfo.InvariantCulture));
                Es(w,"fechaDecision",o.FechaDecision.ToString("O",CultureInfo.InvariantCulture)); Es(w,"decididoPor",o.DecididoPor);
                Es(w,"puntoVenta",N(o.PuntoVenta)); Es(w,"tipoComprobante",N(o.TipoComprobante)); Es(w,"concepto",N(o.Concepto));
                Es(w,"docTipo",N(o.DocTipo)); Es(w,"docNro",N(o.DocNro)); Es(w,"condicionIvaReceptorId",N(o.CondicionIvaReceptorId));
                Es(w,"numeroComprobante",N(o.NumeroComprobante)); Es(w,"fecha",o.Fecha); Es(w,"fechaServicioDesde",o.FechaServicioDesde);
                Es(w,"fechaServicioHasta",o.FechaServicioHasta); Es(w,"fechaVencimientoPago",o.FechaVencimientoPago);
                Es(w,"importeTotal",D(o.ImporteTotal)); Es(w,"importeNoGravado",D(o.ImporteNoGravado)); Es(w,"importeNeto",D(o.ImporteNeto));
                Es(w,"importeExento",D(o.ImporteExento)); Es(w,"importeTributos",D(o.ImporteTributos)); Es(w,"importeIva",D(o.ImporteIva));
                Es(w,"moneda",o.Moneda); Es(w,"cotizacion",D(o.Cotizacion)); Es(w,"cantidad",D(o.Cantidad)); Es(w,"unidad",o.Unidad);
                Es(w,"descripcion",o.Descripcion); Es(w,"condicionVenta",o.CondicionVenta); Es(w,"resultadoArca",o.ResultadoArca ?? "");
                Es(w,"codigoAutorizacion",o.CodigoAutorizacion ?? ""); Es(w,"vencimientoAutorizacion",o.VencimientoAutorizacion ?? "");
                Es(w,"fechaProceso",o.FechaProceso ?? ""); Es(w,"diagnostico",o.Diagnostico ?? "");
                if(o.Version==2){Es(w,"fechaDocumentacion",o.FechaDocumentacion==default(DateTimeOffset)?"":o.FechaDocumentacion.ToString("O",CultureInfo.InvariantCulture));
                    Es(w,"rutaQrRelativa",o.RutaQrRelativa??"");Es(w,"hashQrSha256",o.HashQrSha256??"");
                    Es(w,"rutaPdfRelativa",o.RutaPdfRelativa??"");Es(w,"hashPdfSha256",o.HashPdfSha256??"");}
                w.WriteEndElement(); w.Flush(); return ms.ToArray();
            }
        }
        private static void Es(XmlWriter w,string n,string v){w.WriteElementString(n,v ?? "");}
        private static string N(long v){return v.ToString(CultureInfo.InvariantCulture);} private static string D(decimal v){return v.ToString(CultureInfo.InvariantCulture);}

        private static OperacionEmisionPiloto Deserializar(byte[] plano)
        {
            var d=new XmlDocument{XmlResolver=null}; var s=new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=1024*1024};
            using(var ms=new MemoryStream(plano,false))using(XmlReader r=XmlReader.Create(ms,s))d.Load(r);
            XmlElement x=d.DocumentElement; if(x==null||x.Name!="operacionEmision"||x.Attributes.Count!=1)throw new InvalidOperationException();
            string atributoVersion=x.GetAttribute("version");int version;
            if(atributoVersion=="1")version=1;else if(atributoVersion=="2")version=2;else throw new InvalidOperationException();
            int elementos=0;foreach(XmlNode nodo in x.ChildNodes){if(nodo.NodeType==XmlNodeType.Element)elementos++;else if(nodo.NodeType!=XmlNodeType.Whitespace&&nodo.NodeType!=XmlNodeType.SignificantWhitespace)throw new InvalidOperationException();}
            if(elementos!=(version==1?38:43))throw new InvalidOperationException();
            var operacion=new OperacionEmisionPiloto{Version=version,IdOperacion=Guid.Parse(V(x,"idOperacion")),IdSolicitud=Guid.Parse(V(x,"idSolicitud")),
                Origen=V(x,"origen"),ReferenciaOrigen=V(x,"referenciaOrigen"),Ambiente=V(x,"ambiente"),Estado=V(x,"estado"),
                FechaCreacion=DTO(V(x,"fechaCreacion")),FechaActualizacion=DTO(V(x,"fechaActualizacion")),FechaDecision=DT(V(x,"fechaDecision")),
                DecididoPor=V(x,"decididoPor"),PuntoVenta=I(V(x,"puntoVenta")),TipoComprobante=I(V(x,"tipoComprobante")),Concepto=I(V(x,"concepto")),
                DocTipo=I(V(x,"docTipo")),DocNro=L(V(x,"docNro")),CondicionIvaReceptorId=I(V(x,"condicionIvaReceptorId")),NumeroComprobante=L(V(x,"numeroComprobante")),
                Fecha=V(x,"fecha"),FechaServicioDesde=V(x,"fechaServicioDesde"),FechaServicioHasta=V(x,"fechaServicioHasta"),FechaVencimientoPago=V(x,"fechaVencimientoPago"),
                ImporteTotal=M(V(x,"importeTotal")),ImporteNoGravado=M(V(x,"importeNoGravado")),ImporteNeto=M(V(x,"importeNeto")),ImporteExento=M(V(x,"importeExento")),
                ImporteTributos=M(V(x,"importeTributos")),ImporteIva=M(V(x,"importeIva")),Moneda=V(x,"moneda"),Cotizacion=M(V(x,"cotizacion")),Cantidad=M(V(x,"cantidad")),
                Unidad=V(x,"unidad"),Descripcion=V(x,"descripcion"),CondicionVenta=V(x,"condicionVenta"),ResultadoArca=V(x,"resultadoArca",true),
                CodigoAutorizacion=V(x,"codigoAutorizacion",true),VencimientoAutorizacion=V(x,"vencimientoAutorizacion",true),FechaProceso=V(x,"fechaProceso",true),Diagnostico=V(x,"diagnostico",true)};
            if(version==2){string fechaDocumentacion=V(x,"fechaDocumentacion",true);operacion.FechaDocumentacion=fechaDocumentacion.Length==0?default(DateTimeOffset):DTO(fechaDocumentacion);
                operacion.RutaQrRelativa=V(x,"rutaQrRelativa",true);operacion.HashQrSha256=V(x,"hashQrSha256",true);
                operacion.RutaPdfRelativa=V(x,"rutaPdfRelativa",true);operacion.HashPdfSha256=V(x,"hashPdfSha256",true);}
            return operacion;
        }
        private static string V(XmlElement x,string n,bool vacio=false){XmlNodeList q=x.GetElementsByTagName(n);if(q.Count!=1||q[0].ParentNode!=x||(!vacio&&string.IsNullOrWhiteSpace(q[0].InnerText)))throw new InvalidOperationException();return q[0].InnerText;}
        private static int I(string v){return int.Parse(v,NumberStyles.Integer,CultureInfo.InvariantCulture);} private static long L(string v){return long.Parse(v,NumberStyles.Integer,CultureInfo.InvariantCulture);}
        private static decimal M(string v){return decimal.Parse(v,NumberStyles.Number,CultureInfo.InvariantCulture);} private static DateTimeOffset DTO(string v){return DateTimeOffset.ParseExact(v,"O",CultureInfo.InvariantCulture,DateTimeStyles.RoundtripKind);}
        private static DateTime DT(string v){return DateTime.ParseExact(v,"O",CultureInfo.InvariantCulture,DateTimeStyles.RoundtripKind);}
    }

}
