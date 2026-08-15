using System;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class OperacionEmisionPiloto
    {
        public int Version { get; internal set; }
        public Guid IdOperacion { get; internal set; }
        public Guid IdSolicitud { get; internal set; }
        public string Origen { get; internal set; }
        public string ReferenciaOrigen { get; internal set; }
        public string Ambiente { get; internal set; }
        public string Estado { get; internal set; }
        public DateTimeOffset FechaCreacion { get; internal set; }
        public DateTimeOffset FechaActualizacion { get; internal set; }
        public DateTime FechaDecision { get; internal set; }
        public string DecididoPor { get; internal set; }
        public int PuntoVenta { get; internal set; }
        public int TipoComprobante { get; internal set; }
        public int Concepto { get; internal set; }
        public int DocTipo { get; internal set; }
        public long DocNro { get; internal set; }
        public int CondicionIvaReceptorId { get; internal set; }
        public long NumeroComprobante { get; internal set; }
        public string Fecha { get; internal set; }
        public string FechaServicioDesde { get; internal set; }
        public string FechaServicioHasta { get; internal set; }
        public string FechaVencimientoPago { get; internal set; }
        public decimal ImporteTotal { get; internal set; }
        public decimal ImporteNoGravado { get; internal set; }
        public decimal ImporteNeto { get; internal set; }
        public decimal ImporteExento { get; internal set; }
        public decimal ImporteTributos { get; internal set; }
        public decimal ImporteIva { get; internal set; }
        public string Moneda { get; internal set; }
        public decimal Cotizacion { get; internal set; }
        public decimal Cantidad { get; internal set; }
        public string Unidad { get; internal set; }
        public string Descripcion { get; internal set; }
        public string CondicionVenta { get; internal set; }
        public string ResultadoArca { get; internal set; }
        public string CodigoAutorizacion { get; internal set; }
        public string VencimientoAutorizacion { get; internal set; }
        public string FechaProceso { get; internal set; }
        public string Diagnostico { get; internal set; }
        public DateTimeOffset FechaDocumentacion { get; internal set; }
        public string RutaQrRelativa { get; internal set; }
        public string HashQrSha256 { get; internal set; }
        public string RutaPdfRelativa { get; internal set; }
        public string HashPdfSha256 { get; internal set; }
    }

    internal sealed class OperacionEmisionStoreInspection
    {
        public OperacionEmisionStoreInspection(OperacionEmisionPiloto[] operaciones, bool hayCorruptos)
        { Operaciones = operaciones; HayCorruptos = hayCorruptos; }
        public OperacionEmisionPiloto[] Operaciones { get; private set; }
        public bool HayCorruptos { get; private set; }
    }
}
