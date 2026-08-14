using System;

namespace LogisticaFacturacion.ArcaPilot
{
    internal static class BorradorFacturaBuilder
    {
        public static BorradorFactura Crear(SolicitudFacturacion solicitud, DateTime fechaLocal)
        {
            ValidarSolicitud(solicitud);
            DateTime fecha = fechaLocal.Date;
            // Estos valores pertenecen exclusivamente al piloto local de H2.1.
            return new BorradorFactura
            {
                IdSolicitud = solicitud.IdSolicitud, PuntoVenta = 4,
                TipoComprobante = 11, DescripcionTipoComprobante = "Factura C", Concepto = 2,
                FechaEmisionPropuesta = fecha, FechaServicioDesde = fecha,
                FechaServicioHasta = fecha, FechaVencimientoPago = fecha,
                Receptor = solicitud.Receptor, ImporteTotal = solicitud.ImporteTotal,
                ImporteNeto = solicitud.ImporteTotal, ImporteNoGravado = 0m,
                ImporteExento = 0m, ImporteTributos = 0m, ImporteIva = 0m,
                Moneda = "PES", Cotizacion = 1m, Cantidad = 1m, Unidad = "Servicio",
                Descripcion = solicitud.Descripcion, CondicionVenta = solicitud.CondicionVenta
            };
        }

        private static void ValidarSolicitud(SolicitudFacturacion solicitud)
        {
            if (solicitud == null) throw new InvalidOperationException("La solicitud es obligatoria.");
            if (solicitud.IdSolicitud == Guid.Empty) throw new InvalidOperationException("La solicitud no tiene identificador.");
            if (solicitud.FechaRecepcion == default(DateTime)) throw new InvalidOperationException("La fecha de recepción es inválida.");
            if (string.IsNullOrWhiteSpace(solicitud.Origen)) throw new InvalidOperationException("El origen es obligatorio.");
            if (string.IsNullOrWhiteSpace(solicitud.ReferenciaOrigen)) throw new InvalidOperationException("La referencia de origen es obligatoria.");
            if (string.IsNullOrWhiteSpace(solicitud.Remitente)) throw new InvalidOperationException("El remitente es obligatorio.");
            if (solicitud.ImporteTotal <= 0m) throw new InvalidOperationException("El importe total debe ser mayor que cero.");
            if (decimal.Round(solicitud.ImporteTotal, 2) != solicitud.ImporteTotal) throw new InvalidOperationException("El importe total admite como máximo dos decimales.");
            if (solicitud.Descripcion == null || solicitud.Descripcion.Length < 2 || solicitud.Descripcion.Length > 300)
                throw new InvalidOperationException("La descripción debe tener entre 2 y 300 caracteres.");
            if (string.IsNullOrWhiteSpace(solicitud.CondicionVenta)) throw new InvalidOperationException("La condición de venta es obligatoria.");
            if (solicitud.Receptor == null || solicitud.Receptor.TipoDocumento != 99 || solicitud.Receptor.NumeroDocumento != 0 ||
                solicitud.Receptor.CondicionIvaId != 5 || string.IsNullOrWhiteSpace(solicitud.Receptor.DescripcionCondicionIva) ||
                string.IsNullOrWhiteSpace(solicitud.Receptor.Nombre))
                throw new InvalidOperationException("El receptor del piloto local no es válido.");
        }
    }
}
