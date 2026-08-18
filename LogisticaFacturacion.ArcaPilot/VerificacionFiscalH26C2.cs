using System;
using System.Collections.Generic;

namespace LogisticaFacturacion.ArcaPilot
{
    internal static class VerificacionFiscalH26C2
    {
        public static string[] ValidarSnapshot(OperacionEmisionPiloto operacion)
        {
            var diferencias = new List<string>();
            if (operacion == null) { diferencias.Add("Operacion"); return diferencias.ToArray(); }
            AgregarSi(diferencias, operacion.Version != 1, "Version");
            AgregarSi(diferencias, operacion.IdOperacion == Guid.Empty, "IdOperacion");
            AgregarSi(diferencias, operacion.Ambiente != "HOMOLOGACION", "Ambiente");
            AgregarSi(diferencias, operacion.Estado != "AUTORIZADA_PENDIENTE_DOCUMENTO", "Estado");
            AgregarSi(diferencias, operacion.PuntoVenta <= 0, "PtoVta");
            AgregarSi(diferencias, operacion.TipoComprobante <= 0, "CbteTipo");
            AgregarSi(diferencias, operacion.NumeroComprobante <= 0, "CbteNro");
            AgregarSi(diferencias, operacion.Concepto <= 0, "Concepto");
            AgregarSi(diferencias, operacion.DocTipo < 0, "DocTipo");
            AgregarSi(diferencias, operacion.DocNro < 0, "DocNro");
            AgregarSi(diferencias, !EsFechaValida(operacion.Fecha, "yyyyMMdd"), "CbteFch");
            AgregarSi(diferencias, operacion.ImporteTotal <= 0, "ImpTotal");
            AgregarSi(diferencias, operacion.ImporteNoGravado < 0, "ImpTotConc");
            AgregarSi(diferencias, operacion.ImporteNeto < 0, "ImpNeto");
            AgregarSi(diferencias, operacion.ImporteExento < 0, "ImpOpEx");
            AgregarSi(diferencias, operacion.ImporteTributos < 0, "ImpTrib");
            AgregarSi(diferencias, operacion.ImporteIva < 0, "ImpIVA");
            bool requiereFechasServicio = operacion.Concepto == 2 || operacion.Concepto == 3;
            AgregarSi(diferencias, requiereFechasServicio &&
                !EsFechaValida(operacion.FechaServicioDesde, "yyyyMMdd"), "FchServDesde");
            AgregarSi(diferencias, requiereFechasServicio &&
                !EsFechaValida(operacion.FechaServicioHasta, "yyyyMMdd"), "FchServHasta");
            AgregarSi(diferencias, requiereFechasServicio &&
                !EsFechaValida(operacion.FechaVencimientoPago, "yyyyMMdd"), "FchVtoPago");
            AgregarSi(diferencias, string.IsNullOrWhiteSpace(operacion.Moneda), "MonId");
            AgregarSi(diferencias, operacion.Cotizacion <= 0, "MonCotiz");
            AgregarSi(diferencias, operacion.ResultadoArca != "A", "Resultado");
            AgregarSi(diferencias, !EsCodigoAutorizacionValido(operacion.CodigoAutorizacion), "CAE");
            AgregarSi(diferencias, !EsFechaValida(operacion.VencimientoAutorizacion, "yyyyMMdd"), "VencimientoCAE");
            AgregarSi(diferencias, !EsFechaProcesoValida(operacion.FechaProceso), "FechaProceso");
            AgregarSi(diferencias, operacion.FechaDocumentacion != default(DateTimeOffset) ||
                !string.IsNullOrEmpty(operacion.RutaQrRelativa) || !string.IsNullOrEmpty(operacion.HashQrSha256) ||
                !string.IsNullOrEmpty(operacion.RutaPdfRelativa) || !string.IsNullOrEmpty(operacion.HashPdfSha256),
                "EvidenciaDocumental");
            return diferencias.ToArray();
        }

