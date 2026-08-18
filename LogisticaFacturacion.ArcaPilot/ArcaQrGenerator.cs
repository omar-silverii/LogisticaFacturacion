using System;
using System.Globalization;
using System.IO;
using System.Text;
using QRCoder;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class ArcaQrData
    {
        public string FechaComprobante { get; set; }
        public long CuitEmisor { get; set; }
        public int PuntoVenta { get; set; }
        public int TipoComprobante { get; set; }
        public long NumeroComprobante { get; set; }
        public decimal Importe { get; set; }
        public string Moneda { get; set; }
        public decimal Cotizacion { get; set; }
        public int TipoDocumentoReceptor { get; set; }
        public long NumeroDocumentoReceptor { get; set; }
        public string EmisionTipo { get; set; }
        public string CodigoAutorizacion { get; set; }
    }

    internal sealed class ArcaQrResult
    {
        public ArcaQrResult(string fechaRfc3339, string tipoCodigoAutorizacion, string rutaPng)
        {
            FechaRfc3339 = fechaRfc3339;
            TipoCodigoAutorizacion = tipoCodigoAutorizacion;
            RutaPng = rutaPng;
        }

        public string FechaRfc3339 { get; private set; }
        public string TipoCodigoAutorizacion { get; private set; }
        public string RutaPng { get; private set; }
    }

    internal static class ArcaQrGenerator
    {
        private const string UrlBase = "https://www.arca.gob.ar/fe/qr/";

        public static ArcaQrResult Generar(ArcaQrData datos, string rutaPng)
        {
            if (datos == null) throw new ArgumentNullException("datos");
            if (string.IsNullOrWhiteSpace(rutaPng))
                throw new InvalidOperationException("La ruta de salida del QR está vacía.");

            string fecha; string tipoCodigoAutorizacion;
            byte[] png = ConstruirPng(datos, out fecha, out tipoCodigoAutorizacion);
            string rutaCompleta = Path.GetFullPath(rutaPng);
            string carpeta = Path.GetDirectoryName(rutaCompleta);
            if (string.IsNullOrWhiteSpace(carpeta))
                throw new InvalidOperationException("No se pudo determinar la carpeta de salida del QR.");
            Directory.CreateDirectory(carpeta);

            if (File.Exists(rutaCompleta))
            {
                byte[] existente = File.ReadAllBytes(rutaCompleta);
                if (!BytesIguales(existente, png))
                    throw new InvalidOperationException(
                        "Ya existe un PNG diferente para el mismo comprobante; no se sobrescribió.");
            }
            else
            {
                File.WriteAllBytes(rutaCompleta, png);
            }

            var archivo = new FileInfo(rutaCompleta);
            if (!archivo.Exists || archivo.Length <= 8)
                throw new InvalidOperationException("El archivo PNG del QR no fue generado correctamente.");

            return new ArcaQrResult(fecha, tipoCodigoAutorizacion, rutaCompleta);
        }

        public static void ValidarExistente(ArcaQrData datos, string rutaPng)
        {
            if (string.IsNullOrWhiteSpace(rutaPng) || !File.Exists(rutaPng))
                throw new InvalidOperationException("El QR existente no fue encontrado.");
            string fecha; string tipo;
            byte[] esperado = ConstruirPng(datos, out fecha, out tipo);
            byte[] existente = File.ReadAllBytes(Path.GetFullPath(rutaPng));
            ValidarPng(existente);
            if (!BytesIguales(esperado, existente))
                throw new InvalidOperationException("El QR existente no coincide con el comprobante fiscal verificado.");
        }

        private static byte[] ConstruirPng(ArcaQrData datos, out string fecha,
            out string tipoCodigoAutorizacion)
        {
            if (datos == null) throw new ArgumentNullException("datos");
            fecha = ConvertirFecha(datos.FechaComprobante);
            ValidarDatos(datos);
            tipoCodigoAutorizacion = ObtenerTipoCodigoAutorizacion(datos.EmisionTipo);
            string json = ConstruirJson(datos, fecha, tipoCodigoAutorizacion);
            byte[] jsonBytes = Encoding.UTF8.GetBytes(json);
            string parametro = Uri.EscapeDataString(Convert.ToBase64String(jsonBytes));
            ValidarRoundTrip(parametro, jsonBytes);
            string url = UrlBase + "?p=" + parametro;
            byte[] png;
            using (QRCodeData qrData = QRCodeGenerator.GenerateQrCode(url, QRCodeGenerator.ECCLevel.Q))
            using (var qr = new PngByteQRCode(qrData)) png = qr.GetGraphic(20);
            ValidarPng(png);
            return png;
        }

        private static void ValidarDatos(ArcaQrData d)
        {
            if (d.CuitEmisor <= 0 || d.CuitEmisor.ToString(CultureInfo.InvariantCulture).Length != 11)
                throw new InvalidOperationException("La CUIT del emisor no es válida para el QR.");
            if (d.PuntoVenta <= 0 || d.TipoComprobante <= 0 || d.NumeroComprobante <= 0)
                throw new InvalidOperationException("Los identificadores del comprobante no son válidos para el QR.");
            if (d.Importe < 0 || Decimal.Round(d.Importe, 2) != d.Importe)
                throw new InvalidOperationException("El importe no cumple el máximo de dos decimales.");
            if (string.IsNullOrWhiteSpace(d.Moneda) || d.Moneda.Length != 3)
                throw new InvalidOperationException("La moneda no es válida para el QR.");
            if (d.Cotizacion <= 0 || Decimal.Round(d.Cotizacion, 6) != d.Cotizacion)
                throw new InvalidOperationException("La cotización no cumple el máximo de seis decimales.");
            if (!EsCodigoNumerico(d.CodigoAutorizacion, 14))
                throw new InvalidOperationException("El código de autorización no contiene 14 dígitos.");

            bool consumidorFinalNoIdentificado =
                d.TipoDocumentoReceptor == 99 && d.NumeroDocumentoReceptor == 0;
            if (!consumidorFinalNoIdentificado &&
                (d.TipoDocumentoReceptor <= 0 || d.NumeroDocumentoReceptor <= 0))
                throw new InvalidOperationException(
                    "Los datos del receptor deben informarse juntos cuando existe identificación.");
        }

        private static string ConvertirFecha(string valor)
        {
            DateTime fecha;
            if (!DateTime.TryParseExact(valor, "yyyyMMdd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out fecha))
                throw new InvalidOperationException("La fecha del comprobante no es válida para el QR.");
            return fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        private static string ObtenerTipoCodigoAutorizacion(string emisionTipo)
        {
            if (string.Equals(emisionTipo, "CAE", StringComparison.Ordinal)) return "E";
            if (string.Equals(emisionTipo, "CAEA", StringComparison.Ordinal)) return "A";
            throw new InvalidOperationException("El tipo de emisión no es válido para el QR.");
        }

        private static string ConstruirJson(ArcaQrData d, string fecha, string tipoAutorizacion)
        {
            bool omitirReceptor = d.TipoDocumentoReceptor == 99 && d.NumeroDocumentoReceptor == 0;
            var json = new StringBuilder(256);
            json.Append("{\"ver\":1");
            AgregarString(json, "fecha", fecha);
            AgregarNumero(json, "cuit", d.CuitEmisor.ToString(CultureInfo.InvariantCulture));
            AgregarNumero(json, "ptoVta", d.PuntoVenta.ToString(CultureInfo.InvariantCulture));
            AgregarNumero(json, "tipoCmp", d.TipoComprobante.ToString(CultureInfo.InvariantCulture));
            AgregarNumero(json, "nroCmp", d.NumeroComprobante.ToString(CultureInfo.InvariantCulture));
            AgregarNumero(json, "importe", d.Importe.ToString("0.##", CultureInfo.InvariantCulture));
            AgregarString(json, "moneda", d.Moneda);
            AgregarNumero(json, "ctz", d.Cotizacion.ToString("0.######", CultureInfo.InvariantCulture));
            if (!omitirReceptor)
            {
                AgregarNumero(json, "tipoDocRec", d.TipoDocumentoReceptor.ToString(CultureInfo.InvariantCulture));
                AgregarNumero(json, "nroDocRec", d.NumeroDocumentoReceptor.ToString(CultureInfo.InvariantCulture));
            }
            AgregarString(json, "tipoCodAut", tipoAutorizacion);
            AgregarNumero(json, "codAut", d.CodigoAutorizacion);
            json.Append('}');
            return json.ToString();
        }

        private static void AgregarString(StringBuilder json, string nombre, string valor)
        {
            json.Append(",\"").Append(nombre).Append("\":\"").Append(EscaparJson(valor)).Append('"');
        }

        private static void AgregarNumero(StringBuilder json, string nombre, string valor)
        {
            json.Append(",\"").Append(nombre).Append("\":").Append(valor);
        }

        private static string EscaparJson(string valor)
        {
            if (valor == null) throw new InvalidOperationException("Un valor de texto del QR es nulo.");
            var resultado = new StringBuilder(valor.Length);
            foreach (char c in valor)
            {
                switch (c)
                {
                    case '"': resultado.Append("\\\""); break;
                    case '\\': resultado.Append("\\\\"); break;
                    case '\b': resultado.Append("\\b"); break;
                    case '\f': resultado.Append("\\f"); break;
                    case '\n': resultado.Append("\\n"); break;
                    case '\r': resultado.Append("\\r"); break;
                    case '\t': resultado.Append("\\t"); break;
                    default:
                        if (c < 0x20) resultado.Append("\\u").Append(((int)c).ToString("x4"));
                        else resultado.Append(c);
                        break;
                }
            }
            return resultado.ToString();
        }

        private static void ValidarRoundTrip(string parametro, byte[] original)
        {
            byte[] recuperado;
            try
            {
                recuperado = Convert.FromBase64String(Uri.UnescapeDataString(parametro));
            }
            catch (FormatException ex)
            {
                throw new InvalidOperationException("El round-trip Base64 del QR falló.", ex);
            }
            if (!BytesIguales(original, recuperado))
                throw new InvalidOperationException("El round-trip Base64 no coincide con el JSON original.");
        }

        private static void ValidarPng(byte[] png)
        {
            byte[] firma = { 137, 80, 78, 71, 13, 10, 26, 10 };
            if (png == null || png.Length <= firma.Length)
                throw new InvalidOperationException("QRCoder devolvió un PNG vacío.");
            for (int i = 0; i < firma.Length; i++)
                if (png[i] != firma[i])
                    throw new InvalidOperationException("QRCoder no devolvió un PNG válido.");
        }

        private static bool EsCodigoNumerico(string valor, int longitud)
        {
            if (string.IsNullOrWhiteSpace(valor) || valor.Length != longitud) return false;
            foreach (char c in valor) if (c < '0' || c > '9') return false;
            return true;
        }

        private static bool BytesIguales(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }
    }
}
