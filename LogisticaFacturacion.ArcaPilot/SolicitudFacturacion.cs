using System;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class ReceptorFacturacion
    {
        public ReceptorFacturacion(int tipoDocumento, long numeroDocumento, int condicionIvaId,
            string descripcionCondicionIva, string nombre)
        {
            descripcionCondicionIva = TextoFacturacionNormalizer.Normalizar("DescripcionCondicionIva", descripcionCondicionIva);
            nombre = TextoFacturacionNormalizer.Normalizar("NombreReceptor", nombre);
            TipoDocumento = tipoDocumento; NumeroDocumento = numeroDocumento;
            CondicionIvaId = condicionIvaId; DescripcionCondicionIva = descripcionCondicionIva;
            Nombre = nombre;
        }
        public int TipoDocumento { get; private set; }
        public long NumeroDocumento { get; private set; }
        public int CondicionIvaId { get; private set; }
        public string DescripcionCondicionIva { get; private set; }
        public string Nombre { get; private set; }
    }

    internal sealed class SolicitudFacturacion
    {
        public SolicitudFacturacion(Guid idSolicitud, DateTime fechaRecepcion, string origen,
            string referenciaOrigen, string remitente, ReceptorFacturacion receptor,
            decimal importeTotal, string descripcion, string condicionVenta)
        {
            origen = TextoFacturacionNormalizer.Normalizar("Origen", origen);
            referenciaOrigen = TextoFacturacionNormalizer.Normalizar("ReferenciaOrigen", referenciaOrigen);
            remitente = TextoFacturacionNormalizer.Normalizar("Remitente", remitente);
            descripcion = TextoFacturacionNormalizer.Normalizar("Descripcion", descripcion);
            condicionVenta = TextoFacturacionNormalizer.Normalizar("CondicionVenta", condicionVenta);
            IdSolicitud = idSolicitud; FechaRecepcion = fechaRecepcion; Origen = origen;
            ReferenciaOrigen = referenciaOrigen; Remitente = remitente; Receptor = receptor;
            ImporteTotal = importeTotal; Descripcion = descripcion;
            CondicionVenta = condicionVenta;
        }
        public Guid IdSolicitud { get; private set; }
        public DateTime FechaRecepcion { get; private set; }
        public string Origen { get; private set; }
        public string ReferenciaOrigen { get; private set; }
        public string Remitente { get; private set; }
        public ReceptorFacturacion Receptor { get; private set; }
        public decimal ImporteTotal { get; private set; }
        public string Descripcion { get; private set; }
        public string CondicionVenta { get; private set; }
    }
}