        public static string[] Comparar(ComprobanteConsultaResult consulta, OperacionEmisionPiloto operacion)
        {
            var diferencias = new List<string>();
            if (consulta == null) { diferencias.Add("Respuesta"); return diferencias.ToArray(); }
            AgregarSi(diferencias, consulta.Errores == null || consulta.Errores.Length != 0, "Errors");
            ComprobanteConsultado c = consulta.Comprobante;
            if (c == null) { diferencias.Add("ResultGet"); return diferencias.ToArray(); }
            AgregarSi(diferencias, c.PuntoVenta != operacion.PuntoVenta, "PtoVta");
            AgregarSi(diferencias, c.TipoComprobante != operacion.TipoComprobante, "CbteTipo");
            AgregarSi(diferencias, c.CbteDesde != operacion.NumeroComprobante, "CbteDesde");
            AgregarSi(diferencias, c.CbteHasta != operacion.NumeroComprobante, "CbteHasta");
            AgregarSi(diferencias, c.Concepto != operacion.Concepto, "Concepto");
            AgregarSi(diferencias, c.DocTipo != operacion.DocTipo, "DocTipo");
            AgregarSi(diferencias, c.DocNro != operacion.DocNro, "DocNro");
            AgregarSi(diferencias, c.Fecha != operacion.Fecha, "CbteFch");
            AgregarSi(diferencias, c.ImporteTotal != operacion.ImporteTotal, "ImpTotal");
            AgregarSi(diferencias, c.ImporteNoGravado != operacion.ImporteNoGravado, "ImpTotConc");
            AgregarSi(diferencias, c.ImporteNeto != operacion.ImporteNeto, "ImpNeto");
            AgregarSi(diferencias, c.ImporteExento != operacion.ImporteExento, "ImpOpEx");
            AgregarSi(diferencias, c.ImporteIva != operacion.ImporteIva, "ImpIVA");
            AgregarSi(diferencias, c.ImporteTributos != operacion.ImporteTributos, "ImpTrib");
            AgregarSi(diferencias, c.FechaServicioDesde != operacion.FechaServicioDesde, "FchServDesde");
            AgregarSi(diferencias, c.FechaServicioHasta != operacion.FechaServicioHasta, "FchServHasta");
            AgregarSi(diferencias, c.FechaVencimientoPago != operacion.FechaVencimientoPago, "FchVtoPago");
            AgregarSi(diferencias, c.Moneda != operacion.Moneda, "MonId");
            AgregarSi(diferencias, c.Cotizacion != operacion.Cotizacion, "MonCotiz");
            AgregarSi(diferencias, c.Resultado != operacion.ResultadoArca, "Resultado");
            AgregarSi(diferencias, c.EmisionTipo != "CAE", "EmisionTipo");
            AgregarSi(diferencias, c.CodigoAutorizacion != operacion.CodigoAutorizacion, "CAE");
            AgregarSi(diferencias, c.FechaVencimiento != operacion.VencimientoAutorizacion, "VencimientoCAE");
            AgregarSi(diferencias, c.FechaProceso != operacion.FechaProceso, "FechaProceso");
            return diferencias.ToArray();
        }

        public static bool SnapshotCompletoIgual(OperacionEmisionPiloto a, OperacionEmisionPiloto b)
        {
            return a != null && b != null && a.Version == b.Version && a.IdOperacion == b.IdOperacion &&
                a.IdSolicitud == b.IdSolicitud && a.Origen == b.Origen && a.ReferenciaOrigen == b.ReferenciaOrigen &&
                a.Ambiente == b.Ambiente && a.Estado == b.Estado && a.FechaCreacion == b.FechaCreacion &&
                a.FechaActualizacion == b.FechaActualizacion && a.FechaDecision == b.FechaDecision &&
                a.DecididoPor == b.DecididoPor && a.PuntoVenta == b.PuntoVenta &&
                a.TipoComprobante == b.TipoComprobante && a.Concepto == b.Concepto && a.DocTipo == b.DocTipo &&
                a.DocNro == b.DocNro && a.CondicionIvaReceptorId == b.CondicionIvaReceptorId &&
                a.NumeroComprobante == b.NumeroComprobante && a.Fecha == b.Fecha &&
                a.FechaServicioDesde == b.FechaServicioDesde && a.FechaServicioHasta == b.FechaServicioHasta &&
                a.FechaVencimientoPago == b.FechaVencimientoPago && a.ImporteTotal == b.ImporteTotal &&
                a.ImporteNoGravado == b.ImporteNoGravado && a.ImporteNeto == b.ImporteNeto &&
                a.ImporteExento == b.ImporteExento && a.ImporteTributos == b.ImporteTributos &&
                a.ImporteIva == b.ImporteIva && a.Moneda == b.Moneda && a.Cotizacion == b.Cotizacion &&
                a.Cantidad == b.Cantidad && a.Unidad == b.Unidad && a.Descripcion == b.Descripcion &&
                a.CondicionVenta == b.CondicionVenta && a.ResultadoArca == b.ResultadoArca &&
                a.CodigoAutorizacion == b.CodigoAutorizacion &&
                a.VencimientoAutorizacion == b.VencimientoAutorizacion && a.FechaProceso == b.FechaProceso &&
                a.Diagnostico == b.Diagnostico && a.FechaDocumentacion == b.FechaDocumentacion &&
                a.RutaQrRelativa == b.RutaQrRelativa && a.HashQrSha256 == b.HashQrSha256 &&
                a.RutaPdfRelativa == b.RutaPdfRelativa && a.HashPdfSha256 == b.HashPdfSha256;
        }

        private static void AgregarSi(List<string> diferencias, bool condicion, string campo)
        { if (condicion && !diferencias.Contains(campo)) diferencias.Add(campo); }

        private static bool EsCodigoAutorizacionValido(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor) || valor.Length != 14) return false;
            foreach (char caracter in valor) if (caracter < '0' || caracter > '9') return false;
            return true;
        }

        private static bool EsFechaProcesoValida(string valor)
        { return EsFechaValida(valor, "yyyyMMddHHmmss") || EsFechaValida(valor, "yyyyMMdd"); }

        private static bool EsFechaValida(string valor, string formato)
        {
            DateTime fecha;
            return !string.IsNullOrWhiteSpace(valor) && DateTime.TryParseExact(valor, formato,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out fecha);
        }
    }
}
