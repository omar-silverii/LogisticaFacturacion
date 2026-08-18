using System;
using System.Globalization;
using System.IO;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class EvidenciaDocumentalH26C4
    {
        public string RutaQr { get; internal set; }
        public string RutaPdf { get; internal set; }
        public string RutaQrRelativa { get; internal set; }
        public string RutaPdfRelativa { get; internal set; }
        public string HashQr { get; internal set; }
        public string HashPdf { get; internal set; }
    }

    internal static class CierreDocumentalH26C4
    {
        public static EvidenciaDocumentalH26C4 ValidarPreCommit(ComprobanteConsultado fiscal,
            OperacionEmisionPiloto operacion, long cuitEmisor, FacturaPdfData datosEmisor)
        {
            RutasDocumentalesH26C3 rutas = GeneracionDocumentalH26C3.ResolverRutas(fiscal.Fecha,
                fiscal.PuntoVenta, fiscal.TipoComprobante, fiscal.CbteDesde);
            if (!File.Exists(rutas.RutaQr) || !File.Exists(rutas.RutaPdf))
                throw new InvalidOperationException("Falta evidencia documental generada por H2.6C3.");
            var qr = new ArcaQrData { FechaComprobante=fiscal.Fecha, CuitEmisor=cuitEmisor,
                PuntoVenta=fiscal.PuntoVenta, TipoComprobante=fiscal.TipoComprobante,
                NumeroComprobante=fiscal.CbteDesde, Importe=fiscal.ImporteTotal, Moneda=fiscal.Moneda,
                Cotizacion=fiscal.Cotizacion, TipoDocumentoReceptor=fiscal.DocTipo,
                NumeroDocumentoReceptor=fiscal.DocNro, EmisionTipo=fiscal.EmisionTipo,
                CodigoAutorizacion=fiscal.CodigoAutorizacion };
            ArcaQrGenerator.ValidarExistente(qr, rutas.RutaQr);
            GeneracionDocumentalH26C3.CompletarPdf(datosEmisor, fiscal, operacion, cuitEmisor, rutas.RutaQr);
            FacturaPdfGenerator.ValidarDocumentoExistente(datosEmisor, rutas.RutaPdf);
            return new EvidenciaDocumentalH26C4 { RutaQr=rutas.RutaQr, RutaPdf=rutas.RutaPdf,
                RutaQrRelativa=rutas.RutaQrRelativa, RutaPdfRelativa=rutas.RutaPdfRelativa,
                HashQr=GeneracionDocumentalH26C3.CalcularHash(rutas.RutaQr),
                HashPdf=GeneracionDocumentalH26C3.CalcularHash(rutas.RutaPdf) };
        }

        public static EvidenciaDocumentalH26C4 ValidarPersistida(OperacionEmisionStore store,
            OperacionEmisionPiloto operacion)
        {
            store.ValidarParaPersistencia(operacion);
            if (operacion.Version!=2 || operacion.Estado!="COMPLETADA" ||
                operacion.Ambiente!="HOMOLOGACION" || operacion.PuntoVenta!=4 ||
                operacion.TipoComprobante!=11 || operacion.NumeroComprobante!=2 ||
                operacion.FechaDocumentacion==default(DateTimeOffset))
                throw new InvalidOperationException("La operación completada no satisface el contrato H2.6C4.");
            string raiz=Path.GetFullPath(ConfiguracionSistema.Actual.RutaDocumentosFacturas);
            string qr=GeneracionDocumentalH26C3.ResolverDentroDeRaiz(raiz,operacion.RutaQrRelativa);
            string pdf=GeneracionDocumentalH26C3.ResolverDentroDeRaiz(raiz,operacion.RutaPdfRelativa);
            if(!File.Exists(qr)||!File.Exists(pdf))
                throw new InvalidOperationException("La evidencia documental persistida no existe físicamente.");
            FacturaPdfGenerator.ValidarEstructuraDocumento(pdf);
            string hashQr=GeneracionDocumentalH26C3.CalcularHash(qr);
            string hashPdf=GeneracionDocumentalH26C3.CalcularHash(pdf);
            if(hashQr!=operacion.HashQrSha256||hashPdf!=operacion.HashPdfSha256)
                throw new InvalidOperationException("Los hashes físicos no coinciden con la evidencia durable.");
            return new EvidenciaDocumentalH26C4{RutaQr=qr,RutaPdf=pdf,
                RutaQrRelativa=operacion.RutaQrRelativa,RutaPdfRelativa=operacion.RutaPdfRelativa,
                HashQr=hashQr,HashPdf=hashPdf};
        }

        public static OperacionEmisionPiloto CrearV2(OperacionEmisionPiloto v1,
            EvidenciaDocumentalH26C4 evidencia, DateTimeOffset ahora)
        {
            if(v1==null||evidencia==null)throw new ArgumentNullException("Datos de cierre");
            return new OperacionEmisionPiloto { Version=2,IdOperacion=v1.IdOperacion,
                IdSolicitud=v1.IdSolicitud,Origen=v1.Origen,ReferenciaOrigen=v1.ReferenciaOrigen,
                Ambiente=v1.Ambiente,Estado="COMPLETADA",FechaCreacion=v1.FechaCreacion,
                FechaActualizacion=ahora,FechaDecision=v1.FechaDecision,DecididoPor=v1.DecididoPor,
                PuntoVenta=v1.PuntoVenta,TipoComprobante=v1.TipoComprobante,Concepto=v1.Concepto,
                DocTipo=v1.DocTipo,DocNro=v1.DocNro,CondicionIvaReceptorId=v1.CondicionIvaReceptorId,
                NumeroComprobante=v1.NumeroComprobante,Fecha=v1.Fecha,
                FechaServicioDesde=v1.FechaServicioDesde,FechaServicioHasta=v1.FechaServicioHasta,
                FechaVencimientoPago=v1.FechaVencimientoPago,ImporteTotal=v1.ImporteTotal,
                ImporteNoGravado=v1.ImporteNoGravado,ImporteNeto=v1.ImporteNeto,
                ImporteExento=v1.ImporteExento,ImporteTributos=v1.ImporteTributos,
                ImporteIva=v1.ImporteIva,Moneda=v1.Moneda,Cotizacion=v1.Cotizacion,
                Cantidad=v1.Cantidad,Unidad=v1.Unidad,Descripcion=v1.Descripcion,
                CondicionVenta=v1.CondicionVenta,ResultadoArca=v1.ResultadoArca,
                CodigoAutorizacion=v1.CodigoAutorizacion,
                VencimientoAutorizacion=v1.VencimientoAutorizacion,FechaProceso=v1.FechaProceso,
                Diagnostico=v1.Diagnostico,FechaDocumentacion=ahora,
                RutaQrRelativa=evidencia.RutaQrRelativa,HashQrSha256=evidencia.HashQr,
                RutaPdfRelativa=evidencia.RutaPdfRelativa,HashPdfSha256=evidencia.HashPdf };
        }

        public static bool HistoricosIguales(OperacionEmisionPiloto a, OperacionEmisionPiloto b)
        {
            if(a==null||b==null)return false;
            OperacionEmisionPiloto copia=CrearV2(a,new EvidenciaDocumentalH26C4{
                RutaQrRelativa=b.RutaQrRelativa,HashQr=b.HashQrSha256,
                RutaPdfRelativa=b.RutaPdfRelativa,HashPdf=b.HashPdfSha256},b.FechaDocumentacion);
            copia.FechaActualizacion=b.FechaActualizacion;
            return VerificacionFiscalH26C2.SnapshotCompletoIgual(copia,b);
        }
    }
}
