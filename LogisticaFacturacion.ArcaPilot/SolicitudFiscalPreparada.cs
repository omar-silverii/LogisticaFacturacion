using System;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class SolicitudFiscalPreparada
    {
        internal SolicitudFiscalPreparada(BorradorFactura borrador,
            DecisionBorradorFactura decision, DateTime fechaPreparacion)
        {
            IdSolicitud = borrador.IdSolicitud;
            Estado = "PREPARADA";
            FechaPreparacion = fechaPreparacion;
            FechaDecision = decision.FechaDecision;
            DecididoPor = decision.DecididoPor;
            PuntoVenta = borrador.PuntoVenta;
            TipoComprobante = borrador.TipoComprobante;
            DescripcionTipoComprobante = borrador.DescripcionTipoComprobante;
            Concepto = borrador.Concepto;
            TipoDocumentoReceptor = borrador.Receptor.TipoDocumento;
            NumeroDocumentoReceptor = borrador.Receptor.NumeroDocumento;
            CondicionIvaReceptorId = borrador.Receptor.CondicionIvaId;
            DescripcionReceptor = borrador.Receptor.Nombre;
            FechaComprobante = borrador.FechaEmisionPropuesta;
            FechaServicioDesde = borrador.FechaServicioDesde;
            FechaServicioHasta = borrador.FechaServicioHasta;
            FechaVencimientoPago = borrador.FechaVencimientoPago;
            ImporteTotal = borrador.ImporteTotal;
            ImporteNoGravado = borrador.ImporteNoGravado;
            ImporteNeto = borrador.ImporteNeto;
            ImporteExento = borrador.ImporteExento;
            ImporteTributos = borrador.ImporteTributos;
            ImporteIva = borrador.ImporteIva;
            Moneda = borrador.Moneda;
            Cotizacion = borrador.Cotizacion;
            Cantidad = borrador.Cantidad;
            Unidad = borrador.Unidad;
            Descripcion = borrador.Descripcion;
            CondicionVenta = borrador.CondicionVenta;
        }

        public Guid IdSolicitud { get; private set; }
        public string Estado { get; private set; }
        public DateTime FechaPreparacion { get; private set; }
        public DateTime FechaDecision { get; private set; }
        public string DecididoPor { get; private set; }
        public int PuntoVenta { get; private set; }
        public int TipoComprobante { get; private set; }
        public string DescripcionTipoComprobante { get; private set; }
        public int Concepto { get; private set; }
        public int TipoDocumentoReceptor { get; private set; }
        public long NumeroDocumentoReceptor { get; private set; }
        public int CondicionIvaReceptorId { get; private set; }
        public string DescripcionReceptor { get; private set; }
        public DateTime FechaComprobante { get; private set; }
        public DateTime FechaServicioDesde { get; private set; }
        public DateTime FechaServicioHasta { get; private set; }
        public DateTime FechaVencimientoPago { get; private set; }
        public decimal ImporteTotal { get; private set; }
        public decimal ImporteNoGravado { get; private set; }
        public decimal ImporteNeto { get; private set; }
        public decimal ImporteExento { get; private set; }
        public decimal ImporteTributos { get; private set; }
        public decimal ImporteIva { get; private set; }
        public string Moneda { get; private set; }
        public decimal Cotizacion { get; private set; }
        public decimal Cantidad { get; private set; }
        public string Unidad { get; private set; }
        public string Descripcion { get; private set; }
        public string CondicionVenta { get; private set; }
    }
}
