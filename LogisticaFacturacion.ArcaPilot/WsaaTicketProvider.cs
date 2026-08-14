using System;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class WsaaTicketAcquireResult
    {
        public WsaaTicketAcquireResult(WsaaTicketCacheEntry ticket, string origen)
        { Ticket = ticket; Origen = origen; }
        public WsaaTicketCacheEntry Ticket { get; private set; }
        public string Origen { get; private set; }
    }

    internal sealed class WsaaTicketCacheValidationException : Exception
    {
        public WsaaTicketCacheValidationException(string message, Exception innerException)
            : base(message, innerException) { }
    }

    internal sealed class WsaaTicketProvider
    {
        private readonly WsaaTicketCache cache;

        public WsaaTicketProvider(WsaaTicketCache cache)
        { this.cache = cache ?? throw new ArgumentNullException("cache"); }

        public WsaaTicketAcquireResult Obtener(string ambiente, string servicio,
            string certificadoHuella, DateTimeOffset ahora,
            Func<WsaaTicketCacheEntry> solicitarNuevo, Action<string> informar)
        {
            if (solicitarNuevo == null) throw new ArgumentNullException("solicitarNuevo");
            if (informar == null) throw new ArgumentNullException("informar");
            WsaaTicketCacheEntry ticket;
            if (!System.IO.File.Exists(cache.RutaArchivo))
            {
                informar("CACHE TA: AUSENTE");
            }
            else if (!cache.IntentarLeer(out ticket))
            {
                informar("CACHE TA: INVÁLIDO");
            }
            else
            {
                informar("CACHE TA: RECUPERADO");
                WsaaTicketCacheVigencia vigencia = cache.EvaluarVigencia(
                    ticket, ambiente, servicio, certificadoHuella, ahora);
                if (vigencia == WsaaTicketCacheVigencia.Vigente)
                {
                    informar("CACHE TA: VIGENTE");
                    informar("DECISIÓN TA: REUTILIZAR");
                    informar("WSAA LoginCms: NO INVOCADO");
                    return new WsaaTicketAcquireResult(ticket, "CACHE");
                }
                informar(vigencia == WsaaTicketCacheVigencia.Expirado ? "CACHE TA: EXPIRADO" :
                    vigencia == WsaaTicketCacheVigencia.MargenPreventivo ? "CACHE TA: MARGEN PREVENTIVO" :
                    vigencia == WsaaTicketCacheVigencia.ContextoIncorrecto ? "CACHE TA: CONTEXTO INCORRECTO" :
                    "CACHE TA: INVÁLIDO");
                cache.Eliminar();
            }

            informar("DECISIÓN TA: SOLICITAR NUEVO");
            ticket = solicitarNuevo(); // Se invoca como máximo una vez por operación.
            informar("WSAA LoginCms: INVOCADO");
            informar("TA NUEVO: RECIBIDO");
            try
            {
                cache.Guardar(ticket);
                informar("CACHE TA REAL: GUARDADO");
                WsaaTicketCacheEntry releido;
                if (!cache.IntentarLeer(out releido) ||
                    cache.EvaluarVigencia(releido, ambiente, servicio, certificadoHuella,
                        DateTimeOffset.Now) != WsaaTicketCacheVigencia.Vigente)
                    throw new InvalidOperationException("El cache recién guardado no es reutilizable.");
                informar("CACHE TA REAL: VALIDADO");
                return new WsaaTicketAcquireResult(releido, "WSAA_NUEVO");
            }
            catch (Exception ex) when (!(ex is WsaaTicketCacheValidationException))
            {
                throw new WsaaTicketCacheValidationException(
                    "TA OBTENIDO PERO CACHE NO VALIDADO", ex);
            }
        }
    }
}
