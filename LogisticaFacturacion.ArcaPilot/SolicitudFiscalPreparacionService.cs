using System;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class SolicitudFiscalPreparacionService
    {
        public SolicitudFiscalPreparada Preparar(BorradorFactura borrador,
            DecisionBorradorFactura decision, DateTime fechaPreparacion)
        {
            Validar(borrador, decision, fechaPreparacion);
            return new SolicitudFiscalPreparada(borrador, decision, fechaPreparacion);
        }

        private static void Validar(BorradorFactura b, DecisionBorradorFactura d,
            DateTime fechaPreparacion)
        {
            if (b == null) throw new InvalidOperationException("El borrador es obligatorio.");
            if (d == null) throw new InvalidOperationException("La decisión es obligatoria.");
            if (b.IdSolicitud == Guid.Empty) throw new InvalidOperationException("El borrador no tiene identificador.");
            if (b.Estado != "CONFIRMADA") throw new InvalidOperationException("Sólo un borrador confirmado puede prepararse fiscalmente.");
            if (d.IdSolicitud != b.IdSolicitud || d.EstadoAnterior != "BORRADOR" ||
                d.Accion != "CONFIRMAR" || d.EstadoResultante != "CONFIRMADA")
                throw new InvalidOperationException("La decisión no confirma este borrador.");
            if (d.FechaDecision == default(DateTime) || string.IsNullOrWhiteSpace(d.DecididoPor) ||
                !string.IsNullOrEmpty(d.Motivo))
                throw new InvalidOperationException("La evidencia de confirmación es inválida.");
            if (fechaPreparacion == default(DateTime) || fechaPreparacion < d.FechaDecision)
                throw new InvalidOperationException("La fecha de preparación es inválida.");

            // Estas reglas corresponden exclusivamente a la configuración piloto actual.
            bool fiscalValido = b.PuntoVenta == 4 && b.TipoComprobante == 11 && b.Concepto == 2 &&
                b.Receptor != null && b.Receptor.TipoDocumento == 99 && b.Receptor.NumeroDocumento == 0 &&
                b.Receptor.CondicionIvaId == 5 && !string.IsNullOrWhiteSpace(b.Receptor.Nombre) &&
                b.ImporteTotal > 0m && decimal.Round(b.ImporteTotal, 2) == b.ImporteTotal &&
                b.ImporteNeto == b.ImporteTotal && b.ImporteNoGravado == 0m && b.ImporteExento == 0m &&
                b.ImporteTributos == 0m && b.ImporteIva == 0m && b.Moneda == "PES" && b.Cotizacion == 1m &&
                b.Cantidad == 1m && b.Unidad == "Servicio" && b.Descripcion != null &&
                b.Descripcion.Length >= 2 && b.Descripcion.Length <= 300 &&
                !string.IsNullOrWhiteSpace(b.CondicionVenta) &&
                b.FechaEmisionPropuesta != default(DateTime) && b.FechaServicioDesde != default(DateTime) &&
                b.FechaServicioHasta != default(DateTime) && b.FechaVencimientoPago != default(DateTime);
            if (!fiscalValido)
                throw new InvalidOperationException("El borrador confirmado no cumple la configuración piloto.");
        }
    }
}
