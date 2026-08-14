using System;
using System.Globalization;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class FeCaeSolicitudAdapter
    {
        public FeCaeSolicitud Crear(SolicitudFiscalPreparada preparada,
            long numeroComprobanteAsignado)
        {
            ValidarEntrada(preparada, numeroComprobanteAsignado);
            var solicitud = new FeCaeSolicitud
            {
                PuntoVenta = preparada.PuntoVenta,
                TipoComprobante = preparada.TipoComprobante,
                Concepto = preparada.Concepto,
                DocTipo = preparada.TipoDocumentoReceptor,
                DocNro = preparada.NumeroDocumentoReceptor,
                CondicionIvaReceptorId = preparada.CondicionIvaReceptorId,
                NumeroComprobante = numeroComprobanteAsignado,
                Fecha = FormatearFecha(preparada.FechaComprobante),
                ImporteTotal = preparada.ImporteTotal,
                ImporteNoGravado = preparada.ImporteNoGravado,
                ImporteNeto = preparada.ImporteNeto,
                ImporteExento = preparada.ImporteExento,
                ImporteTributos = preparada.ImporteTributos,
                ImporteIva = preparada.ImporteIva,
                FechaServicioDesde = FormatearFecha(preparada.FechaServicioDesde),
                FechaServicioHasta = FormatearFecha(preparada.FechaServicioHasta),
                FechaVencimientoPago = FormatearFecha(preparada.FechaVencimientoPago),
                Moneda = preparada.Moneda,
                CotizacionMoneda = preparada.Cotizacion
            };
            solicitud.Validar();
            return solicitud;
        }

        private static void ValidarEntrada(SolicitudFiscalPreparada p, long numero)
        {
            if (p == null) throw new InvalidOperationException("La solicitud fiscal preparada es obligatoria.");
            if (p.Estado != "PREPARADA" || p.IdSolicitud == Guid.Empty)
                throw new InvalidOperationException("La solicitud fiscal no está preparada correctamente.");
            if (numero <= 0) throw new InvalidOperationException("El número de comprobante debe ser asignado por una etapa externa.");
            // Estas reglas pertenecen exclusivamente a la configuración piloto actual.
            bool valida = p.PuntoVenta == 4 && p.TipoComprobante == 11 && p.Concepto == 2 &&
                p.TipoDocumentoReceptor == 99 && p.NumeroDocumentoReceptor == 0 &&
                p.CondicionIvaReceptorId == 5 && p.ImporteTotal > 0m &&
                p.ImporteNeto == p.ImporteTotal && p.ImporteNoGravado == 0m &&
                p.ImporteExento == 0m && p.ImporteTributos == 0m && p.ImporteIva == 0m &&
                p.Moneda == "PES" && p.Cotizacion == 1m &&
                p.FechaComprobante != default(DateTime) && p.FechaServicioDesde != default(DateTime) &&
                p.FechaServicioHasta != default(DateTime) && p.FechaVencimientoPago != default(DateTime) &&
                p.FechaServicioDesde <= p.FechaServicioHasta;
            if (!valida) throw new InvalidOperationException("La solicitud preparada no cumple la configuración piloto H2.5.");
        }

        private static string FormatearFecha(DateTime fecha)
        {
            return fecha.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        }
    }
}
