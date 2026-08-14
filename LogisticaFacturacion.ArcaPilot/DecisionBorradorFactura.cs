using System;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class DecisionBorradorFactura
    {
        public DecisionBorradorFactura(Guid idSolicitud, string estadoAnterior,
            string accion, string estadoResultante, DateTime fechaDecision,
            string decididoPor, string motivo)
        {
            IdSolicitud = idSolicitud;
            EstadoAnterior = estadoAnterior;
            Accion = accion;
            EstadoResultante = estadoResultante;
            FechaDecision = fechaDecision;
            DecididoPor = decididoPor;
            Motivo = motivo;
        }

        public Guid IdSolicitud { get; private set; }
        public string EstadoAnterior { get; private set; }
        public string Accion { get; private set; }
        public string EstadoResultante { get; private set; }
        public DateTime FechaDecision { get; private set; }
        public string DecididoPor { get; private set; }
        public string Motivo { get; private set; }
    }
}
