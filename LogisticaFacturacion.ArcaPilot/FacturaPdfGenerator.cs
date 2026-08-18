using System;
using System.Globalization;
using System.IO;
using Mdoc.text;
using Mdoc.text.pdf;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class FacturaPdfData
    {
        public string RazonSocial { get; set; }
        public string DomicilioComercial { get; set; }
        public string IngresosBrutos { get; set; }
        public DateTime FechaInicioActividades { get; set; }
        public long CuitEmisor { get; set; }
        public int PuntoVenta { get; set; }
        public int TipoComprobante { get; set; }
        public long NumeroComprobante { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime FechaServicioDesde { get; set; }
        public DateTime FechaServicioHasta { get; set; }
        public DateTime FechaVencimientoPago { get; set; }
        public string CondicionVenta { get; set; }
        public string DescripcionServicio { get; set; }
        public decimal ImporteNeto { get; set; }
        public decimal ImporteTributos { get; set; }
        public decimal ImporteTotal { get; set; }
        public decimal IvaContenidoTransparencia { get; set; }
        public decimal OtrosImpuestosNacionalesIndirectos { get; set; }
        public string Cae { get; set; }
        public DateTime VencimientoCae { get; set; }
        public string RutaQrPng { get; set; }
    }

    internal static class FacturaPdfGenerator
    {
        private static readonly Font FuenteNormal = new Font(Font.HELVETICA, 8f, 0);
        private static readonly Font FuentePequena = new Font(Font.HELVETICA, 7f, 0);
        private static readonly Font FuenteNegrita = new Font(Font.HELVETICA, 8f, Font.BOLD);
        private static readonly Font FuenteTitulo = new Font(Font.HELVETICA, 15f, Font.BOLD);
        private static readonly Font FuenteLetra = new Font(Font.HELVETICA, 26f, Font.BOLD);

        public static void Generar(FacturaPdfData datos, string rutaPdf)
        {
            Validar(datos, rutaPdf);
            byte[] pdf = ConstruirPdf(datos);
            ValidarBytesPdf(pdf);

            string rutaCompleta = Path.GetFullPath(rutaPdf);
            string carpeta = Path.GetDirectoryName(rutaCompleta);
            if (string.IsNullOrWhiteSpace(carpeta))
                throw new InvalidOperationException("No se pudo determinar la carpeta del PDF.");
            Directory.CreateDirectory(carpeta);

            if (File.Exists(rutaCompleta))
            {
                byte[] existente = File.ReadAllBytes(rutaCompleta);
                if (!BytesIguales(existente, pdf))
                {
                    string temporal = rutaCompleta + ".nuevo";
                    File.WriteAllBytes(temporal, pdf);
                    File.Replace(temporal, rutaCompleta, null);
                }
            }
            else
            {
                File.WriteAllBytes(rutaCompleta, pdf);
            }

            var archivo = new FileInfo(rutaCompleta);
            if (!archivo.Exists || archivo.Length <= 1024)
                throw new InvalidOperationException("El PDF generado no supera el tamaño mínimo esperado.");

            var lector = new PdfReader(rutaCompleta);
            try
            {
                if (lector.NumberOfPages != 1)
                    throw new InvalidOperationException("El PDF generado no contiene exactamente una página.");
            }
            finally
            {
                lector.Close();
            }
        }

        public static void ValidarDocumentoExistente(FacturaPdfData datos, string rutaPdf)
        {
            Validar(datos, rutaPdf);
            string rutaCompleta = Path.GetFullPath(rutaPdf);
            var archivo = new FileInfo(rutaCompleta);
            if (!archivo.Exists || archivo.Length <= 1024)
                throw new InvalidOperationException("El PDF existente no supera el tamaño mínimo esperado.");

            var lector = new PdfReader(rutaCompleta);
            try
            {
                if (lector.NumberOfPages != 1)
                    throw new InvalidOperationException("El PDF existente no contiene exactamente una página.");
                string contenido = EncodingLatin1(lector.GetPageContent(1));
                ExigirMarcador(contenido, datos.PuntoVenta.ToString("00000"), "punto de venta");
                ExigirMarcador(contenido, datos.NumeroComprobante.ToString("00000000"), "número de comprobante");
                ExigirMarcador(contenido, datos.FechaEmision.ToString("dd/MM/yyyy"), "fecha de emisión");
                ExigirMarcador(contenido, datos.CuitEmisor.ToString(CultureInfo.InvariantCulture), "CUIT emisora");
                ExigirMarcador(contenido, datos.Cae, "CAE");
                ExigirMarcador(contenido, datos.VencimientoCae.ToString("dd/MM/yyyy"), "vencimiento de CAE");
                ExigirMarcador(contenido, datos.DescripcionServicio, "descripción comercial");
                ExigirMarcador(contenido, datos.CondicionVenta, "condición de venta");
                ExigirMarcador(contenido, datos.RazonSocial, "razón social");
                ExigirMarcador(contenido, datos.DomicilioComercial, "domicilio comercial");
                ExigirMarcador(contenido, datos.IngresosBrutos, "Ingresos Brutos");
                ExigirMarcador(contenido, datos.FechaInicioActividades.ToString("dd/MM/yyyy"),
                    "fecha de inicio de actividades");
                ExigirMarcador(contenido, FormatearDinero(datos.ImporteTotal), "importe total");
                if (LeerImagenes(lector).Length != 1)
                    throw new InvalidOperationException("El PDF existente no contiene exactamente un QR embebido.");
            }
            finally { lector.Close(); }
        }

        public static void ValidarEstructuraDocumento(string rutaPdf)
        {
            string rutaCompleta = Path.GetFullPath(rutaPdf ?? string.Empty);
            var archivo = new FileInfo(rutaCompleta);
            if (!archivo.Exists || archivo.Length <= 1024)
                throw new InvalidOperationException("El PDF no supera el tamaño mínimo esperado.");
            var lector = new PdfReader(rutaCompleta);
            try
            {
                if (lector.NumberOfPages != 1)
                    throw new InvalidOperationException("El PDF no contiene exactamente una página.");
            }
            finally { lector.Close(); }
        }

        public static void ValidarDocumentoEquivalente(FacturaPdfData datos,
            string rutaCandidata, string rutaExistente)
        {
            ValidarDocumentoExistente(datos, rutaCandidata);
            ValidarDocumentoExistente(datos, rutaExistente);
            var candidato = new PdfReader(rutaCandidata);
            var existente = new PdfReader(rutaExistente);
            try
            {
                if (!BytesIguales(candidato.GetPageContent(1), existente.GetPageContent(1)))
                    throw new InvalidOperationException("El contenido de página del PDF existente es diferente.");
                byte[][] imagenesCandidato = LeerImagenes(candidato);
                byte[][] imagenesExistente = LeerImagenes(existente);
                if (imagenesCandidato.Length == 0 || imagenesCandidato.Length != imagenesExistente.Length)
                    throw new InvalidOperationException("Los recursos gráficos del PDF existente son diferentes.");
                for (int i = 0; i < imagenesCandidato.Length; i++)
                    if (!BytesIguales(imagenesCandidato[i], imagenesExistente[i]))
                        throw new InvalidOperationException("El QR embebido en el PDF existente es diferente.");
            }
            finally { candidato.Close(); existente.Close(); }
        }

        private static byte[][] LeerImagenes(PdfReader lector)
        {
            var resultado = new System.Collections.Generic.List<byte[]>();
            PdfDictionary recursos = lector.GetPageN(1).GetAsDict(PdfName.RESOURCES);
            PdfDictionary objetos = recursos == null ? null : recursos.GetAsDict(PdfName.XOBJECT);
            if (objetos == null) return resultado.ToArray();
            foreach (PdfName clave in objetos.Keys)
            {
                PRStream flujo = objetos.GetAsStream(clave) as PRStream;
                if (flujo != null && PdfName.IMAGE.Equals(flujo.GetAsName(PdfName.SUBTYPE)))
                    resultado.Add(PdfReader.GetStreamBytes(flujo));
            }
            return resultado.ToArray();
        }

        private static string EncodingLatin1(byte[] bytes)
        { return System.Text.Encoding.GetEncoding(1252).GetString(bytes ?? new byte[0]); }

        private static void ExigirMarcador(string contenido, string valor, string campo)
        {
            if (string.IsNullOrEmpty(valor) || contenido.IndexOf(EscaparLiteralPdf(valor),
                StringComparison.Ordinal) < 0)
                throw new InvalidOperationException("El PDF existente no permite validar " + campo + ".");
        }

        private static string EscaparLiteralPdf(string valor)
        { return valor.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)"); }

        private static byte[] ConstruirPdf(FacturaPdfData d)
        {
            using (var memoria = new MemoryStream())
            {
                var documento = new Document(PageSize.A4, 20f, 20f, 18f, 18f);
                PdfWriter.GetInstance(documento, memoria);
                try
                {
                    documento.Open();
                    AgregarTitulo(documento);
                    documento.Add(CrearEncabezado(d));
                    documento.Add(CrearReceptor(d));
                    documento.Add(CrearDetalle(d));
                    documento.Add(CrearTotales(d));
                    documento.Add(CrearPieFiscal(d));
                    var pagina = new Paragraph("Pág. 1/1", FuentePequena)
                    { Alignment = Element.ALIGN_CENTER, SpacingBefore = 5f };
                    documento.Add(pagina);
                }
                finally
                {
                    documento.Close();
                }
                return memoria.ToArray();
            }
        }

        private static void AgregarTitulo(Document documento)
        {
            var homologacion = new Paragraph("HOMOLOGACIÓN - DOCUMENTO DE PRUEBA", FuenteNegrita)
            { Alignment = Element.ALIGN_CENTER, SpacingAfter = 2f };
            documento.Add(homologacion);
            var original = new Paragraph("ORIGINAL", FuenteNegrita)
            { Alignment = Element.ALIGN_CENTER, SpacingAfter = 6f };
            documento.Add(original);
        }

        private static PdfPTable CrearEncabezado(FacturaPdfData d)
        {
            var tabla = new PdfPTable(new float[] { 46f, 12f, 42f })
            { WidthPercentage = 100f, SpacingAfter = 7f };

            var emisor = new Phrase();
            emisor.Add(new Phrase("Razón Social: ", FuenteNegrita));
            emisor.Add(new Phrase(d.RazonSocial + "\n", FuenteNormal));
            emisor.Add(new Phrase("Domicilio Comercial: ", FuenteNegrita));
            emisor.Add(new Phrase(d.DomicilioComercial + "\n", FuenteNormal));
            emisor.Add(new Phrase("Condición frente al IVA: ", FuenteNegrita));
            emisor.Add(new Phrase("Responsable Monotributo", FuenteNormal));
            tabla.AddCell(Celda(emisor, Element.ALIGN_LEFT, Element.ALIGN_MIDDLE, 8f));

            var letra = new Phrase();
            letra.Add(new Phrase("C\n", FuenteLetra));
            letra.Add(new Phrase("COD. 011", FuenteNegrita));
            tabla.AddCell(Celda(letra, Element.ALIGN_CENTER, Element.ALIGN_MIDDLE, 8f));

            var comprobante = new Phrase();
            comprobante.Add(new Phrase("FACTURA\n", FuenteTitulo));
            comprobante.Add(new Phrase("Punto de Venta: " + d.PuntoVenta.ToString("00000") + "\n", FuenteNormal));
            comprobante.Add(new Phrase("Comp. Nro: " + d.NumeroComprobante.ToString("00000000") + "\n", FuenteNormal));
            comprobante.Add(new Phrase("Fecha de Emisión: " + d.FechaEmision.ToString("dd/MM/yyyy") + "\n", FuenteNormal));
            comprobante.Add(new Phrase("CUIT: " + d.CuitEmisor.ToString(CultureInfo.InvariantCulture) + "\n", FuenteNormal));
            comprobante.Add(new Phrase("Ingresos Brutos: " + d.IngresosBrutos + "\n", FuenteNormal));
            comprobante.Add(new Phrase("Fecha de Inicio de Actividades: " +
                d.FechaInicioActividades.ToString("dd/MM/yyyy"), FuenteNormal));
            tabla.AddCell(Celda(comprobante, Element.ALIGN_LEFT, Element.ALIGN_MIDDLE, 8f));
            return tabla;
        }

        private static PdfPTable CrearReceptor(FacturaPdfData d)
        {
            var tabla = new PdfPTable(1) { WidthPercentage = 100f, SpacingAfter = 7f };
            var texto = new Phrase();
            texto.Add(new Phrase("A CONSUMIDOR FINAL\n", new Font(Font.HELVETICA, 11f, Font.BOLD)));
            texto.Add(new Phrase("Condición frente al IVA: Consumidor Final\n", FuenteNormal));
            texto.Add(new Phrase("Domicilio Comercial: NR\n", FuenteNormal));
            texto.Add(new Phrase("Condición de venta: " + d.CondicionVenta + "\n", FuenteNormal));
            texto.Add(new Phrase("Período del servicio: " + d.FechaServicioDesde.ToString("dd/MM/yyyy") +
                " al " + d.FechaServicioHasta.ToString("dd/MM/yyyy") + "\n", FuenteNormal));
            texto.Add(new Phrase("Vencimiento de pago: " + d.FechaVencimientoPago.ToString("dd/MM/yyyy"), FuenteNormal));
            tabla.AddCell(Celda(texto, Element.ALIGN_LEFT, Element.ALIGN_MIDDLE, 7f));
            return tabla;
        }

        private static PdfPTable CrearDetalle(FacturaPdfData d)
        {
            var tabla = new PdfPTable(new float[] { 12f, 16f, 38f, 17f, 17f })
            { WidthPercentage = 100f, SpacingAfter = 6f };
            AgregarCabecera(tabla, "Cantidad");
            AgregarCabecera(tabla, "U. medida");
            AgregarCabecera(tabla, "Descripción");
            AgregarCabecera(tabla, "Precio Unit.");
            AgregarCabecera(tabla, "Subtotal");
            tabla.AddCell(Celda(new Phrase("1,00", FuenteNormal), Element.ALIGN_RIGHT, Element.ALIGN_MIDDLE, 6f));
            tabla.AddCell(Celda(new Phrase("Servicio", FuenteNormal), Element.ALIGN_CENTER, Element.ALIGN_MIDDLE, 6f));
            tabla.AddCell(Celda(new Phrase(d.DescripcionServicio, FuenteNormal), Element.ALIGN_LEFT, Element.ALIGN_MIDDLE, 6f));
            tabla.AddCell(Celda(new Phrase(FormatearDinero(d.ImporteNeto), FuenteNormal), Element.ALIGN_RIGHT, Element.ALIGN_MIDDLE, 6f));
            tabla.AddCell(Celda(new Phrase(FormatearDinero(d.ImporteNeto), FuenteNormal), Element.ALIGN_RIGHT, Element.ALIGN_MIDDLE, 6f));
            return tabla;
        }

        private static PdfPTable CrearTotales(FacturaPdfData d)
        {
            var exterior = new PdfPTable(new float[] { 60f, 40f })
            { WidthPercentage = 100f, SpacingAfter = 7f };
            var vacia = Celda(new Phrase(string.Empty, FuenteNormal), Element.ALIGN_LEFT, Element.ALIGN_TOP, 0f);
            vacia.Border = Rectangle.NO_BORDER;
            exterior.AddCell(vacia);
            var totales = new PdfPTable(2) { WidthPercentage = 100f };
            AgregarTotal(totales, "Subtotal:", d.ImporteNeto, false);
            AgregarTotal(totales, "Otros tributos:", d.ImporteTributos, false);
            AgregarTotal(totales, "TOTAL:", d.ImporteTotal, true);
            exterior.AddCell(new PdfPCell(totales) { Padding = 0f, Border = Rectangle.NO_BORDER });
            return exterior;
        }

        private static PdfPTable CrearPieFiscal(FacturaPdfData d)
        {
            var tabla = new PdfPTable(new float[] { 42f, 20f, 38f })
            { WidthPercentage = 100f, SpacingAfter = 2f };
            var transparencia = new Phrase();
            transparencia.Add(new Phrase("Régimen de Transparencia Fiscal al Consumidor (Ley 27.743)\n", FuenteNegrita));
            transparencia.Add(new Phrase("IVA Contenido: " + FormatearDinero(d.IvaContenidoTransparencia) + "\n", FuenteNormal));
            transparencia.Add(new Phrase("Otros Impuestos Nacionales Indirectos: " +
                FormatearDinero(d.OtrosImpuestosNacionalesIndirectos), FuenteNormal));
            tabla.AddCell(Celda(transparencia, Element.ALIGN_LEFT, Element.ALIGN_MIDDLE, 7f));

            byte[] qrBytes = File.ReadAllBytes(d.RutaQrPng);
            Image qr = Image.GetInstance(qrBytes);
            qr.ScaleToFit(95f, 95f);
            tabla.AddCell(new PdfPCell(qr, true)
            {
                HorizontalAlignment = Element.ALIGN_CENTER,
                VerticalAlignment = Element.ALIGN_MIDDLE,
                Padding = 4f
            });

            var cae = new Phrase();
            cae.Add(new Phrase("CAE N°: ", FuenteNegrita));
            cae.Add(new Phrase(d.Cae + "\n", FuenteNormal));
            cae.Add(new Phrase("Fecha de Vto. de CAE: ", FuenteNegrita));
            cae.Add(new Phrase(d.VencimientoCae.ToString("dd/MM/yyyy") + "\n", FuenteNormal));
            cae.Add(new Phrase("Comprobante Autorizado", FuenteNegrita));
            tabla.AddCell(Celda(cae, Element.ALIGN_LEFT, Element.ALIGN_MIDDLE, 7f));
            return tabla;
        }

        private static PdfPCell Celda(Phrase frase, int horizontal, int vertical, float padding)
        {
            return new PdfPCell(frase)
            {
                HorizontalAlignment = horizontal,
                VerticalAlignment = vertical,
                Padding = padding,
                BorderWidth = 0.7f
            };
        }

        private static void AgregarCabecera(PdfPTable tabla, string texto)
        {
            var celda = Celda(new Phrase(texto, FuenteNegrita), Element.ALIGN_CENTER, Element.ALIGN_MIDDLE, 5f);
            celda.BackgroundColor = Color.LIGHT_GRAY;
            tabla.AddCell(celda);
        }

        private static void AgregarTotal(PdfPTable tabla, string etiqueta, decimal valor, bool destacado)
        {
            Font fuente = destacado ? new Font(Font.HELVETICA, 10f, Font.BOLD) : FuenteNormal;
            tabla.AddCell(Celda(new Phrase(etiqueta, fuente), Element.ALIGN_RIGHT, Element.ALIGN_MIDDLE, 5f));
            tabla.AddCell(Celda(new Phrase(FormatearDinero(valor), fuente), Element.ALIGN_RIGHT, Element.ALIGN_MIDDLE, 5f));
        }

        private static string FormatearDinero(decimal valor)
        {
            var formato = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
            formato.NumberDecimalSeparator = ",";
            formato.NumberGroupSeparator = ".";
            return "$ " + valor.ToString("N2", formato);
        }

        private static void Validar(FacturaPdfData d, string ruta)
        {
            if (d == null) throw new ArgumentNullException("datos");
            if (string.IsNullOrWhiteSpace(ruta)) throw new InvalidOperationException("La ruta del PDF está vacía.");
            if (string.IsNullOrWhiteSpace(d.RazonSocial) || string.IsNullOrWhiteSpace(d.DomicilioComercial) ||
                string.IsNullOrWhiteSpace(d.IngresosBrutos) || string.IsNullOrWhiteSpace(d.CondicionVenta) ||
                string.IsNullOrWhiteSpace(d.DescripcionServicio))
                throw new InvalidOperationException("Los datos comerciales del PDF están incompletos.");
            if (d.CuitEmisor <= 0 || d.CuitEmisor.ToString(CultureInfo.InvariantCulture).Length != 11 ||
                d.PuntoVenta <= 0 || d.TipoComprobante != 11 || d.NumeroComprobante <= 0)
                throw new InvalidOperationException("Los datos fiscales del PDF son inválidos.");
            if (d.ImporteNeto < 0 || d.ImporteTributos < 0 || d.ImporteTotal <= 0 ||
                d.ImporteNeto + d.ImporteTributos != d.ImporteTotal)
                throw new InvalidOperationException("Los importes del PDF son inconsistentes.");
            if (d.IvaContenidoTransparencia < 0 || d.OtrosImpuestosNacionalesIndirectos < 0)
                throw new InvalidOperationException("Los importes de Transparencia Fiscal son inválidos.");
            if (string.IsNullOrWhiteSpace(d.Cae) || d.Cae.Length != 14 ||
                string.IsNullOrWhiteSpace(d.RutaQrPng) || !File.Exists(d.RutaQrPng))
                throw new InvalidOperationException("El CAE o el QR del PDF no son válidos.");
        }

        private static void ValidarBytesPdf(byte[] pdf)
        {
            byte[] cabecera = { 37, 80, 68, 70, 45 };
            if (pdf == null || pdf.Length <= 1024)
                throw new InvalidOperationException("Mdoc devolvió un PDF vacío o demasiado pequeño.");
            for (int i = 0; i < cabecera.Length; i++)
                if (pdf[i] != cabecera[i])
                    throw new InvalidOperationException("El archivo generado no posee encabezado PDF.");
        }

        private static bool BytesIguales(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }
    }
}
