using System;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class DecisionBorradorService
    {
        private const string EstadoBorrador = "BORRADOR";
        private const string ActorPiloto = "OPERADOR_LOCAL";

        public DecisionBorradorFactura Decidir(
            BorradorFactura borrador, string accion, string motivo, DateTime fechaDecision)
        {
            if (borrador == null) throw new InvalidOperationException("El borrador es obligatorio.");
            if (!string.Equals(borrador.Estado, EstadoBorrador, StringComparison.Ordinal))
                throw new InvalidOperationException("Sólo un borrador sin decisión puede confirmarse, rechazarse o cancelarse.");
            if (fechaDecision == default(DateTime))
                throw new InvalidOperationException("La fecha de decisión es inválida.");

            string estadoResultante;
            string motivoNormalizado = NormalizarMotivo(motivo);
            if (string.Equals(accion, "CONFIRMAR", StringComparison.Ordinal))
            {
                estadoResultante = "CONFIRMADA";
                motivoNormalizado = string.Empty;
            }
            else if (string.Equals(accion, "RECHAZAR", StringComparison.Ordinal))
            {
                if (motivoNormalizado.Length < 2 || motivoNormalizado.Length > 300)
                    throw new InvalidOperationException("El motivo del rechazo debe tener entre 2 y 300 caracteres.");
                estadoResultante = "RECHAZADA";
            }
            else if (string.Equals(accion, "CANCELAR", StringComparison.Ordinal))
            {
                estadoResultante = EstadoBorrador;
                motivoNormalizado = string.Empty;
            }
            else
            {
                throw new InvalidOperationException("La acción indicada no es válida.");
            }

            var decision = new DecisionBorradorFactura(
                borrador.IdSolicitud, EstadoBorrador, accion, estadoResultante,
                fechaDecision, ActorPiloto, motivoNormalizado);
            if (!string.Equals(accion, "CANCELAR", StringComparison.Ordinal))
                borrador.AplicarEstadoResultante(estadoResultante);
            return decision;
        }

        private static string NormalizarMotivo(string motivo)
        {
            return (motivo ?? string.Empty).Replace('\r', ' ').Replace('\n', ' ').Trim();
        }
    }
}
