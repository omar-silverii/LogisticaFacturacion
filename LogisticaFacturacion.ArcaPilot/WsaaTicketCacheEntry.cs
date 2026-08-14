using System;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class WsaaTicketCacheEntry
    {
        public WsaaTicketCacheEntry(int version, string ambiente, string servicio,
            string certificadoHuella, DateTimeOffset generationTime,
            DateTimeOffset expirationTime, string token, string sign)
        {
            Version = version;
            Ambiente = ambiente;
            Servicio = servicio;
            CertificadoHuella = certificadoHuella;
            GenerationTime = generationTime;
            ExpirationTime = expirationTime;
            Token = token;
            Sign = sign;
        }

        public int Version { get; private set; }
        public string Ambiente { get; private set; }
        public string Servicio { get; private set; }
        public string CertificadoHuella { get; private set; }
        public DateTimeOffset GenerationTime { get; private set; }
        public DateTimeOffset ExpirationTime { get; private set; }
        public string Token { get; private set; }
        public string Sign { get; private set; }
    }

    internal enum WsaaTicketCacheVigencia
    {
        Vigente,
        Expirado,
        MargenPreventivo,
        ContextoIncorrecto,
        Invalido
    }
}
