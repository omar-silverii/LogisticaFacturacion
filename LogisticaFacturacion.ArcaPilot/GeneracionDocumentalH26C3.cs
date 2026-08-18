using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class GeneracionDocumentalH26C3Result
    {
        public string RutaQr { get; internal set; }
        public string RutaPdf { get; internal set; }
        public string HashQr { get; internal set; }
        public string HashPdf { get; internal set; }
        public bool QrReutilizado { get; internal set; }
        public bool PdfReutilizado { get; internal set; }
    }

    internal sealed class RutasDocumentalesH26C3
    {
        public string RutaQr { get; internal set; }
        public string RutaPdf { get; internal set; }
        public string RutaQrRelativa { get; internal set; }
        public string RutaPdfRelativa { get; internal set; }
    }

    internal static class GeneracionDocumentalH26C3
    {
        public static GeneracionDocumentalH26C3Result Generar(ComprobanteConsultado fiscal,
            OperacionEmisionPiloto operacion, long cuitEmisor, FacturaPdfData datosEmisorPdf,
            Action<string> informar)
        {
            if (fiscal == null || operacion == null || datosEmisorPdf == null)
                throw new ArgumentNullException("Los datos documentales son obligatorios.");
            if (informar == null) throw new ArgumentNullException("informar");
            if (operacion.Cantidad != 1m || operacion.Unidad != "Servicio")
                throw new InvalidOperationException("La plantilla aprobada sólo representa cantidad 1 y unidad Servicio.");

            RutasDocumentalesH26C3 rutas = ResolverRutas(fiscal.Fecha, fiscal.PuntoVenta,
                fiscal.TipoComprobante, fiscal.CbteDesde);
            string carpetaFinal = Path.GetDirectoryName(rutas.RutaQr);
            Directory.CreateDirectory(carpetaFinal);
            string rutaQr = rutas.RutaQr;
            string rutaPdf = rutas.RutaPdf;
            string temporal = Path.Combine(carpetaFinal, ".h26c3-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(temporal);
            try
            {
                var qrData = new ArcaQrData
                {
                    FechaComprobante=fiscal.Fecha, CuitEmisor=cuitEmisor,
                    PuntoVenta=fiscal.PuntoVenta, TipoComprobante=fiscal.TipoComprobante,
                    NumeroComprobante=fiscal.CbteDesde, Importe=fiscal.ImporteTotal,
                    Moneda=fiscal.Moneda, Cotizacion=fiscal.Cotizacion,
                    TipoDocumentoReceptor=fiscal.DocTipo, NumeroDocumentoReceptor=fiscal.DocNro,
                    EmisionTipo=fiscal.EmisionTipo, CodigoAutorizacion=fiscal.CodigoAutorizacion
                };
                string qrCandidato = Path.Combine(temporal, "qr.png");
                informar("QR: INICIO GENERACIÓN TEMPORAL");
                ArcaQrGenerator.Generar(qrData, qrCandidato);
                bool qrReutilizado = PublicarBinarioSinReemplazar(qrCandidato, rutaQr, "QR");
                string hashQr = CalcularHash(rutaQr);
                informar(qrReutilizado ? "QR: REUTILIZADO Y VALIDADO" : "QR: GENERADO");

                CompletarPdf(datosEmisorPdf, fiscal, operacion, cuitEmisor, rutaQr);
                string pdfCandidato = Path.Combine(temporal, "factura.pdf");
                informar("PDF: INICIO GENERACIÓN TEMPORAL");
                FacturaPdfGenerator.Generar(datosEmisorPdf, pdfCandidato);
                bool pdfReutilizado;
                if (File.Exists(rutaPdf))
                {
                    FacturaPdfGenerator.ValidarDocumentoEquivalente(datosEmisorPdf, pdfCandidato, rutaPdf);
                    pdfReutilizado = true;
                }
                else
                {
                    pdfReutilizado = !MoverExclusivo(pdfCandidato, rutaPdf);
                    if (pdfReutilizado)
                        FacturaPdfGenerator.ValidarDocumentoEquivalente(datosEmisorPdf, pdfCandidato, rutaPdf);
                }
                FacturaPdfGenerator.ValidarDocumentoExistente(datosEmisorPdf, rutaPdf);
                string hashPdf = CalcularHash(rutaPdf);
                informar(pdfReutilizado ? "PDF: REUTILIZADO Y VALIDADO" : "PDF: GENERADO");
                return new GeneracionDocumentalH26C3Result { RutaQr=rutaQr, RutaPdf=rutaPdf,
                    HashQr=hashQr, HashPdf=hashPdf, QrReutilizado=qrReutilizado,
                    PdfReutilizado=pdfReutilizado };
            }
            finally
            {
                try { if (Directory.Exists(temporal)) Directory.Delete(temporal, true); }
                catch (Exception) { }
            }
        }

        internal static void CompletarPdf(FacturaPdfData d, ComprobanteConsultado f,
            OperacionEmisionPiloto o, long cuit, string qr)
        {
            d.CuitEmisor=cuit; d.PuntoVenta=f.PuntoVenta; d.TipoComprobante=f.TipoComprobante;
            d.NumeroComprobante=f.CbteDesde; d.FechaEmision=ParsearFecha(f.Fecha,"fecha de emisión");
            d.FechaServicioDesde=ParsearFecha(f.FechaServicioDesde,"inicio del servicio");
            d.FechaServicioHasta=ParsearFecha(f.FechaServicioHasta,"fin del servicio");
            d.FechaVencimientoPago=ParsearFecha(f.FechaVencimientoPago,"vencimiento de pago");
            d.CondicionVenta=o.CondicionVenta; d.DescripcionServicio=o.Descripcion;
            d.ImporteNeto=f.ImporteNeto; d.ImporteTributos=f.ImporteTributos;
            d.ImporteTotal=f.ImporteTotal; d.IvaContenidoTransparencia=0m;
            d.OtrosImpuestosNacionalesIndirectos=0m; d.Cae=f.CodigoAutorizacion;
            d.VencimientoCae=ParsearFecha(f.FechaVencimiento,"vencimiento del CAE"); d.RutaQrPng=qr;
        }

        private static bool PublicarBinarioSinReemplazar(string candidato, string final, string nombre)
        {
            if (File.Exists(final))
            {
                if (!ArchivosIguales(candidato, final))
                    throw new InvalidOperationException("Ya existe un " + nombre + " diferente; no se sobrescribió.");
                return true;
            }
            if (MoverExclusivo(candidato, final)) return false;
            if (!ArchivosIguales(candidato, final))
                throw new InvalidOperationException("Apareció un " + nombre + " diferente durante la publicación.");
            return true;
        }

        private static bool MoverExclusivo(string origen, string destino)
        {
            try { File.Move(origen, destino); return true; }
            catch (IOException) { if (File.Exists(destino)) return false; throw; }
        }

        private static bool ArchivosIguales(string a, string b)
        {
            var ia=new FileInfo(a); var ib=new FileInfo(b); if(ia.Length!=ib.Length)return false;
            const int tam=81920; byte[] ba=new byte[tam],bb=new byte[tam];
            using(var fa=File.OpenRead(a))using(var fb=File.OpenRead(b))
            {int la,lb;do{la=fa.Read(ba,0,tam);lb=fb.Read(bb,0,tam);if(la!=lb)return false;
                for(int i=0;i<la;i++)if(ba[i]!=bb[i])return false;}while(la>0);}return true;
        }

        internal static string CalcularHash(string ruta)
        {
            byte[] hash; using(var sha=SHA256.Create())using(var f=File.OpenRead(ruta))hash=sha.ComputeHash(f);
            string valor=BitConverter.ToString(hash).Replace("-",string.Empty);
            if(valor.Length!=64)throw new InvalidOperationException("El hash SHA-256 no posee longitud canónica.");
            foreach(char c in valor)if(!((c>='0'&&c<='9')||(c>='A'&&c<='F')))
                throw new InvalidOperationException("El hash SHA-256 no posee formato canónico.");
            return valor;
        }

        internal static RutasDocumentalesH26C3 ResolverRutas(string fechaComprobante, int puntoVenta,
            int tipoComprobante, long numeroComprobante)
        {
            DateTime fecha=ParsearFecha(fechaComprobante,"fecha del comprobante");
            string raiz=Path.GetFullPath(ConfiguracionSistema.Actual.RutaDocumentosFacturas);
            string carpeta=Path.Combine(fecha.Year.ToString("0000",CultureInfo.InvariantCulture),
                "PV"+puntoVenta.ToString("00000",CultureInfo.InvariantCulture),
                "T"+tipoComprobante.ToString("000",CultureInfo.InvariantCulture));
            string identidad="FacturaC_PV"+puntoVenta.ToString("00000",CultureInfo.InvariantCulture)+
                "_"+numeroComprobante.ToString("00000000",CultureInfo.InvariantCulture);
            string qrRelativa=Path.Combine(carpeta,identidad+"_QR.png");
            string pdfRelativa=Path.Combine(carpeta,identidad+".pdf");
            return new RutasDocumentalesH26C3{RutaQr=ResolverDentroDeRaiz(raiz,qrRelativa),
                RutaPdf=ResolverDentroDeRaiz(raiz,pdfRelativa),RutaQrRelativa=qrRelativa,
                RutaPdfRelativa=pdfRelativa};
        }

        internal static string ResolverDentroDeRaiz(string raiz, string relativa)
        {
            string baseRaiz=raiz.TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar)+Path.DirectorySeparatorChar;
            string completa=Path.GetFullPath(Path.Combine(raiz,relativa));
            if(!completa.StartsWith(baseRaiz,StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("La ruta documental escapa de RutaDocumentosFacturas.");
            return completa;
        }

        private static DateTime ParsearFecha(string valor,string campo)
        {DateTime f;if(!DateTime.TryParseExact(valor,"yyyyMMdd",CultureInfo.InvariantCulture,DateTimeStyles.None,out f))
            throw new InvalidOperationException("No se pudo validar " + campo + ".");return f;}
    }
}
