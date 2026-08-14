using System;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class BorradorFactura
    {
        public Guid IdSolicitud { get; internal set; }
        public string Estado { get; private set; } = "BORRADOR";
        public int PuntoVenta { get; internal set; }
        public int TipoComprobante { get; internal set; }
        public string DescripcionTipoComprobante { get; internal set; }
        public int Concepto { get; internal set; }
        public DateTime FechaEmisionPropuesta { get; internal set; }
        public DateTime FechaServicioDesde { get; internal set; }
        public DateTime FechaServicioHasta { get; internal set; }
        public DateTime FechaVencimientoPago { get; internal set; }
        public ReceptorFacturacion Receptor { get; internal set; }
        public decimal ImporteTotal { get; internal set; }
        public decimal ImporteNeto { get; internal set; }
        public decimal ImporteNoGravado { get; internal set; }
        public decimal ImporteExento { get; internal set; }
        public decimal ImporteTributos { get; internal set; }
        public decimal ImporteIva { get; internal set; }
        public string Moneda { get; internal set; }
        public decimal Cotizacion { get; internal set; }
        public decimal Cantidad { get; internal set; }
        public string Unidad { get; internal set; }
        public string Descripcion { get; internal set; }
        public string CondicionVenta { get; internal set; }

        internal void AplicarEstadoResultante(string estadoResultante)
        {
            if (!string.Equals(Estado, "BORRADOR", StringComparison.Ordinal) ||
                (!string.Equals(estadoResultante, "CONFIRMADA", StringComparison.Ordinal) &&
                 !string.Equals(estadoResultante, "RECHAZADA", StringComparison.Ordinal)))
                throw new InvalidOperationException("La transición de estado del borrador no está permitida.");
            Estado = estadoResultante;
        }
    }
}
