using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;

namespace LogisticaFacturacion.ArcaPilot
{
    internal class Program
    {
        private const string Servicio = "wsfe";
        private const string Sha1Oid = "1.3.14.3.2.26";
        private const string RsaOid = "1.2.840.113549.1.1.1";
        private const string ResultadoAprobado = "RESULTADO H1.3: APROBADO";
        private const string ResultadoFalla = "RESULTADO H1.3: FALLA";
        private const string ResultadoH14Aprobado = "RESULTADO H1.4: APROBADO";
        private const string ResultadoH14Falla = "RESULTADO H1.4: FALLA";
        private const string ResultadoH15Aprobado = "RESULTADO H1.5: APROBADO";
        private const string ResultadoH15SinPuntos = "RESULTADO H1.5: SIN PUNTOS DE VENTA";
        private const string ResultadoH15Falla = "RESULTADO H1.5: FALLA";
        private const string ResultadoH15bAprobado = "RESULTADO H1.5b: APROBADO";
        private const string ResultadoH15bFalla = "RESULTADO H1.5b: FALLA";
        private const int PuntoVentaH16 = 4;
        private const int TipoComprobanteH16 = 11;
        private const string ResultadoH16Aprobado = "RESULTADO H1.6: APROBADO";
        private const string ResultadoH16Falla = "RESULTADO H1.6: FALLA";
        private const int PuntoVentaH17 = 4;
        private const int TipoComprobanteH17 = 11;
        private const int CondicionIvaReceptorH17 = 5;
        private const string ResultadoH17Aprobado = "RESULTADO H1.7: APROBADO";
        private const string ResultadoH17Rechazado = "RESULTADO H1.7: RECHAZADO";
        private const string ResultadoH17Indeterminado = "RESULTADO H1.7: INDETERMINADO";
        private const string ResultadoH17Falla = "RESULTADO H1.7: FALLA";
        private const int PuntoVentaH18 = 4;
        private const int TipoComprobanteH18 = 11;
        private const long NumeroComprobanteH18 = 1;
        private const string ResultadoH18Aprobado = "RESULTADO H1.8: APROBADO";
        private const string ResultadoH18Falla = "RESULTADO H1.8: FALLA";
        private const int PuntoVentaH19A = 4;
        private const int TipoComprobanteH19A = 11;
        private const long NumeroComprobanteH19A = 1;
        private const string ResultadoH19AAprobado = "RESULTADO H1.9A: APROBADO";
        private const string ResultadoH19AFalla = "RESULTADO H1.9A: FALLA";
        private const int PuntoVentaH19B = 4;
        private const int TipoComprobanteH19B = 11;
        private const long NumeroComprobanteH19B = 1;
        private const string ResultadoH19BAprobado = "RESULTADO H1.9B: APROBADO";
        private const string ResultadoH19BFalla = "RESULTADO H1.9B: FALLA";
        private const string ResultadoH21Aprobado = "RESULTADO H2.1: APROBADO";
        private const string ResultadoH21Falla = "RESULTADO H2.1: FALLA";
        private const string ResultadoH22Aprobado = "RESULTADO H2.2: APROBADO";
        private const string ResultadoH22Falla = "RESULTADO H2.2: FALLA";
        private const string ResultadoH23Aprobado = "RESULTADO H2.3: APROBADO";
        private const string ResultadoH23Falla = "RESULTADO H2.3: FALLA";
        private const string ResultadoH24AAprobado = "RESULTADO H2.4A: APROBADO";
        private const string ResultadoH24AFalla = "RESULTADO H2.4A: FALLA";
        private const string ResultadoH24BAprobado = "RESULTADO H2.4B: APROBADO";
        private const string ResultadoH24BFalla = "RESULTADO H2.4B: FALLA";
        private const string ResultadoH24BBloqueado = "RESULTADO H2.4B: BLOQUEADO POR TA PREVIO";
        private const long NumeroComprobanteSimuladoH25 = 99999999L;
        private const string ResultadoH25Aprobado = "RESULTADO H2.5: APROBADO";
        private const string ResultadoH25Falla = "RESULTADO H2.5: FALLA";
        private const string ResultadoH26AAprobado = "RESULTADO H2.6A: APROBADO";
        private const string ResultadoH26AFalla = "RESULTADO H2.6A: FALLA";
        private const string ResultadoH26ABloqueado = "RESULTADO H2.6A: BLOQUEADO POR TA PREVIO";
        private const string ResultadoH26BAprobado = "RESULTADO H2.6B: APROBADO";
        private const string ResultadoH26BFalla = "RESULTADO H2.6B: FALLA";
        private const string ResultadoH26BIndeterminado = "RESULTADO H2.6B: INDETERMINADO";
        private const string ResultadoH26C2Aprobado = "RESULTADO H2.6C2: APROBADO";
        private const string ResultadoH26C2Falla = "RESULTADO H2.6C2: FALLA";
        private const string ResultadoH26C3Aprobado = "RESULTADO H2.6C3: APROBADO";
        private const string ResultadoH26C3Falla = "RESULTADO H2.6C3: FALLA";
        private const string ResultadoH26C4Aprobado = "RESULTADO H2.6C4: APROBADO";
        private const string ResultadoH26C4Reinicio = "RESULTADO H2.6C4: APROBADO POR REINICIO";
        private const string ResultadoH26C4Falla = "RESULTADO H2.6C4: FALLA";

        private static int Main(string[] args)
        {
            try
            {
                try{ConfigurarConsolaUnicode();}
                catch(Exception ex) when(ex is IOException||ex is ArgumentException||ex is SecurityException)
                {Console.WriteLine("ERROR: No se pudo configurar la consola Unicode de forma segura.");Console.WriteLine("ARCA: NO INVOCADA");return 1;}
                try
                {
                    ConfiguracionAplicacion configuracion = ConfiguracionIni.CargarDesdeDirectorioAplicacion();
                    ConfiguracionSistema.Inicializar(configuracion);
                    Logs.Inicializar(configuracion);
                    Logs.LogProc("Configuración cargada y logging inicializado. Ambiente: HOMOLOGACION.");
                }
                catch (Exception)
                {
                    Console.WriteLine("ERROR: No se pudo inicializar la configuración o el logging.");
                    Console.WriteLine("ARCA: NO INVOCADA");
                    return 1;
                }
                Logs.LogProc("Inicio del programa. Hito activo: H2.6C4.");
                try { new MigradorPersistenciaLegacy().Preparar(); }
                catch (Exception ex)
                {
                    IntentarLogError("La persistencia configurada no pudo prepararse [" + ex.GetType().Name + "].");
                    Console.WriteLine("PERSISTENCIA: BLOQUEADA");
                    Console.WriteLine("ARCA: NO INVOCADA");
                    return 1;
                }
                int resultado = EjecutarH26C4();
                Logs.LogProc("Fin del programa. Código de salida: " +
                    resultado.ToString(CultureInfo.InvariantCulture) + ".");
                return resultado;
            }
            catch (WsaaSoapFaultException ex) when (EsAlreadyAuthenticated(ex))
            {
                Console.WriteLine();
                Console.WriteLine("WSAA: YA EXISTE UN TA VÁLIDO");
                Console.WriteLine("TA LOCAL REUTILIZABLE: NO DISPONIBLE");
                Console.WriteLine("ACCIÓN: NO REINTENTAR AUTOMÁTICAMENTE");
                return InformarFallaH26C4("WSAA informó un TA previo sin credenciales locales reutilizables.");
            }
            catch (WsaaTicketCacheValidationException)
            {
                IntentarLogError("H2.6C4 bloqueado: el TA obtenido no pudo validarse en el caché.");
                Console.WriteLine();
                Console.WriteLine("TA OBTENIDO PERO CACHE NO VALIDADO");
                Console.WriteLine("NO REINTENTAR LOGINCMS AUTOMÁTICAMENTE");
                return InformarFallaH26C4("El TA obtenido no pudo validarse en el caché.");
            }
            catch (WsaaSoapFaultException ex)
            {
                string categoria = EsErrorDeCertificadoOAutorizacion(ex)
                    ? "Error de certificado/autorización WSAA"
                    : "Error SOAP WSAA";

                return InformarFallaH26C4(string.Format(
                    "{0} [{1}]: {2}",
                    categoria,
                    SanitizarMensaje(ex.Codigo),
                    SanitizarMensaje(ex.Message)));
            }
            catch (WsaaTransportException ex)
            {
                string categoria = ex.EsTls ? "Error de transporte/TLS WSAA" : "Error de transporte WSAA";
                return InformarFallaH26C4(string.Format("{0}: {1}", categoria, ex.Message));
            }
            catch (WsaaInvalidResponseException ex)
            {
                return InformarFallaH26C4(string.Format("Respuesta inválida de WSAA: {0}", ex.Message));
            }
            catch (Wsfev1SoapFaultException ex)
            {
                return InformarFallaH26C4(string.Format(
                    "Error SOAP WSFEv1 [{0}]: {1}",
                    SanitizarMensaje(ex.Codigo),
                    SanitizarMensaje(ex.Message)));
            }
            catch (Wsfev1TransportException ex)
            {
                string categoria = ex.EsTls ? "Error de transporte/TLS WSFEv1" : "Error de transporte WSFEv1";
                return InformarFallaH26C4(string.Format("{0}: {1}", categoria, ex.Message));
            }
            catch (Wsfev1InvalidResponseException ex)
            {
                return InformarFallaH26C4(string.Format("Respuesta inválida de WSFEv1: {0}", ex.Message));
            }
            catch (CryptographicException)
            {
                return InformarFallaH26C4("No se pudo abrir el certificado o procesar la protección criptográfica.");
            }
            catch (UnauthorizedAccessException)
            {
                return InformarFallaH26C4("No se tienen permisos para acceder a uno de los archivos requeridos.");
            }
            catch (IOException)
            {
                return InformarFallaH26C4("Ocurrió un error de entrada/salida durante H2.6C4.");
            }
            catch (InvalidOperationException ex)
            {
                return InformarFallaH26C4(ex.Message);
            }
            catch (Exception ex)
            {
                return InformarFallaH26C4("Error técnico previo a completar H2.6C4 [" +
                    ex.GetType().Name + "]: " + SanitizarMensaje(ex.Message));
            }
        }

        private static void ConfigurarConsolaUnicode()
        {
            Console.InputEncoding=new UTF8Encoding(false,true);
            Console.OutputEncoding=new UTF8Encoding(false,true);
        }

        private static int EjecutarH26C4()
        {
            Logs.LogProc("Inicio H2.6C4. Cierre durable documental V1 a V2.");
            Console.WriteLine("Hito: H2.6C4 - Cierre durable documental");
            Console.WriteLine("Ambiente: HOMOLOGACION");
            var store=new OperacionEmisionStore(RutasPersistenciaAplicacion.CarpetaEmisionesPiloto);
            OperacionEmisionStoreInspection inspeccion=store.Inspeccionar();
            if(inspeccion.HayCorruptos)return InformarFallaH26C4("Existe un registro durable corrupto o no resoluble.");
            var candidatas=new System.Collections.Generic.List<OperacionEmisionPiloto>();
            foreach(OperacionEmisionPiloto o in inspeccion.Operaciones)
                if(o.Ambiente=="HOMOLOGACION"&&(o.Estado=="AUTORIZADA_PENDIENTE_DOCUMENTO"||o.Estado=="COMPLETADA"))candidatas.Add(o);
            if(candidatas.Count!=1)return InformarFallaH26C4(candidatas.Count==0?
                "No existe una operación apta para cierre documental.":"Existe más de una operación candidata; la selección es ambigua.");
            OperacionEmisionPiloto operacion=candidatas[0];
            if(operacion.PuntoVenta!=4||operacion.TipoComprobante!=11||operacion.NumeroComprobante!=2)
                return InformarFallaH26C4("La operación no corresponde a PV 4 / Tipo 11 / Número 2.");
            Logs.LogProc(string.Format(CultureInfo.InvariantCulture,
                "H2.6C4 operación detectada. IdOperacion: {0}; Version: {1}; Estado: {2}.",
                operacion.IdOperacion,operacion.Version,operacion.Estado));

            if(operacion.Version==2&&operacion.Estado=="COMPLETADA")
                return AprobarReinicioH26C4(store,operacion);
            string[] preflight=VerificacionFiscalH26C2.ValidarSnapshot(operacion);
            if(preflight.Length!=0)return InformarDiferenciasH26C4("Preflight V1",preflight);
            Console.WriteLine("OPERACIÓN V1: DETECTADA");
            Console.WriteLine("PREFLIGHT DURABLE: APROBADO");
            Logs.LogProc("H2.6C4 preflight V1: APROBADO.");

            Console.Write("Ruta del archivo PFX: ");
            string ruta=(ConsolaUnicodeReader.LeerLinea()??string.Empty).Trim().Trim('"');
            if(!File.Exists(ruta))return InformarFallaH26C4("El archivo PFX indicado no existe.");
            Console.Write("Contraseña del PFX: ");
            using(SecureString clave=LeerContraseña())
            using(var certificado=new X509Certificate2(ruta,clave,X509KeyStorageFlags.EphemeralKeySet))
            {
                ValidarCertificado(certificado);long cuit=ObtenerCuitDesdeCertificado(certificado);
                WsaaTicketAcquireResult ta=ObtenerTaH26B(certificado);
                var wsfe=new Wsfev1HomologacionClient();
                ComprobanteConsultaResult consulta=wsfe.FeCompConsultar(ta.Ticket.Token,ta.Ticket.Sign,cuit,
                    operacion.TipoComprobante,operacion.NumeroComprobante,operacion.PuntoVenta);
                Console.WriteLine("FECompConsultar: INVOCADO UNA VEZ");
                Logs.LogProc("H2.6C4 FECompConsultar: una invocación completada.");
                string[] diferencias=VerificacionFiscalH26C2.Comparar(consulta,operacion);
                if(diferencias.Length!=0)return InformarDiferenciasH26C4("Verificación fiscal final",diferencias);
                Console.WriteLine("VERIFICACIÓN FISCAL FINAL: APROBADA");

                string razonSocial=LeerTextoPiloto("Razón social del emisor de homologación: ",2,150,false);
                string domicilio=LeerTextoPiloto("Domicilio comercial del emisor de homologación: ",2,200,false);
                string ingresosBrutos=LeerTextoPiloto("Ingresos Brutos / Convenio Multilateral / condición: ",1,120,false);
                DateTime inicioActividades=LeerFechaPiloto("Fecha de inicio de actividades (dd/MM/yyyy): ");
                var datosPdf=new FacturaPdfData{RazonSocial=razonSocial,DomicilioComercial=domicilio,
                    IngresosBrutos=ingresosBrutos,FechaInicioActividades=inicioActividades};
                EvidenciaDocumentalH26C4 evidencia=CierreDocumentalH26C4.ValidarPreCommit(
                    consulta.Comprobante,operacion,cuit,datosPdf);
                Console.WriteLine("QR EXISTENTE: VALIDADO");Console.WriteLine("PDF EXISTENTE: VALIDADO");
                Console.WriteLine("HASH QR SHA-256: VALIDADO");Console.WriteLine("HASH PDF SHA-256: VALIDADO");
                Logs.LogProc("H2.6C4 evidencia pre-commit y hashes: VALIDADOS.");

                string nombre="Local\\LogisticaFacturacion.ArcaPilot.HOMOLOGACION.CierreDocumental."+
                    operacion.IdOperacion.ToString("N");
                using(var mutex=new Mutex(false,nombre))
                {bool adquirido=false;try{try{adquirido=mutex.WaitOne(TimeSpan.Zero);}catch(AbandonedMutexException){adquirido=true;}
                    if(!adquirido)return InformarFallaH26C4("Otro proceso está cerrando la misma operación.");
                    OperacionEmisionPiloto actual;
                    if(!store.IntentarLeer(operacion.IdOperacion,out actual))
                        return InformarFallaH26C4("No se pudo releer la operación inmediatamente antes del commit.");
                    if(actual.Version==2&&actual.Estado=="COMPLETADA")return AprobarReinicioH26C4(store,actual);
                    if(!VerificacionFiscalH26C2.SnapshotCompletoIgual(operacion,actual))
                        return InformarFallaH26C4("El snapshot V1 cambió antes del commit.");
                    EvidenciaDocumentalH26C4 evidenciaFinal=CierreDocumentalH26C4.ValidarPreCommit(
                        consulta.Comprobante,actual,cuit,datosPdf);
                    if(evidencia.HashQr!=evidenciaFinal.HashQr||evidencia.HashPdf!=evidenciaFinal.HashPdf)
                        return InformarFallaH26C4("La evidencia documental cambió antes del commit.");
                    DateTimeOffset ahora=DateTimeOffset.Now;
                    OperacionEmisionPiloto candidato=CierreDocumentalH26C4.CrearV2(actual,evidenciaFinal,ahora);
                    if(candidato.IdOperacion!=actual.IdOperacion||!CierreDocumentalH26C4.HistoricosIguales(actual,candidato))
                        return InformarFallaH26C4("El candidato V2 alteró campos históricos.");
                    store.ValidarParaPersistencia(candidato);
                    Console.WriteLine("TRANSICIÓN: V1 -> V2");
                    store.Guardar(candidato);
                    Console.WriteLine("STORE: GUARDADO UNA VEZ");
                    OperacionEmisionPiloto releida;
                    if(!store.IntentarLeer(candidato.IdOperacion,out releida)||
                        !VerificacionFiscalH26C2.SnapshotCompletoIgual(candidato,releida))
                        return InformarFallaH26C4("La relectura V2 no coincide exactamente con el commit.");
                    CierreDocumentalH26C4.ValidarPersistida(store,releida);
                    Console.WriteLine("RELECTURA V2: APROBADA");
                    Console.WriteLine("EVIDENCIA POST-COMMIT: ÍNTEGRA");
                    Console.WriteLine("VERSION: 2");Console.WriteLine("ESTADO: COMPLETADA");
                    Console.WriteLine("FECAESolicitar: NO INVOCADO");Console.WriteLine(ResultadoH26C4Aprobado);
                    Logs.LogProc("Fin H2.6C4: V2 COMPLETADA y evidencia post-commit íntegra.");return 0;
                }finally{if(adquirido)mutex.ReleaseMutex();}}
            }
        }

        private static int AprobarReinicioH26C4(OperacionEmisionStore store,OperacionEmisionPiloto operacion)
        {
            CierreDocumentalH26C4.ValidarPersistida(store,operacion);
            Console.WriteLine("OPERACIÓN: YA COMPLETADA");Console.WriteLine("VERSION: 2");
            Console.WriteLine("ESTADO: COMPLETADA");Console.WriteLine("QR: ÍNTEGRO");
            Console.WriteLine("PDF: ÍNTEGRO");Console.WriteLine("HASHES: COINCIDEN");
            Console.WriteLine("EVIDENCIA DOCUMENTAL: ÍNTEGRA");Console.WriteLine("STORE: NO MODIFICADO");
            Console.WriteLine("ARCA: NO INVOCADA");Console.WriteLine(ResultadoH26C4Reinicio);
            Logs.LogProc("H2.6C4 reinicio: operación V2 y evidencia documental íntegras; ARCA no invocada.");return 0;
        }

        private static int InformarDiferenciasH26C4(string etapa,string[] diferencias)
        {string campos=diferencias==null||diferencias.Length==0?"No determinada":string.Join(", ",diferencias);
            IntentarLogError("H2.6C4 "+etapa+" bloqueada. Diferencias: "+campos+".");
            Console.WriteLine("DIFERENCIAS: {0}",campos);return InformarFallaH26C4(etapa+" no superada.");}

        private static int EjecutarH26C3()
        {
            Logs.LogProc("Inicio H2.6C3. Ambiente: HOMOLOGACION. Verificación fiscal y generación documental segura.");
            Console.WriteLine("Hito: H2.6C3 - Generación documental segura QR + PDF + hashes");
            Console.WriteLine("Ambiente: HOMOLOGACION");
            var store = new OperacionEmisionStore(RutasPersistenciaAplicacion.CarpetaEmisionesPiloto);
            OperacionEmisionStoreInspection inspeccion = store.Inspeccionar();
            if (inspeccion.HayCorruptos)
                return InformarFallaH26C3("Existe un registro durable corrupto o no resoluble.");

            var pendientes = new System.Collections.Generic.List<OperacionEmisionPiloto>();
            foreach (OperacionEmisionPiloto candidata in inspeccion.Operaciones)
                if (candidata.Ambiente == "HOMOLOGACION" &&
                    candidata.Estado == "AUTORIZADA_PENDIENTE_DOCUMENTO") pendientes.Add(candidata);
            if (pendientes.Count != 1)
                return InformarFallaH26C3(pendientes.Count == 0
                    ? "No existe una operación pendiente de documentación."
                    : "Existe más de una operación pendiente de documentación; la selección es ambigua.");
            OperacionEmisionPiloto operacion = pendientes[0];
            if (operacion.PuntoVenta != 4 || operacion.TipoComprobante != 11 || operacion.NumeroComprobante != 2)
            {
                Console.WriteLine("ARCA: NO INVOCADA");
                return InformarFallaH26C3("La operación durable no corresponde a PV 4 / Tipo 11 / Número 2.");
            }
            Logs.LogProc(string.Format(CultureInfo.InvariantCulture,
                "H2.6C3 operación detectada. IdOperacion: {0}; PV: {1}; Tipo: {2}; Número: {3}.",
                operacion.IdOperacion, operacion.PuntoVenta, operacion.TipoComprobante, operacion.NumeroComprobante));
            string[] preflight = VerificacionFiscalH26C2.ValidarSnapshot(operacion);
            if (preflight.Length != 0) return InformarDiferenciasH26C3("Preflight durable", preflight);
            Console.WriteLine("OPERACIÓN DURABLE: DETECTADA");
            Console.WriteLine("PREFLIGHT DURABLE: APROBADO");
            Logs.LogProc("H2.6C3 preflight durable: APROBADO.");

            Console.Write("Ruta del archivo PFX: ");
            string ruta = (ConsolaUnicodeReader.LeerLinea() ?? string.Empty).Trim().Trim('"');
            if (!File.Exists(ruta)) return InformarFallaH26C3("El archivo PFX indicado no existe.");
            Console.Write("Contraseña del PFX: ");
            using (SecureString clave = LeerContraseña())
            using (var certificado = new X509Certificate2(ruta, clave, X509KeyStorageFlags.EphemeralKeySet))
            {
                ValidarCertificado(certificado);
                long cuit = ObtenerCuitDesdeCertificado(certificado);
                WsaaTicketAcquireResult ta = ObtenerTaH26B(certificado);
                Logs.LogProc("H2.6C3 inicio FECompConsultar para verificación fiscal previa.");
                var wsfe = new Wsfev1HomologacionClient();
                ComprobanteConsultaResult consulta = wsfe.FeCompConsultar(ta.Ticket.Token, ta.Ticket.Sign,
                    cuit, operacion.TipoComprobante, operacion.NumeroComprobante, operacion.PuntoVenta);
                Console.WriteLine("FECompConsultar: INVOCADO UNA VEZ");
                Logs.LogProc("H2.6C3 FECompConsultar: una invocación completada.");
                string[] diferencias = VerificacionFiscalH26C2.Comparar(consulta, operacion);
                if (diferencias.Length != 0) return InformarDiferenciasH26C3("Comparación fiscal", diferencias);
                Console.WriteLine("VERIFICACIÓN FISCAL PREVIA: APROBADA");
                Logs.LogProc("H2.6C3 verificación fiscal previa: APROBADA.");

                string razonSocial = LeerTextoPiloto("Razón social del emisor de homologación: ", 2, 150, false);
                string domicilio = LeerTextoPiloto("Domicilio comercial del emisor de homologación: ", 2, 200, false);
                string ingresosBrutos = LeerTextoPiloto(
                    "Ingresos Brutos / Convenio Multilateral / condición: ", 1, 120, false);
                DateTime inicioActividades = LeerFechaPiloto("Fecha de inicio de actividades (dd/MM/yyyy): ");
                var datosPdf = new FacturaPdfData { RazonSocial=razonSocial,
                    DomicilioComercial=domicilio, IngresosBrutos=ingresosBrutos,
                    FechaInicioActividades=inicioActividades };
                GeneracionDocumentalH26C3Result documentos = GeneracionDocumentalH26C3.Generar(
                    consulta.Comprobante, operacion, cuit, datosPdf, delegate(string mensaje)
                    { Console.WriteLine(mensaje); Logs.LogProc("H2.6C3 " + mensaje + "."); });
                if (documentos.HashQr.Length != 64 || documentos.HashPdf.Length != 64)
                    return InformarFallaH26C3("Los hashes documentales no poseen formato canónico.");
                Console.WriteLine("HASH QR SHA-256: VALIDADO");
                Console.WriteLine("HASH PDF SHA-256: VALIDADO");
                Logs.LogProc("H2.6C3 hashes SHA-256 de QR y PDF: VALIDADOS.");

                OperacionEmisionPiloto releida;
                if (!store.IntentarLeer(operacion.IdOperacion, out releida) ||
                    !VerificacionFiscalH26C2.SnapshotCompletoIgual(operacion, releida))
                    return InformarFallaH26C3("La relectura final del store no coincide con el snapshot inicial.");
                Console.WriteLine("DOCUMENTOS: LISTOS PARA PERSISTENCIA");
                Console.WriteLine("STORE: NO MODIFICADO");
                Console.WriteLine("VERSION: {0}", releida.Version);
                Console.WriteLine("ESTADO: {0}", releida.Estado);
                Console.WriteLine("FECAESolicitar: NO INVOCADO");
                Console.WriteLine(ResultadoH26C3Aprobado);
                Logs.LogProc("Fin H2.6C3: documentos listos; store no modificado; FECAESolicitar no invocado.");
                return 0;
            }
        }

        private static int InformarDiferenciasH26C3(string etapa, string[] diferencias)
        {
            string campos=diferencias==null||diferencias.Length==0?"No determinada":string.Join(", ",diferencias);
            IntentarLogError("H2.6C3 " + etapa + " bloqueada. Diferencias: " + campos + ".");
            Console.WriteLine("DIFERENCIAS: {0}", campos);
            return InformarFallaH26C3(etapa + " no superada.");
        }

        private static int EjecutarH26C2()
        {
            Logs.LogProc("Inicio H2.6C2. Ambiente: HOMOLOGACION. Modo: verificación fiscal de sólo lectura.");
            Console.WriteLine("Hito: H2.6C2 - Verificación fiscal documental mediante FECompConsultar");
            Console.WriteLine("Ambiente: HOMOLOGACION");
            Console.WriteLine("Modo: ARCA SOLO LECTURA");

            var store = new OperacionEmisionStore(RutasPersistenciaAplicacion.CarpetaEmisionesPiloto);
            OperacionEmisionStoreInspection inspeccion = store.Inspeccionar();
            if (inspeccion.HayCorruptos)
                return InformarFallaH26C2("Existe un registro durable corrupto o no resoluble.");

            var pendientes = new System.Collections.Generic.List<OperacionEmisionPiloto>();
            foreach (OperacionEmisionPiloto candidata in inspeccion.Operaciones)
                if (candidata.Ambiente == "HOMOLOGACION" &&
                    candidata.Estado == "AUTORIZADA_PENDIENTE_DOCUMENTO") pendientes.Add(candidata);
            if (pendientes.Count != 1)
                return InformarFallaH26C2(pendientes.Count == 0
                    ? "No existe una operación pendiente de documentación."
                    : "Existe más de una operación pendiente de documentación; la selección es ambigua.");

            OperacionEmisionPiloto operacion = pendientes[0];
            if (operacion.PuntoVenta != 4 || operacion.TipoComprobante != 11 ||
                operacion.NumeroComprobante != 2)
            {
                IntentarLogError("H2.6C2 bloqueado: la identidad fiscal de la operación durable no corresponde a la prueba piloto PV 4 / Tipo 11 / Número 2. ARCA: NO INVOCADA.");
                Console.WriteLine("ARCA: NO INVOCADA");
                return InformarFallaH26C2("La operación durable no corresponde a la identidad fiscal esperada para esta prueba piloto.");
            }
            Logs.LogProc(string.Format(CultureInfo.InvariantCulture,
                "H2.6C2 operación detectada. IdOperacion: {0}; PV: {1}; Tipo: {2}; Número: {3}.",
                operacion.IdOperacion, operacion.PuntoVenta, operacion.TipoComprobante,
                operacion.NumeroComprobante));
            string[] preflight = VerificacionFiscalH26C2.ValidarSnapshot(operacion);
            if (preflight.Length != 0)
                return InformarDiferenciasH26C2("Preflight durable", preflight);
            Logs.LogProc("H2.6C2 preflight durable: APROBADO. Snapshot V1 autorizado completo.");
            Console.WriteLine("OPERACIÓN DURABLE: DETECTADA");
            Console.WriteLine("PV: {0}; Tipo: {1}; Número: {2}; Version: {3}; Estado: {4}",
                operacion.PuntoVenta, operacion.TipoComprobante, operacion.NumeroComprobante,
                operacion.Version, operacion.Estado);
            Console.WriteLine("PREFLIGHT DURABLE: APROBADO");

            Console.Write("Ruta del archivo PFX: ");
            string ruta = (ConsolaUnicodeReader.LeerLinea() ?? string.Empty).Trim().Trim('"');
            if (!File.Exists(ruta)) return InformarFallaH26C2("El archivo PFX indicado no existe.");
            Console.Write("Contraseña del PFX: ");
            using (SecureString clave = LeerContraseña())
            using (var certificado = new X509Certificate2(ruta, clave, X509KeyStorageFlags.EphemeralKeySet))
            {
                ValidarCertificado(certificado);
                long cuit = ObtenerCuitDesdeCertificado(certificado);
                WsaaTicketAcquireResult ta = ObtenerTaH26B(certificado);
                Logs.LogProc(string.Format(CultureInfo.InvariantCulture,
                    "H2.6C2 inicio FECompConsultar. PV: {0}; Tipo: {1}; Número: {2}; Origen TA: {3}.",
                    operacion.PuntoVenta, operacion.TipoComprobante, operacion.NumeroComprobante, ta.Origen));
                var wsfe = new Wsfev1HomologacionClient();
                ComprobanteConsultaResult consulta = wsfe.FeCompConsultar(ta.Ticket.Token, ta.Ticket.Sign,
                    cuit, operacion.TipoComprobante, operacion.NumeroComprobante, operacion.PuntoVenta);
                Logs.LogProc("H2.6C2 FECompConsultar: una invocación completada.");
                string[] diferencias = VerificacionFiscalH26C2.Comparar(consulta, operacion);
                if (diferencias.Length != 0)
                    return InformarDiferenciasH26C2("Comparación fiscal", diferencias);

                OperacionEmisionPiloto releida;
                if (!store.IntentarLeer(operacion.IdOperacion, out releida) ||
                    !VerificacionFiscalH26C2.SnapshotCompletoIgual(operacion, releida))
                    return InformarFallaH26C2("La relectura final del store no coincide exactamente con el snapshot inicial.");

                Logs.LogProc("H2.6C2 comparación fiscal: APROBADA. Store releído sin cambios.");
                Logs.LogProc("H2.6C2 documentación habilitada para el siguiente hito. FECAESolicitar: NO INVOCADO; QR: NO GENERADO; PDF: NO GENERADO; STORE: NO MODIFICADO.");
                Console.WriteLine("FECompConsultar: INVOCADO UNA VEZ");
                Console.WriteLine("VERIFICACIÓN FISCAL: APROBADA");
                Console.WriteLine("DOCUMENTACIÓN: HABILITADA PARA EL SIGUIENTE HITO");
                Console.WriteLine("QR: NO GENERADO");
                Console.WriteLine("PDF: NO GENERADO");
                Console.WriteLine("STORE: NO MODIFICADO");
                Console.WriteLine("FECAESolicitar: NO INVOCADO");
                Console.WriteLine(ResultadoH26C2Aprobado);
                return 0;
            }
        }

        private static int InformarDiferenciasH26C2(string etapa, string[] diferencias)
        {
            string campos = diferencias == null || diferencias.Length == 0
                ? "No determinada" : string.Join(", ", diferencias);
            IntentarLogError("H2.6C2 " + etapa + " bloqueada. Diferencias fiscales: " + campos + ".");
            Console.WriteLine("DIFERENCIAS FISCALES: {0}", campos);
            return InformarFallaH26C2(etapa + " no superada.");
        }

        private static int EjecutarH26B()
        {
            Logs.LogProc("Entrada a H2.6B. Ambiente: HOMOLOGACION.");
            Console.WriteLine("Hito: H2.6B - Emisión supervisada durable");
            Console.WriteLine("Ambiente: HOMOLOGACION");
            string carpeta = RutasPersistenciaAplicacion.CarpetaEmisionesPiloto;
            var store = new OperacionEmisionStore(carpeta);
            OperacionEmisionStoreInspection inspeccion = store.Inspeccionar();
            if (inspeccion.HayCorruptos)
            {
                Logs.LogError("H2.6B bloqueado: existe un registro durable corrupto o no resoluble.");
                Console.WriteLine("REGISTRO DE EMISIÓN: CORRUPTO / NO RESOLUBLE");
                Console.WriteLine("NUEVAS EMISIONES: BLOQUEADAS"); return 4;
            }
            OperacionEmisionPiloto[] criticas = CriticasH26B(inspeccion);
            if (criticas.Length > 1) return InformarFallaH26B("Existe más de una operación crítica para el mismo contexto.");
            if (criticas.Length == 1)
            {
                if (criticas[0].Estado == "AUTORIZADA_PENDIENTE_DOCUMENTO")
                {
                    MostrarAutorizadaPendienteH26B(criticas[0]); return 3;
                }
                return EjecutarRecuperacionH26B(criticas[0], store);
            }

            decimal importe = LeerImporteH21();
            string descripcion; string condicion;
            try{descripcion=LeerTextoH21("Descripcion","Descripción del servicio: ",2,300,false);condicion=LeerTextoH21("CondicionVenta","Condición de venta [Contado]: ",1,80,true);}
            catch(TextoFacturacionInvalidoException ex){Console.WriteLine("DATO INVÁLIDO");Console.WriteLine("Campo: {0}",ex.Campo);Console.WriteLine("Carácter no permitido: U+{0:X4}",ex.CodigoUnicode);Console.WriteLine("La solicitud no fue creada.");Console.WriteLine("ARCA: NO INVOCADA");return 1;}
            if (condicion.Length == 0) condicion = "Contado";
            DateTime ahora = DateTime.Now;
            var receptor = new ReceptorFacturacion(99, 0, 5, "Consumidor Final", "A CONSUMIDOR FINAL");
            var solicitud = new SolicitudFacturacion(Guid.NewGuid(), ahora, "CONSOLA_PILOTO",
                "LOCAL-" + ahora.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture) + "-" + Guid.NewGuid().ToString("N").Substring(0,8),
                "piloto-local", receptor, importe, descripcion, condicion);
            BorradorFactura borrador = BorradorFacturaBuilder.Crear(solicitud, ahora);
            ValidarInvariantesH21(solicitud, borrador); MostrarBorradorH22(borrador);
            Console.WriteLine("1 - CONFIRMAR BORRADOR"); Console.WriteLine("2 - RECHAZAR"); Console.WriteLine("3 - CANCELAR SIN DECISIÓN");
            Console.Write("Seleccione: "); string opcion=(ConsolaUnicodeReader.LeerLinea()??"").Trim(); string accion; string motivo="";
            if(opcion=="1")accion="CONFIRMAR";else if(opcion=="2"){accion="RECHAZAR";motivo=LeerTextoH21("MotivoRechazo","Motivo del rechazo: ",2,300,false);}else if(opcion=="3")accion="CANCELAR";else return InformarFallaH26B("Selección inválida.");
            DecisionBorradorFactura decision=new DecisionBorradorService().Decidir(borrador,accion,motivo,DateTime.Now);
            ValidarDecisionH22(borrador,decision); MostrarDecisionH22(borrador,decision);
            if(accion!="CONFIRMAR"){Console.WriteLine("EMISIÓN: BLOQUEADA POR DECISIÓN DE NEGOCIO");Console.WriteLine("FECAESolicitar: NO INVOCADO");Console.WriteLine("RESULTADO H2.6B: APROBADO SIN EMISIÓN");return 0;}
            SolicitudFiscalPreparada preparada=new SolicitudFiscalPreparacionService().Preparar(borrador,decision,DateTime.Now);
            ValidarSolicitudFiscalPreparadaH23(borrador,decision,preparada);
            if(preparada.FechaComprobante.Date!=DateTime.Now.Date)return InformarFallaH26B("La solicitud debe volver a prepararse por cambio de fecha.");

            Console.Write("Ruta del archivo PFX: "); string ruta=(ConsolaUnicodeReader.LeerLinea()??"").Trim().Trim('"');
            if(!File.Exists(ruta))return InformarFallaH26B("El archivo PFX indicado no existe."); Console.Write("Contraseña del PFX: ");
            using(SecureString clave=LeerContraseña()) using(var cert=new X509Certificate2(ruta,clave,X509KeyStorageFlags.EphemeralKeySet))
            {
                ValidarCertificado(cert); long cuit=ObtenerCuitDesdeCertificado(cert); WsaaTicketAcquireResult ta=ObtenerTaH26B(cert);
                string nombre=string.Format(CultureInfo.InvariantCulture,"Local\\LogisticaFacturacion.ArcaPilot.HOMOLOGACION.PV{0:00000}.T{1:000}.Emision",preparada.PuntoVenta,preparada.TipoComprobante);
                using(var mutex=new Mutex(false,nombre)){bool adquirido=false;try{try{adquirido=mutex.WaitOne(TimeSpan.Zero);}catch(AbandonedMutexException){adquirido=true;}
                    if(!adquirido){Console.WriteLine("EMISIÓN: BLOQUEADA POR OTRA INSTANCIA");Console.WriteLine("FECAESolicitar: NO INVOCADO");return 5;}
                    Console.WriteLine("MUTEX EMISIÓN: ADQUIRIDO"); OperacionEmisionStoreInspection segunda=store.Inspeccionar();
                    if(segunda.HayCorruptos)return InformarFallaH26B("REGISTRO DE EMISIÓN CORRUPTO; nuevas emisiones bloqueadas.");
                    OperacionEmisionPiloto[] pendientes=CriticasH26B(segunda); if(pendientes.Length>0){if(pendientes[0].Estado=="AUTORIZADA_PENDIENTE_DOCUMENTO"){MostrarAutorizadaPendienteH26B(pendientes[0]);return 3;}return RecuperarOperacionH26B(pendientes[0],store,cert,cuit,ta,mutexYaAdquirido:true);}
                    var wsfe=new Wsfev1HomologacionClient(); UltimoAutorizadoConsultaResult u=wsfe.FeCompUltimoAutorizado(ta.Ticket.Token,ta.Ticket.Sign,cuit,preparada.PuntoVenta,preparada.TipoComprobante);
                    if(u.Errores.Length>0||!u.NumeroComprobante.HasValue||u.NumeroComprobante.Value<0||!u.PuntoVenta.HasValue||u.PuntoVenta.Value!=preparada.PuntoVenta||!u.TipoComprobante.HasValue||u.TipoComprobante.Value!=preparada.TipoComprobante||u.NumeroComprobante.Value==long.MaxValue)return InformarFallaH26B("FECompUltimoAutorizado devolvió un resultado inválido.");
                    long numero=checked(u.NumeroComprobante.Value+1); FeCaeSolicitud request=new FeCaeSolicitudAdapter().Crear(preparada,numero); ValidarAdaptacion(preparada,request,numero);
                    OperacionEmisionPiloto candidatoPersistencia=CrearOperacionH26B(solicitud,decision,preparada,request);
                    try{store.ValidarParaPersistencia(candidatoPersistencia);}
            catch(TextoFacturacionInvalidoException ex){Console.WriteLine("PERSISTENCIA PREVIA: BLOQUEADA");Console.WriteLine("Campo: {0}",ex.Campo);Console.WriteLine("Carácter inválido: U+{0:X4}",ex.CodigoUnicode);Console.WriteLine("FECAESolicitar: NO INVOCADO");Console.WriteLine(ResultadoH26BFalla);return 1;}
                    MostrarResumenEmisionH26B(preparada,ta.Origen,u.NumeroComprobante.Value,numero); Console.Write("Para continuar escriba exactamente EMITIR: ");
                    if(!string.Equals(ConsolaUnicodeReader.LeerLinea(),"EMITIR",StringComparison.Ordinal)){Console.WriteLine("EMISIÓN CANCELADA POR EL OPERADOR");Console.WriteLine("COMPROBANTE EMITIDO: NO");Console.WriteLine("REGISTRO DE EMISIÓN: NO CREADO");Console.WriteLine("RESULTADO H2.6B: CANCELADO SIN EMISIÓN");return 1;}
                    OperacionEmisionPiloto op=CrearOperacionH26B(solicitud,decision,preparada,request); store.Guardar(op); OperacionEmisionPiloto releida;
                    if(!store.IntentarLeer(op.IdOperacion,out releida)||!CoincideOperacionPersistidaH26B(op,releida,request)){Console.WriteLine("REGISTRO ENVIANDO: VALIDACIÓN FALLIDA");Console.WriteLine("FECAESolicitar: NO INVOCADO");return InformarFallaH26B("El snapshot durable ENVIANDO no coincide con la operación preparada.");}
                    Console.WriteLine("REGISTRO DURABLE: ENVIANDO");
                    try{FeCaeResultado resultado=wsfe.FeCaeSolicitar(ta.Ticket.Token,ta.Ticket.Sign,cuit,request);Console.WriteLine("FECAESolicitar: INVOCADO UNA VEZ");return ProcesarResultadoH26B(resultado,request,op,store);}
                    catch(Exception ex){MarcarIndeterminadaH26B(op,store,ex.Message);return RecuperarOperacionH26B(op,store,cert,cuit,ta,true);}
                }finally{if(adquirido)mutex.ReleaseMutex();}}
            }
        }

        private static WsaaTicketAcquireResult ObtenerTaH26B(X509Certificate2 cert)
        {
            string huella=ObtenerHuellaCertificadoSha256(cert); string ruta=RutasPersistenciaAplicacion.RutaCacheWsaa;
            var wsaa=new WsaaHomologacionClient(); return new WsaaTicketProvider(new WsaaTicketCache(ruta)).Obtener("HOMOLOGACION","wsfe",huella,DateTimeOffset.Now,delegate{DateTimeOffset a=DateTimeOffset.Now;byte[] tra=GenerarXmlTra(ObtenerUniqueId(a),FormatearFecha(a.AddMinutes(-10)),FormatearFecha(a.AddMinutes(10)));string cms=FirmarCms(tra,cert);ValidarCms(cms,tra,cert);LoginTicketValidado t=ValidarLoginTicketResponse(wsaa.LoginCms(cms));return new WsaaTicketCacheEntry(1,"HOMOLOGACION","wsfe",huella,t.GenerationTimeValor,t.ExpirationTimeValor,t.Token,t.Sign);},Console.WriteLine);
        }

        private static OperacionEmisionPiloto[] CriticasH26B(OperacionEmisionStoreInspection i)
        {var l=new System.Collections.Generic.List<OperacionEmisionPiloto>();foreach(var o in i.Operaciones)if(o.Ambiente=="HOMOLOGACION"&&o.PuntoVenta==4&&o.TipoComprobante==11&&(o.Estado=="ENVIANDO"||o.Estado=="INDETERMINADA"||o.Estado=="AUTORIZADA_PENDIENTE_DOCUMENTO"))l.Add(o);return l.ToArray();}

        private static int EjecutarRecuperacionH26B(OperacionEmisionPiloto op,OperacionEmisionStore store)
        {Console.WriteLine("OPERACIÓN DE EMISIÓN PENDIENTE DETECTADA");Console.WriteLine("NUEVA EMISIÓN: BLOQUEADA");Console.WriteLine("SE INTENTARÁ RESOLVER EL NÚMERO EXISTENTE");Console.Write("Ruta del archivo PFX: ");string r=(ConsolaUnicodeReader.LeerLinea()??"").Trim().Trim('"');if(!File.Exists(r))return InformarFallaH26B("El PFX no existe.");Console.Write("Contraseña del PFX: ");using(SecureString c=LeerContraseña())using(var cert=new X509Certificate2(r,c,X509KeyStorageFlags.EphemeralKeySet)){ValidarCertificado(cert);long cuit=ObtenerCuitDesdeCertificado(cert);WsaaTicketAcquireResult ta=ObtenerTaH26B(cert);string n=string.Format(CultureInfo.InvariantCulture,"Local\\LogisticaFacturacion.ArcaPilot.{0}.PV{1:00000}.T{2:000}.Emision",op.Ambiente,op.PuntoVenta,op.TipoComprobante);using(var m=new Mutex(false,n)){bool a=false;try{try{a=m.WaitOne(TimeSpan.Zero);}catch(AbandonedMutexException){a=true;}if(!a)return 5;return RecuperarOperacionH26B(op,store,cert,cuit,ta,true);}finally{if(a)m.ReleaseMutex();}}}}

        private static int RecuperarOperacionH26B(OperacionEmisionPiloto op,OperacionEmisionStore store,X509Certificate2 cert,long cuit,WsaaTicketAcquireResult ta,bool mutexYaAdquirido)
        {try{var w=new Wsfev1HomologacionClient();ComprobanteConsultaResult q=w.FeCompConsultar(ta.Ticket.Token,ta.Ticket.Sign,cuit,op.TipoComprobante,op.NumeroComprobante,op.PuntoVenta);ComprobanteConsultado c=q.Comprobante;if(!CoincideConsultaOperacionH26B(q,op)){op.Estado="INDETERMINADA";op.FechaActualizacion=DateTimeOffset.Now;store.Guardar(op);return MostrarIndeterminadoH26B();}op.Estado="AUTORIZADA_PENDIENTE_DOCUMENTO";op.ResultadoArca="A";op.CodigoAutorizacion=c.CodigoAutorizacion;op.VencimientoAutorizacion=c.FechaVencimiento;op.FechaProceso=c.FechaProceso;op.FechaActualizacion=DateTimeOffset.Now;store.Guardar(op);Console.WriteLine("OPERACIÓN PENDIENTE: RECUPERADA");Console.WriteLine("ARCA: AUTORIZACIÓN CONFIRMADA");Console.WriteLine("FECAESolicitar: NO REEJECUTADO");Console.WriteLine("RESULTADO H2.6B: APROBADO POR RECUPERACIÓN");return 0;}catch(Exception){try{op.Estado="INDETERMINADA";op.FechaActualizacion=DateTimeOffset.Now;store.Guardar(op);}catch(Exception){}return MostrarIndeterminadoH26B();}}

        private static int ProcesarResultadoH26B(FeCaeResultado r,FeCaeSolicitud s,OperacionEmisionPiloto op,OperacionEmisionStore store)
        {bool cab=r!=null&&r.Errores.Length==0&&r.Detalles.Length==1&&r.PuntoVenta==s.PuntoVenta&&r.TipoComprobante==s.TipoComprobante&&r.CantidadRegistros==1&&r.Resultado=="A"&&EsFechaValida(r.FechaProceso,"yyyyMMddHHmmss");FeCaeDetalleResultado d=r!=null&&r.Detalles.Length==1?r.Detalles[0]:null;bool ok=cab&&d.Concepto==s.Concepto&&d.DocTipo==s.DocTipo&&d.DocNro==s.DocNro&&d.CbteDesde==s.NumeroComprobante&&d.CbteHasta==s.NumeroComprobante&&d.Fecha==s.Fecha&&d.Resultado=="A"&&EsCodigoAutorizacionValido(d.Cae)&&EsFechaValida(d.VencimientoCae,"yyyyMMdd");if(ok){op.Estado="AUTORIZADA_PENDIENTE_DOCUMENTO";op.ResultadoArca="A";op.CodigoAutorizacion=d.Cae;op.VencimientoAutorizacion=d.VencimientoCae;op.FechaProceso=r.FechaProceso;op.FechaActualizacion=DateTimeOffset.Now;try{store.Guardar(op);}catch(Exception){Console.WriteLine("ARCA: AUTORIZACIÓN RECIBIDA");Console.WriteLine("PERSISTENCIA FINAL: FALLA");Console.WriteLine("NO REEMITIR");return 1;}Console.WriteLine("ARCA: AUTORIZADA");Console.WriteLine("CAE: RECIBIDO Y VALIDADO");Console.WriteLine("ESTADO DURABLE: AUTORIZADA_PENDIENTE_DOCUMENTO");Console.WriteLine("FECAESolicitar: 1 INVOCACIÓN");Console.WriteLine("QR: NO GENERADO");Console.WriteLine("PDF: NO GENERADO");Console.WriteLine(ResultadoH26BAprobado);return 0;}if(EsRechazoCoherenteH26B(r,s)){op.Estado="RECHAZADA";op.Diagnostico=SanitizarMensaje("Respuesta rechazada coherente por ARCA.");op.FechaActualizacion=DateTimeOffset.Now;store.Guardar(op);Console.WriteLine("ARCA: RECHAZADA");Console.WriteLine("RESPUESTA: COHERENTE CON EL REQUEST ENVIADO");Console.WriteLine("FECAESolicitar: NO REINTENTADO");Console.WriteLine("RESULTADO H2.6B: RECHAZADO POR ARCA");return 1;}throw new Wsfev1InvalidResponseException("La respuesta de FECAESolicitar es inconsistente.");}

        private static bool EsRechazoCoherenteH26B(FeCaeResultado r,FeCaeSolicitud s)
        {if(r==null||s==null||r.Detalles==null||r.Detalles.Length!=1||r.PuntoVenta!=s.PuntoVenta||r.TipoComprobante!=s.TipoComprobante||r.CantidadRegistros!=1||!string.Equals(r.Resultado,"R",StringComparison.OrdinalIgnoreCase)||!EsFechaValida(r.FechaProceso,"yyyyMMddHHmmss"))return false;FeCaeDetalleResultado d=r.Detalles[0];return d!=null&&d.Concepto==s.Concepto&&d.DocTipo==s.DocTipo&&d.DocNro==s.DocNro&&d.CbteDesde==s.NumeroComprobante&&d.CbteHasta==s.NumeroComprobante&&d.Fecha==s.Fecha&&string.Equals(d.Resultado,"R",StringComparison.OrdinalIgnoreCase);}

        private static OperacionEmisionPiloto CrearOperacionH26B(SolicitudFacturacion s,DecisionBorradorFactura d,SolicitudFiscalPreparada p,FeCaeSolicitud r)
        {DateTimeOffset a=DateTimeOffset.Now;return new OperacionEmisionPiloto{Version=1,IdOperacion=Guid.NewGuid(),IdSolicitud=s.IdSolicitud,Origen=s.Origen,ReferenciaOrigen=s.ReferenciaOrigen,Ambiente="HOMOLOGACION",Estado="ENVIANDO",FechaCreacion=a,FechaActualizacion=a,FechaDecision=d.FechaDecision,DecididoPor=d.DecididoPor,PuntoVenta=r.PuntoVenta,TipoComprobante=r.TipoComprobante,Concepto=r.Concepto,DocTipo=r.DocTipo,DocNro=r.DocNro,CondicionIvaReceptorId=r.CondicionIvaReceptorId,NumeroComprobante=r.NumeroComprobante,Fecha=r.Fecha,FechaServicioDesde=r.FechaServicioDesde,FechaServicioHasta=r.FechaServicioHasta,FechaVencimientoPago=r.FechaVencimientoPago,ImporteTotal=r.ImporteTotal,ImporteNoGravado=r.ImporteNoGravado,ImporteNeto=r.ImporteNeto,ImporteExento=r.ImporteExento,ImporteTributos=r.ImporteTributos,ImporteIva=r.ImporteIva,Moneda=r.Moneda,Cotizacion=r.CotizacionMoneda,Cantidad=p.Cantidad,Unidad=p.Unidad,Descripcion=p.Descripcion,CondicionVenta=p.CondicionVenta,ResultadoArca="",CodigoAutorizacion="",VencimientoAutorizacion="",FechaProceso="",Diagnostico=""};}

        private static bool CoincideOperacionRequestH26B(OperacionEmisionPiloto o,FeCaeSolicitud r)
        {return o!=null&&o.PuntoVenta==r.PuntoVenta&&o.TipoComprobante==r.TipoComprobante&&o.NumeroComprobante==r.NumeroComprobante&&o.Concepto==r.Concepto&&o.DocTipo==r.DocTipo&&o.DocNro==r.DocNro&&o.CondicionIvaReceptorId==r.CondicionIvaReceptorId&&o.Fecha==r.Fecha&&o.FechaServicioDesde==r.FechaServicioDesde&&o.FechaServicioHasta==r.FechaServicioHasta&&o.FechaVencimientoPago==r.FechaVencimientoPago&&o.ImporteTotal==r.ImporteTotal&&o.ImporteNoGravado==r.ImporteNoGravado&&o.ImporteNeto==r.ImporteNeto&&o.ImporteExento==r.ImporteExento&&o.ImporteTributos==r.ImporteTributos&&o.ImporteIva==r.ImporteIva&&o.Moneda==r.Moneda&&o.Cotizacion==r.CotizacionMoneda;}

        private static bool CoincideOperacionPersistidaH26B(OperacionEmisionPiloto e,OperacionEmisionPiloto l,FeCaeSolicitud r)
        {return e!=null&&l!=null&&e.Version==l.Version&&e.IdOperacion==l.IdOperacion&&e.IdSolicitud==l.IdSolicitud&&e.Origen==l.Origen&&e.ReferenciaOrigen==l.ReferenciaOrigen&&e.Ambiente==l.Ambiente&&l.Estado=="ENVIANDO"&&e.FechaDecision==l.FechaDecision&&e.DecididoPor==l.DecididoPor&&e.Cantidad==l.Cantidad&&e.Unidad==l.Unidad&&e.Descripcion==l.Descripcion&&e.CondicionVenta==l.CondicionVenta&&l.FechaCreacion!=default(DateTimeOffset)&&l.FechaActualizacion!=default(DateTimeOffset)&&string.IsNullOrEmpty(l.ResultadoArca)&&string.IsNullOrEmpty(l.CodigoAutorizacion)&&string.IsNullOrEmpty(l.VencimientoAutorizacion)&&string.IsNullOrEmpty(l.FechaProceso)&&CoincideOperacionRequestH26B(l,r);}

        private static bool CoincideConsultaOperacionH26B(ComprobanteConsultaResult q,OperacionEmisionPiloto o)
        {ComprobanteConsultado c=q==null?null:q.Comprobante;return c!=null&&q.Errores.Length==0&&c.PuntoVenta==o.PuntoVenta&&c.TipoComprobante==o.TipoComprobante&&c.CbteDesde==o.NumeroComprobante&&c.CbteHasta==o.NumeroComprobante&&c.Concepto==o.Concepto&&c.DocTipo==o.DocTipo&&c.DocNro==o.DocNro&&c.Fecha==o.Fecha&&c.ImporteTotal==o.ImporteTotal&&c.ImporteNoGravado==o.ImporteNoGravado&&c.ImporteNeto==o.ImporteNeto&&c.ImporteExento==o.ImporteExento&&c.ImporteTributos==o.ImporteTributos&&c.ImporteIva==o.ImporteIva&&c.FechaServicioDesde==o.FechaServicioDesde&&c.FechaServicioHasta==o.FechaServicioHasta&&c.FechaVencimientoPago==o.FechaVencimientoPago&&c.Moneda==o.Moneda&&c.Cotizacion==o.Cotizacion&&c.Resultado=="A"&&c.EmisionTipo=="CAE"&&EsCodigoAutorizacionValido(c.CodigoAutorizacion)&&EsFechaValida(c.FechaVencimiento,"yyyyMMdd")&&EsFechaProcesoConsultaValida(c.FechaProceso);}

        private static void MarcarIndeterminadaH26B(OperacionEmisionPiloto o,OperacionEmisionStore s,string diagnostico)
        {try{o.Estado="INDETERMINADA";o.Diagnostico=SanitizarMensaje(diagnostico);o.FechaActualizacion=DateTimeOffset.Now;s.Guardar(o);}catch(Exception){}}
        private static int MostrarIndeterminadoH26B(){Console.WriteLine("EMISIÓN: INDETERMINADA");Console.WriteLine("NÚMERO: CONSERVADO PARA RECUPERACIÓN");Console.WriteLine("NUEVAS EMISIONES: BLOQUEADAS");Console.WriteLine(ResultadoH26BIndeterminado);return 2;}
        private static void MostrarAutorizadaPendienteH26B(OperacionEmisionPiloto o){Logs.LogProc(string.Format(CultureInfo.InvariantCulture,"Operación AUTORIZADA_PENDIENTE_DOCUMENTO detectada. PV: {0}; Tipo: {1}; Número: {2}. Nueva emisión bloqueada.",o.PuntoVenta,o.TipoComprobante,o.NumeroComprobante));Console.WriteLine("OPERACIÓN AUTORIZADA PENDIENTE DE DOCUMENTO");Console.WriteLine("NUEVA EMISIÓN: BLOQUEADA");Console.WriteLine("PV: {0}; Tipo: {1}; Número: {2}; Importe: {3}; Fecha: {4}",o.PuntoVenta,o.TipoComprobante,o.NumeroComprobante,FormatearImporteH21(o.ImporteTotal),o.Fecha);Console.WriteLine("FECAESolicitar: NO INVOCADO");Console.WriteLine("SIGUIENTE PASO: H2.6C");}
        private static void MostrarResumenEmisionH26B(SolicitudFiscalPreparada p,string origen,long ultimo,long numero){Console.WriteLine("================ EMISIÓN FISCAL - HOMOLOGACIÓN ================");Console.WriteLine("Solicitud humana: CONFIRMADA");Console.WriteLine("Preparación fiscal: VALIDADA");Console.WriteLine("TA WSAA: {0}",origen);Console.WriteLine("Tipo: Factura C");Console.WriteLine("Punto de venta: {0:00000}",p.PuntoVenta);Console.WriteLine("Último autorizado ARCA: {0}",ultimo);Console.WriteLine("Número que se solicitará: {0}",numero);Console.WriteLine("Concepto: Servicios");Console.WriteLine("Receptor: {0}",p.DescripcionReceptor);Console.WriteLine("Descripción: {0}",p.Descripcion);Console.WriteLine("Condición de venta: {0}",p.CondicionVenta);Console.WriteLine("Importe total: $ {0}",FormatearImporteH21(p.ImporteTotal));Console.WriteLine("Importe neto: $ {0}",FormatearImporteH21(p.ImporteNeto));Console.WriteLine("Moneda: {0}",p.Moneda);Console.WriteLine("Cotización: {0}",p.Cotizacion);Console.WriteLine("Fecha: {0:dd/MM/yyyy}",p.FechaComprobante);Console.WriteLine("===============================================================");Console.WriteLine("ADVERTENCIA: LA SIGUIENTE ACCIÓN SOLICITARÁ UN CAE REAL EXCLUSIVAMENTE EN HOMOLOGACIÓN.");}

        private static int EjecutarH26A()
        {
            Console.WriteLine("Hito: H2.6A - Preflight real sin emisión");
            Console.WriteLine("Ambiente: HOMOLOGACION");
            Console.WriteLine("Modo: ARCA SOLO LECTURA");
            decimal importe = LeerImporteH21();
            string descripcion = LeerTextoH21("Descripcion", "Descripción del servicio: ", 2, 300, false);
            string condicion = LeerTextoH21("CondicionVenta", "Condición de venta [Contado]: ", 1, 80, true);
            if (condicion.Length == 0) condicion = "Contado";
            DateTime ahora = DateTime.Now;
            var receptor = new ReceptorFacturacion(99, 0, 5, "Consumidor Final", "A CONSUMIDOR FINAL");
            var solicitud = new SolicitudFacturacion(Guid.NewGuid(), ahora, "CONSOLA_PILOTO",
                "LOCAL-" + ahora.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture) +
                "-" + Guid.NewGuid().ToString("N").Substring(0, 8), "piloto-local",
                receptor, importe, descripcion, condicion);
            BorradorFactura borrador = BorradorFacturaBuilder.Crear(solicitud, ahora);
            ValidarInvariantesH21(solicitud, borrador);
            MostrarBorradorH22(borrador);
            Console.WriteLine();
            Console.WriteLine("1 - CONFIRMAR BORRADOR");
            Console.WriteLine("2 - RECHAZAR");
            Console.WriteLine("3 - CANCELAR SIN DECISIÓN");
            Console.Write("Seleccione: ");
            string opcion = (ConsolaUnicodeReader.LeerLinea() ?? string.Empty).Trim();
            string accion;
            string motivo = string.Empty;
            if (opcion == "1") accion = "CONFIRMAR";
            else if (opcion == "2") { accion = "RECHAZAR"; motivo = LeerTextoH21("MotivoRechazo", "Motivo del rechazo: ", 2, 300, false); }
            else if (opcion == "3") accion = "CANCELAR";
            else return InformarFallaH26A("La selección debe ser exclusivamente 1, 2 o 3.");
            DecisionBorradorFactura decision = new DecisionBorradorService().Decidir(borrador, accion, motivo, DateTime.Now);
            ValidarDecisionH22(borrador, decision);
            MostrarDecisionH22(borrador, decision);
            if (accion != "CONFIRMAR")
            {
                Console.WriteLine();
                Console.WriteLine("PREFLIGHT ARCA: BLOQUEADO");
                Console.WriteLine("Motivo: {0}", accion == "RECHAZAR" ? "BORRADOR RECHAZADO" : "NO EXISTE CONFIRMACIÓN");
                Console.WriteLine(ResultadoH26AAprobado);
                return 0;
            }

            SolicitudFiscalPreparada preparada = new SolicitudFiscalPreparacionService().Preparar(
                borrador, decision, DateTime.Now);
            ValidarSolicitudFiscalPreparadaH23(borrador, decision, preparada);
            Console.WriteLine("PREPARACIÓN FISCAL: VALIDADA");
            DateTime hoy = DateTime.Now.Date;
            if (preparada.FechaComprobante.Date != hoy ||
                preparada.FechaServicioDesde.Date != preparada.FechaComprobante.Date ||
                preparada.FechaServicioHasta.Date != preparada.FechaComprobante.Date ||
                preparada.FechaVencimientoPago.Date != preparada.FechaComprobante.Date)
            {
                Console.WriteLine("PREFLIGHT ARCA: BLOQUEADO");
                return InformarFallaH26A("LA SOLICITUD DEBE VOLVER A PREPARARSE POR CAMBIO DE FECHA");
            }

            Console.Write("Ruta del archivo PFX: ");
            string rutaPfx = ConsolaUnicodeReader.LeerLinea();
            if (string.IsNullOrWhiteSpace(rutaPfx)) return InformarFallaH26A("La ruta del archivo PFX es obligatoria.");
            rutaPfx = rutaPfx.Trim().Trim('"');
            if (!File.Exists(rutaPfx)) return InformarFallaH26A("El archivo PFX indicado no existe.");
            Console.Write("Contraseña del PFX: ");
            using (SecureString contraseña = LeerContraseña())
            using (var certificado = new X509Certificate2(rutaPfx, contraseña, X509KeyStorageFlags.EphemeralKeySet))
            {
                ValidarCertificado(certificado);
                long cuit = ObtenerCuitDesdeCertificado(certificado);
                string huella = ObtenerHuellaCertificadoSha256(certificado);
                string rutaCache = RutasPersistenciaAplicacion.RutaCacheWsaa;
                var wsaa = new WsaaHomologacionClient();
                WsaaTicketAcquireResult adquirido = new WsaaTicketProvider(new WsaaTicketCache(rutaCache)).Obtener(
                    "HOMOLOGACION", "wsfe", huella, DateTimeOffset.Now,
                    delegate
                    {
                        DateTimeOffset instante = DateTimeOffset.Now;
                        byte[] tra = GenerarXmlTra(ObtenerUniqueId(instante),
                            FormatearFecha(instante.AddMinutes(-10)), FormatearFecha(instante.AddMinutes(10)));
                        string cms = FirmarCms(tra, certificado);
                        ValidarCms(cms, tra, certificado);
                        LoginTicketValidado ta = ValidarLoginTicketResponse(wsaa.LoginCms(cms));
                        return new WsaaTicketCacheEntry(1, "HOMOLOGACION", "wsfe", huella,
                            ta.GenerationTimeValor, ta.ExpirationTimeValor, ta.Token, ta.Sign);
                    }, Console.WriteLine);

                var wsfe = new Wsfev1HomologacionClient();
                UltimoAutorizadoConsultaResult ultimo = wsfe.FeCompUltimoAutorizado(
                    adquirido.Ticket.Token, adquirido.Ticket.Sign, cuit,
                    preparada.PuntoVenta, preparada.TipoComprobante);
                ImprimirMensajes("Evento", ultimo.Eventos);
                ImprimirMensajes("Error", ultimo.Errores);
                if (ultimo.Errores.Length > 0 || !ultimo.PuntoVenta.HasValue ||
                    ultimo.PuntoVenta.Value != preparada.PuntoVenta || !ultimo.TipoComprobante.HasValue ||
                    ultimo.TipoComprobante.Value != preparada.TipoComprobante ||
                    !ultimo.NumeroComprobante.HasValue || ultimo.NumeroComprobante.Value < 0)
                    return InformarFallaH26A("FECompUltimoAutorizado devolvió un resultado inválido.");
                if (ultimo.NumeroComprobante.Value == long.MaxValue)
                    return InformarFallaH26A("No es posible calcular el número candidato por desbordamiento.");
                long candidato = checked(ultimo.NumeroComprobante.Value + 1);
                FeCaeSolicitud request = new FeCaeSolicitudAdapter().Crear(preparada, candidato);
                ValidarAdaptacion(preparada, request, candidato);
                MostrarPreflightH26A(preparada, request, adquirido.Origen,
                    ultimo.NumeroComprobante.Value, candidato);
                return 0;
            }
        }

        private static void MostrarPreflightH26A(SolicitudFiscalPreparada p, FeCaeSolicitud r,
            string origen, long ultimo, long candidato)
        {
            Console.WriteLine(); Console.WriteLine("================ PREFLIGHT FISCAL REAL =================");
            Console.WriteLine("Ambiente: HOMOLOGACION");
            Console.WriteLine("Solicitud humana: CONFIRMADA"); Console.WriteLine("Preparación fiscal: VALIDADA");
            Console.WriteLine("Origen TA: {0}", origen); Console.WriteLine("Tipo: Factura C");
            Console.WriteLine("Punto de venta: {0:00000}", r.PuntoVenta);
            Console.WriteLine("Último autorizado informado por ARCA: {0}", ultimo);
            Console.WriteLine("Número candidato de preflight: {0}", candidato); Console.WriteLine("Número reservado: NO");
            Console.WriteLine("Concepto: Servicios"); Console.WriteLine("Receptor: {0}", p.DescripcionReceptor);
            Console.WriteLine("DocTipo: {0}", r.DocTipo); Console.WriteLine("DocNro: {0}", r.DocNro);
            Console.WriteLine("Condición IVA receptor: {0}", r.CondicionIvaReceptorId);
            Console.WriteLine("Descripción comercial: {0}", p.Descripcion); Console.WriteLine("Condición de venta: {0}", p.CondicionVenta);
            Console.WriteLine("Importe total: $ {0}", FormatearImporteH21(r.ImporteTotal));
            Console.WriteLine("Importe neto: $ {0}", FormatearImporteH21(r.ImporteNeto));
            Console.WriteLine("No gravado: $ {0}", FormatearImporteH21(r.ImporteNoGravado));
            Console.WriteLine("Exento: $ {0}", FormatearImporteH21(r.ImporteExento));
            Console.WriteLine("Tributos: $ {0}", FormatearImporteH21(r.ImporteTributos));
            Console.WriteLine("IVA: $ {0}", FormatearImporteH21(r.ImporteIva));
            Console.WriteLine("Moneda: {0}", r.Moneda); Console.WriteLine("Cotización: {0}", r.CotizacionMoneda);
            Console.WriteLine("Fecha comprobante: {0:dd/MM/yyyy}", p.FechaComprobante);
            Console.WriteLine("Período servicio: {0:dd/MM/yyyy} al {1:dd/MM/yyyy}", p.FechaServicioDesde, p.FechaServicioHasta);
            Console.WriteLine("Vencimiento pago: {0:dd/MM/yyyy}", p.FechaVencimientoPago);
            Console.WriteLine("=========================================================");
            Console.WriteLine("DATOS CONFIRMADOS / PREPARADOS / REQUEST FECAE: COINCIDEN");
            Console.WriteLine("IMPORTANTE: EL NÚMERO MOSTRADO ES SÓLO UN CANDIDATO DE PREFLIGHT.");
            Console.WriteLine("NO ESTÁ RESERVADO.");
            Console.WriteLine("H2.6B DEBERÁ CONSULTAR NUEVAMENTE ARCA ANTES DE EMITIR.");
            Console.WriteLine("ARCA: CONSULTADA EN MODO SOLO LECTURA");
            Console.WriteLine("FECompUltimoAutorizado: OK"); Console.WriteLine("FECAESolicitar: NO INVOCADO");
            Console.WriteLine("FECompConsultar: NO INVOCADO"); Console.WriteLine("COMPROBANTE EMITIDO: NO");
            Console.WriteLine("NÚMERO RESERVADO: NO"); Console.WriteLine("CAE: NO SOLICITADO");
            Console.WriteLine("QR: NO GENERADO"); Console.WriteLine("PDF: NO GENERADO");
            Console.WriteLine("PERSISTENCIA DE EMISIÓN: NO CREADA"); Console.WriteLine("MUTEX DE EMISIÓN: NO UTILIZADO");
            Console.WriteLine(ResultadoH26AAprobado);
        }

        private static int EjecutarH25()
        {
            Console.WriteLine("Hito: H2.5 - Adaptador SolicitudFiscalPreparada a FeCaeSolicitud");
            Console.WriteLine("Modo: LOCAL / SIN ARCA");
            decimal importe = LeerImporteH21();
            string descripcion = LeerTextoH21("Descripcion", "Descripción del servicio: ", 2, 300, false);
            string condicionVenta = LeerTextoH21("CondicionVenta", "Condición de venta [Contado]: ", 1, 80, true);
            if (condicionVenta.Length == 0) condicionVenta = "Contado";

            DateTime ahora = DateTime.Now;
            var receptor = new ReceptorFacturacion(99, 0, 5, "Consumidor Final", "A CONSUMIDOR FINAL");
            var solicitud = new SolicitudFacturacion(Guid.NewGuid(), ahora, "CONSOLA_PILOTO",
                "LOCAL-" + ahora.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture) +
                    "-" + Guid.NewGuid().ToString("N").Substring(0, 8),
                "piloto-local", receptor, importe, descripcion, condicionVenta);
            BorradorFactura borrador = BorradorFacturaBuilder.Crear(solicitud, ahora);
            ValidarInvariantesH21(solicitud, borrador);
            MostrarBorradorH22(borrador);

            Console.WriteLine();
            Console.WriteLine("1 - CONFIRMAR BORRADOR");
            Console.WriteLine("2 - RECHAZAR");
            Console.WriteLine("3 - CANCELAR SIN DECISIÓN");
            Console.Write("Seleccione: ");
            string seleccion = (ConsolaUnicodeReader.LeerLinea() ?? string.Empty).Trim();
            string accion;
            string motivo = string.Empty;
            if (seleccion == "1") accion = "CONFIRMAR";
            else if (seleccion == "2")
            {
                accion = "RECHAZAR";
                motivo = LeerTextoH21("MotivoRechazo", "Motivo del rechazo: ", 2, 300, false);
            }
            else if (seleccion == "3") accion = "CANCELAR";
            else return InformarFallaH25("La selección debe ser exclusivamente 1, 2 o 3.");

            DecisionBorradorFactura decision = new DecisionBorradorService().Decidir(
                borrador, accion, motivo, DateTime.Now);
            ValidarDecisionH22(borrador, decision);
            MostrarDecisionH22(borrador, decision);
            if (accion != "CONFIRMAR")
            {
                Console.WriteLine();
                Console.WriteLine("ADAPTACIÓN FECAE: BLOQUEADA");
                Console.WriteLine("Motivo: {0}", accion == "RECHAZAR"
                    ? "BORRADOR RECHAZADO" : "NO EXISTE CONFIRMACIÓN");
                MostrarCierreOfflineH25();
                Console.WriteLine(ResultadoH25Aprobado);
                return 0;
            }

            SolicitudFiscalPreparada preparada = new SolicitudFiscalPreparacionService().Preparar(
                borrador, decision, DateTime.Now);
            ValidarSolicitudFiscalPreparadaH23(borrador, decision, preparada);
            Console.WriteLine();
            Console.WriteLine("PREPARACIÓN FISCAL: VALIDADA");
            var adaptador = new FeCaeSolicitudAdapter();
            FeCaeSolicitud request = adaptador.Crear(preparada, NumeroComprobanteSimuladoH25);
            ValidarAdaptacion(preparada, request, NumeroComprobanteSimuladoH25);
            Console.WriteLine("ADAPTADOR FECAE: VALIDADO");
            MostrarRequestH25(request);
            Console.WriteLine("DATOS PREPARADOS / REQUEST FECAE: COINCIDEN");
            Console.WriteLine();
            Console.WriteLine("IMPORTANTE: Descripción y condición de venta permanecen en el modelo de negocio y no se envían en WSFEv1.");

            bool numeroCeroBloqueado = false;
            try { adaptador.Crear(preparada, 0); }
            catch (InvalidOperationException) { numeroCeroBloqueado = true; }
            if (!numeroCeroBloqueado)
                throw new InvalidOperationException("El adaptador aceptó un número de comprobante no asignado.");
            Console.WriteLine("PRUEBA NÚMERO NO ASIGNADO: BLOQUEADA CORRECTAMENTE");
            MostrarCierreOfflineH25();
            Console.WriteLine(ResultadoH25Aprobado);
            return 0;
        }

        private static void ValidarAdaptacion(SolicitudFiscalPreparada p, FeCaeSolicitud r, long numeroEsperado)
        {
            string fecha = p.FechaComprobante.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
            bool coincide = r.PuntoVenta == p.PuntoVenta && r.TipoComprobante == p.TipoComprobante &&
                r.Concepto == p.Concepto && r.DocTipo == p.TipoDocumentoReceptor &&
                r.DocNro == p.NumeroDocumentoReceptor && r.CondicionIvaReceptorId == p.CondicionIvaReceptorId &&
                r.NumeroComprobante == numeroEsperado && r.Fecha == fecha &&
                r.ImporteTotal == p.ImporteTotal && r.ImporteNoGravado == p.ImporteNoGravado &&
                r.ImporteNeto == p.ImporteNeto && r.ImporteExento == p.ImporteExento &&
                r.ImporteTributos == p.ImporteTributos && r.ImporteIva == p.ImporteIva &&
                r.FechaServicioDesde == p.FechaServicioDesde.ToString("yyyyMMdd", CultureInfo.InvariantCulture) &&
                r.FechaServicioHasta == p.FechaServicioHasta.ToString("yyyyMMdd", CultureInfo.InvariantCulture) &&
                r.FechaVencimientoPago == p.FechaVencimientoPago.ToString("yyyyMMdd", CultureInfo.InvariantCulture) &&
                r.Moneda == p.Moneda && r.CotizacionMoneda == p.Cotizacion;
            if (!coincide) throw new InvalidOperationException("El request FECAE no coincide con la solicitud preparada.");
        }

        private static void MostrarRequestH25(FeCaeSolicitud r)
        {
            Console.WriteLine();
            Console.WriteLine("============== REQUEST FECAE PREPARADO - NO ENVIADO ==============");
            Console.WriteLine("Tipo: Factura C");
            Console.WriteLine("Punto de venta: {0:00000}", r.PuntoVenta);
            Console.WriteLine("Número técnico: SIMULADO H2.5");
            Console.WriteLine("Concepto: Servicios");
            Console.WriteLine("DocTipo receptor: {0}", r.DocTipo);
            Console.WriteLine("DocNro receptor: {0}", r.DocNro);
            Console.WriteLine("Condición IVA receptor: {0}", r.CondicionIvaReceptorId);
            Console.WriteLine("Fecha: {0:dd/MM/yyyy}", DateTime.ParseExact(r.Fecha, "yyyyMMdd", CultureInfo.InvariantCulture));
            Console.WriteLine();
            Console.WriteLine("Importe total: $ {0}", FormatearImporteH21(r.ImporteTotal));
            Console.WriteLine("Importe neto: $ {0}", FormatearImporteH21(r.ImporteNeto));
            Console.WriteLine("No gravado: $ {0}", FormatearImporteH21(r.ImporteNoGravado));
            Console.WriteLine("Exento: $ {0}", FormatearImporteH21(r.ImporteExento));
            Console.WriteLine("Tributos: $ {0}", FormatearImporteH21(r.ImporteTributos));
            Console.WriteLine("IVA: $ {0}", FormatearImporteH21(r.ImporteIva));
            Console.WriteLine();
            Console.WriteLine("Moneda: {0}", r.Moneda);
            Console.WriteLine("Cotización: {0}", r.CotizacionMoneda.ToString("0.######", CultureInfo.InvariantCulture));
            Console.WriteLine("Período servicio: {0} al {1}",
                DateTime.ParseExact(r.FechaServicioDesde, "yyyyMMdd", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy"),
                DateTime.ParseExact(r.FechaServicioHasta, "yyyyMMdd", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy"));
            Console.WriteLine("Vencimiento pago: {0}",
                DateTime.ParseExact(r.FechaVencimientoPago, "yyyyMMdd", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy"));
            Console.WriteLine("===================================================================");
            Console.WriteLine();
        }

        private static void MostrarCierreOfflineH25()
        {
            Console.WriteLine();
            Console.WriteLine("ARCA: NO INVOCADA");
            Console.WriteLine("TA WSAA: NO UTILIZADO");
            Console.WriteLine("FECompUltimoAutorizado: NO INVOCADO");
            Console.WriteLine("FECAESolicitar: NO INVOCADO");
            Console.WriteLine("CAE: NO SOLICITADO");
            Console.WriteLine("QR: NO GENERADO");
            Console.WriteLine("PDF: NO GENERADO");
            Console.WriteLine();
        }

        private static int EjecutarH24B()
        {
            const string ambiente = "HOMOLOGACION";
            const string servicio = "wsfe";
            Console.WriteLine("Ambiente: HOMOLOGACION");
            Console.WriteLine("Hito: H2.4B - Reutilización real TA WSAA");
            Console.WriteLine("Servicio: wsfe");
            Console.Write("Ruta del archivo PFX: ");
            string rutaPfx = ConsolaUnicodeReader.LeerLinea();
            if (string.IsNullOrWhiteSpace(rutaPfx)) return InformarFallaH24B("La ruta del archivo PFX es obligatoria.");
            rutaPfx = rutaPfx.Trim().Trim('"');
            if (!File.Exists(rutaPfx)) return InformarFallaH24B("El archivo PFX indicado no existe.");

            Console.Write("Contraseña del PFX: ");
            using (SecureString contraseña = LeerContraseña())
            using (var certificado = new X509Certificate2(
                rutaPfx, contraseña, X509KeyStorageFlags.EphemeralKeySet))
            {
                ValidarCertificado(certificado);
                long cuit = ObtenerCuitDesdeCertificado(certificado);
                string huella = ObtenerHuellaCertificadoSha256(certificado);
                string rutaCache = RutasPersistenciaAplicacion.RutaCacheWsaa;
                var cache = new WsaaTicketCache(rutaCache);
                var provider = new WsaaTicketProvider(cache);
                var wsaa = new WsaaHomologacionClient();

                WsaaTicketAcquireResult adquirido = provider.Obtener(
                    ambiente, servicio, huella, DateTimeOffset.Now,
                    delegate
                    {
                        DateTimeOffset ahora = DateTimeOffset.Now;
                        byte[] tra = GenerarXmlTra(ObtenerUniqueId(ahora),
                            FormatearFecha(ahora.AddMinutes(-10)), FormatearFecha(ahora.AddMinutes(10)));
                        string cms = FirmarCms(tra, certificado);
                        ValidarCms(cms, tra, certificado);
                        LoginTicketValidado validado = ValidarLoginTicketResponse(wsaa.LoginCms(cms));
                        return new WsaaTicketCacheEntry(1, ambiente, servicio, huella,
                            validado.GenerationTimeValor, validado.ExpirationTimeValor,
                            validado.Token, validado.Sign);
                    },
                    Console.WriteLine);

                Console.WriteLine("ORIGEN TA: {0}", adquirido.Origen);
                var wsfe = new Wsfev1HomologacionClient();
                TiposComprobanteConsultaResult tipos = wsfe.FeParamGetTiposCbte(
                    adquirido.Ticket.Token, adquirido.Ticket.Sign, cuit);
                ImprimirMensajes("Evento", tipos.Eventos);
                ImprimirMensajes("Error", tipos.Errores);
                if (tipos.Errores.Length > 0 || tipos.TiposComprobante.Length == 0)
                    return InformarFallaH24B("FEParamGetTiposCbte no validó el Ticket de Acceso.");
                if (!ContieneTipoComprobante(tipos, 11))
                    return InformarFallaH24B("FEParamGetTiposCbte no informó Factura C tipo 11.");
                Console.WriteLine("WSFEv1: TA VALIDADO");
                Console.WriteLine("FEParamGetTiposCbte: OK");
                Console.WriteLine("FACTURA C 11: HABILITADA");
                Console.WriteLine();
                Console.WriteLine(ResultadoH24BAprobado);
                return 0;
            }
        }

        private static string ObtenerHuellaCertificadoSha256(X509Certificate2 certificado)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(certificado.RawData);
                var resultado = new StringBuilder(hash.Length * 2);
                foreach (byte valor in hash) resultado.Append(valor.ToString("X2", CultureInfo.InvariantCulture));
                return resultado.ToString();
            }
        }

        private static bool EsAlreadyAuthenticated(WsaaSoapFaultException ex)
        {
            return string.Concat(ex.Codigo, " ", ex.Message).IndexOf(
                "coe.alreadyAuthenticated", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static int EjecutarH24A()
        {
            const string ambiente = "HOMOLOGACION";
            const string servicio = "wsfe";
            const string huella = "H2.4A-CERTIFICADO-SIMULADO";
            const string token = "TOKEN-SIMULADO-H24A";
            const string sign = "SIGN-SIMULADO-H24A";
            string carpeta = Path.Combine(ConfiguracionSistema.Actual.RutaTrabajo, "DiagnosticoH24A");
            string ruta = Path.Combine(carpeta, "wsaa-homologacion-wsfe-v1.dat");
            var cache = new WsaaTicketCache(ruta);

            Console.WriteLine("Hito: H2.4A - Cache seguro TA WSAA");
            Console.WriteLine("Modo: LOCAL / SIN ARCA");
            Console.WriteLine("Protección: DPAPI CurrentUser");
            Console.WriteLine("Archivo: {0}", cache.RutaArchivo);

            try
            {
                DateTimeOffset ahora = DateTimeOffset.Now;
                var vigente = new WsaaTicketCacheEntry(1, ambiente, servicio, huella,
                    ahora.AddMinutes(-1), ahora.AddMinutes(60), token, sign);
                cache.Guardar(vigente);
                if (!File.Exists(ruta)) throw new InvalidOperationException("El cache TA cifrado no fue creado.");
                byte[] bytes = File.ReadAllBytes(ruta);
                bool cifrado = bytes.Length > 0;
                string inspeccion = Encoding.UTF8.GetString(bytes);
                cifrado = cifrado && inspeccion.IndexOf(token, StringComparison.Ordinal) < 0 &&
                    inspeccion.IndexOf(sign, StringComparison.Ordinal) < 0;
                Array.Clear(bytes, 0, bytes.Length);
                if (!cifrado) throw new InvalidOperationException("El cache TA contiene credenciales simuladas en texto plano.");
                Console.WriteLine("CACHE TA: CIFRADO");

                WsaaTicketCacheEntry recuperado;
                if (!cache.IntentarLeer(out recuperado))
                    throw new InvalidOperationException("CACHE TA: INVÁLIDO");
                if (!CoincideTicketH24A(vigente, recuperado))
                    throw new InvalidOperationException("El cache TA recuperado no coincide con el original.");
                Console.WriteLine("CACHE TA: RECUPERADO");
                if (cache.EvaluarVigencia(recuperado, ambiente, servicio, huella, ahora) !=
                    WsaaTicketCacheVigencia.Vigente)
                    throw new InvalidOperationException("El cache TA vigente fue evaluado incorrectamente.");
                Console.WriteLine("CACHE TA: VIGENTE");
                Console.WriteLine("DECISIÓN: REUTILIZAR");
                Console.WriteLine("PRUEBA A: APROBADA");

                var expirado = new WsaaTicketCacheEntry(1, ambiente, servicio, huella,
                    ahora.AddHours(-2), ahora.AddHours(-1), token, sign);
                cache.Guardar(expirado);
                if (!cache.IntentarLeer(out recuperado) ||
                    cache.EvaluarVigencia(recuperado, ambiente, servicio, huella, ahora) !=
                    WsaaTicketCacheVigencia.Expirado)
                    throw new InvalidOperationException("El cache TA expirado fue evaluado incorrectamente.");
                Console.WriteLine("CACHE TA: EXPIRADO");
                Console.WriteLine("DECISIÓN: SOLICITAR NUEVO TA");
                Console.WriteLine("PRUEBA B: APROBADA");

                var margen = new WsaaTicketCacheEntry(1, ambiente, servicio, huella,
                    ahora.AddMinutes(-1), ahora.AddMinutes(3), token, sign);
                cache.Guardar(margen);
                if (!cache.IntentarLeer(out recuperado) ||
                    cache.EvaluarVigencia(recuperado, ambiente, servicio, huella, ahora) !=
                    WsaaTicketCacheVigencia.MargenPreventivo)
                    throw new InvalidOperationException("El margen preventivo del cache TA fue evaluado incorrectamente.");
                Console.WriteLine("CACHE TA: NO REUTILIZABLE POR MARGEN");
                Console.WriteLine("DECISIÓN: SOLICITAR NUEVO TA");
                Console.WriteLine("PRUEBA C: APROBADA");

                cache.Guardar(vigente);
                if (!cache.IntentarLeer(out recuperado) ||
                    cache.EvaluarVigencia(recuperado, ambiente, "servicio-distinto", huella, ahora) !=
                    WsaaTicketCacheVigencia.ContextoIncorrecto)
                    throw new InvalidOperationException("El contexto del cache TA fue evaluado incorrectamente.");
                Console.WriteLine("CACHE TA: NO CORRESPONDE AL CONTEXTO");
                Console.WriteLine("PRUEBA D: APROBADA");
            }
            finally
            {
                cache.Eliminar();
            }

            if (File.Exists(ruta)) throw new InvalidOperationException("El cache TA simulado no pudo eliminarse.");
            Console.WriteLine("CACHE SIMULADO FINAL: ELIMINADO");
            Console.WriteLine();
            Console.WriteLine("ARCA: NO INVOCADA");
            Console.WriteLine("WSAA LoginCms: NO INVOCADO");
            Console.WriteLine("TOKEN REAL: NO UTILIZADO");
            Console.WriteLine("SIGN REAL: NO UTILIZADO");
            Console.WriteLine();
            Console.WriteLine(ResultadoH24AAprobado);
            return 0;
        }

        private static bool CoincideTicketH24A(WsaaTicketCacheEntry esperado, WsaaTicketCacheEntry actual)
        {
            return actual != null && esperado.Version == actual.Version &&
                esperado.Ambiente == actual.Ambiente && esperado.Servicio == actual.Servicio &&
                esperado.CertificadoHuella == actual.CertificadoHuella &&
                esperado.GenerationTime == actual.GenerationTime &&
                esperado.ExpirationTime == actual.ExpirationTime &&
                esperado.Token == actual.Token && esperado.Sign == actual.Sign;
        }

        private static int EjecutarH23()
        {
            Console.WriteLine("Hito: H2.3 - Preparación fiscal de un borrador confirmado");
            Console.WriteLine("Modo: LOCAL / SIN ARCA");
            decimal importe = LeerImporteH21();
            string descripcion = LeerTextoH21("Descripcion", "Descripción del servicio: ", 2, 300, false);
            string condicionVenta = LeerTextoH21("CondicionVenta", "Condición de venta [Contado]: ", 1, 80, true);
            if (condicionVenta.Length == 0) condicionVenta = "Contado";

            DateTime ahoraLocal = DateTime.Now;
            var receptor = new ReceptorFacturacion(99, 0, 5, "Consumidor Final", "A CONSUMIDOR FINAL");
            var solicitud = new SolicitudFacturacion(
                Guid.NewGuid(), ahoraLocal, "CONSOLA_PILOTO",
                "LOCAL-" + ahoraLocal.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture) +
                    "-" + Guid.NewGuid().ToString("N").Substring(0, 8),
                "piloto-local", receptor, importe, descripcion, condicionVenta);
            BorradorFactura borrador = BorradorFacturaBuilder.Crear(solicitud, ahoraLocal);
            ValidarInvariantesH21(solicitud, borrador);
            MostrarBorradorH22(borrador);

            Console.WriteLine();
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("DECISIÓN HUMANA");
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("Este borrador todavía NO genera un comprobante fiscal.");
            Console.WriteLine();
            Console.WriteLine("1 - CONFIRMAR BORRADOR");
            Console.WriteLine("2 - RECHAZAR");
            Console.WriteLine("3 - CANCELAR SIN DECISIÓN");
            Console.WriteLine();
            Console.Write("Seleccione: ");
            string seleccion = (ConsolaUnicodeReader.LeerLinea() ?? string.Empty).Trim();
            string accion;
            string motivo = string.Empty;
            if (seleccion == "1") accion = "CONFIRMAR";
            else if (seleccion == "2")
            {
                accion = "RECHAZAR";
                motivo = LeerTextoH21("MotivoRechazo", "Motivo del rechazo: ", 2, 300, false);
            }
            else if (seleccion == "3") accion = "CANCELAR";
            else return InformarFallaH23("La selección debe ser exclusivamente 1, 2 o 3.");

            var decisionService = new DecisionBorradorService();
            DecisionBorradorFactura decision = decisionService.Decidir(borrador, accion, motivo, DateTime.Now);
            ValidarDecisionH22(borrador, decision);
            MostrarDecisionH22(borrador, decision);

            if (accion == "CONFIRMAR")
            {
                var preparacionService = new SolicitudFiscalPreparacionService();
                SolicitudFiscalPreparada preparada = preparacionService.Preparar(borrador, decision, DateTime.Now);
                ValidarSolicitudFiscalPreparadaH23(borrador, decision, preparada);
                MostrarSolicitudFiscalPreparadaH23(preparada);
                Console.WriteLine("DATOS CONFIRMADOS / DATOS PREPARADOS: COINCIDEN");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("PREPARACIÓN FISCAL: BLOQUEADA");
                Console.WriteLine("Motivo: {0}", accion == "RECHAZAR"
                    ? "EL BORRADOR FUE RECHAZADO" : "NO EXISTE CONFIRMACIÓN");
                Console.WriteLine("No existe SolicitudFiscalPreparada.");
            }

            Console.WriteLine();
            Console.WriteLine("ARCA: NO INVOCADA");
            Console.WriteLine("NÚMERO DE COMPROBANTE: NO ASIGNADO");
            Console.WriteLine("CAE: NO SOLICITADO");
            Console.WriteLine("QR: NO GENERADO");
            Console.WriteLine("PDF: NO GENERADO");
            Console.WriteLine();
            Console.WriteLine(ResultadoH23Aprobado);
            return 0;
        }

        private static void ValidarSolicitudFiscalPreparadaH23(BorradorFactura b,
            DecisionBorradorFactura d, SolicitudFiscalPreparada p)
        {
            bool coincide = p != null && p.Estado == "PREPARADA" && p.IdSolicitud == b.IdSolicitud &&
                p.FechaDecision == d.FechaDecision && p.DecididoPor == d.DecididoPor &&
                p.PuntoVenta == b.PuntoVenta && p.TipoComprobante == b.TipoComprobante &&
                p.DescripcionTipoComprobante == b.DescripcionTipoComprobante && p.Concepto == b.Concepto &&
                p.TipoDocumentoReceptor == b.Receptor.TipoDocumento &&
                p.NumeroDocumentoReceptor == b.Receptor.NumeroDocumento &&
                p.CondicionIvaReceptorId == b.Receptor.CondicionIvaId &&
                p.DescripcionReceptor == b.Receptor.Nombre && p.FechaComprobante == b.FechaEmisionPropuesta &&
                p.FechaServicioDesde == b.FechaServicioDesde && p.FechaServicioHasta == b.FechaServicioHasta &&
                p.FechaVencimientoPago == b.FechaVencimientoPago && p.ImporteTotal == b.ImporteTotal &&
                p.ImporteNoGravado == b.ImporteNoGravado && p.ImporteNeto == b.ImporteNeto &&
                p.ImporteExento == b.ImporteExento && p.ImporteTributos == b.ImporteTributos &&
                p.ImporteIva == b.ImporteIva && p.Moneda == b.Moneda && p.Cotizacion == b.Cotizacion &&
                p.Cantidad == b.Cantidad && p.Unidad == b.Unidad && p.Descripcion == b.Descripcion &&
                p.CondicionVenta == b.CondicionVenta && NoTienePropiedadH23("NumeroComprobante") &&
                NoTienePropiedadH23("Cae") && NoTienePropiedadH23("CAE") &&
                NoTienePropiedadH23("VencimientoCae") && NoTienePropiedadH23("Qr") &&
                NoTienePropiedadH23("QR") && NoTienePropiedadH23("Pdf") &&
                NoTienePropiedadH23("RutaQr") && NoTienePropiedadH23("RutaPdf") &&
                NoTienePropiedadH23("Token") && NoTienePropiedadH23("Sign");
            if (!coincide) throw new InvalidOperationException("La solicitud preparada no cumple las invariantes de H2.3.");
        }

        private static bool NoTienePropiedadH23(string nombre)
        {
            return typeof(SolicitudFiscalPreparada).GetProperty(nombre) == null;
        }

        private static void MostrarSolicitudFiscalPreparadaH23(SolicitudFiscalPreparada p)
        {
            Console.WriteLine();
            Console.WriteLine("PREPARACIÓN FISCAL: VALIDADA");
            Console.WriteLine();
            Console.WriteLine("================ SOLICITUD FISCAL PREPARADA ================");
            Console.WriteLine("Estado: {0}", p.Estado);
            Console.WriteLine("Tipo: {0}", p.DescripcionTipoComprobante);
            Console.WriteLine("Punto de venta: {0:00000}", p.PuntoVenta);
            Console.WriteLine("Número ARCA: NO ASIGNADO");
            Console.WriteLine("Concepto: Servicios");
            Console.WriteLine("Receptor: {0}", p.DescripcionReceptor);
            Console.WriteLine("Descripción: {0}", p.Descripcion);
            Console.WriteLine("Cantidad: {0} {1}", FormatearImporteH21(p.Cantidad), p.Unidad);
            Console.WriteLine("Importe total: $ {0}", FormatearImporteH21(p.ImporteTotal));
            Console.WriteLine("Importe neto: $ {0}", FormatearImporteH21(p.ImporteNeto));
            Console.WriteLine("Moneda: {0}", p.Moneda);
            Console.WriteLine("Cotización: {0}", p.Cotizacion.ToString("0.######", CultureInfo.InvariantCulture));
            Console.WriteLine("Condición de venta: {0}", p.CondicionVenta);
            Console.WriteLine("Fecha comprobante: {0:dd/MM/yyyy}", p.FechaComprobante);
            Console.WriteLine("Período servicio: {0:dd/MM/yyyy} al {1:dd/MM/yyyy}",
                p.FechaServicioDesde, p.FechaServicioHasta);
            Console.WriteLine("Vencimiento pago: {0:dd/MM/yyyy}", p.FechaVencimientoPago);
            Console.WriteLine("Confirmado por: {0}", p.DecididoPor);
            Console.WriteLine("=============================================================");
            Console.WriteLine();
        }

        private static int EjecutarH22()
        {
            Console.WriteLine("Hito: H2.2 - Decisión humana sobre el borrador");
            Console.WriteLine("Modo: LOCAL / SIN ARCA");
            decimal importe = LeerImporteH21();
            string descripcion = LeerTextoH21("Descripcion", "Descripción del servicio: ", 2, 300, false);
            string condicionVenta = LeerTextoH21("CondicionVenta", "Condición de venta [Contado]: ", 1, 80, true);
            if (condicionVenta.Length == 0) condicionVenta = "Contado";

            DateTime ahoraLocal = DateTime.Now;
            var receptor = new ReceptorFacturacion(99, 0, 5, "Consumidor Final", "A CONSUMIDOR FINAL");
            var solicitud = new SolicitudFacturacion(
                Guid.NewGuid(), ahoraLocal, "CONSOLA_PILOTO",
                "LOCAL-" + ahoraLocal.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture) +
                    "-" + Guid.NewGuid().ToString("N").Substring(0, 8),
                "piloto-local", receptor, importe, descripcion, condicionVenta);
            BorradorFactura borrador = BorradorFacturaBuilder.Crear(solicitud, ahoraLocal);
            ValidarInvariantesH21(solicitud, borrador);
            MostrarBorradorH22(borrador);

            Console.WriteLine();
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("DECISIÓN HUMANA");
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("Este borrador todavía NO genera un comprobante fiscal.");
            Console.WriteLine();
            Console.WriteLine("1 - CONFIRMAR BORRADOR");
            Console.WriteLine("2 - RECHAZAR");
            Console.WriteLine("3 - CANCELAR SIN DECISIÓN");
            Console.WriteLine();
            Console.Write("Seleccione: ");
            string seleccion = (ConsolaUnicodeReader.LeerLinea() ?? string.Empty).Trim();
            string accion;
            string motivo = string.Empty;
            if (seleccion == "1") accion = "CONFIRMAR";
            else if (seleccion == "2")
            {
                accion = "RECHAZAR";
                motivo = LeerTextoH21("MotivoRechazo", "Motivo del rechazo: ", 2, 300, false);
            }
            else if (seleccion == "3") accion = "CANCELAR";
            else return InformarFallaH22("La selección debe ser exclusivamente 1, 2 o 3.");

            var servicio = new DecisionBorradorService();
            DecisionBorradorFactura decision = servicio.Decidir(borrador, accion, motivo, DateTime.Now);
            ValidarDecisionH22(borrador, decision);
            MostrarDecisionH22(borrador, decision);
            Console.WriteLine();
            Console.WriteLine("ARCA: NO INVOCADA");
            Console.WriteLine("CAE: NO SOLICITADO");
            Console.WriteLine("QR: NO GENERADO");
            Console.WriteLine("PDF: NO GENERADO");
            Console.WriteLine();
            Console.WriteLine(ResultadoH22Aprobado);
            return 0;
        }

        private static void MostrarBorradorH22(BorradorFactura borrador)
        {
            Console.WriteLine();
            Console.WriteLine("SOLICITUD: VALIDADA");
            Console.WriteLine();
            Console.WriteLine("================ BORRADOR - NO EMITIDO ================");
            Console.WriteLine("Tipo: {0}", borrador.DescripcionTipoComprobante);
            Console.WriteLine("Punto de venta: {0:00000}", borrador.PuntoVenta);
            Console.WriteLine("Número: PENDIENTE DE AUTORIZACIÓN");
            Console.WriteLine("Concepto: Servicios");
            Console.WriteLine("Receptor: {0}", borrador.Receptor.Nombre);
            Console.WriteLine("Descripción: {0}", borrador.Descripcion);
            Console.WriteLine("Cantidad: {0} {1}", FormatearImporteH21(borrador.Cantidad), borrador.Unidad);
            Console.WriteLine("Importe: $ {0}", FormatearImporteH21(borrador.ImporteTotal));
            Console.WriteLine("Moneda: {0}", borrador.Moneda);
            Console.WriteLine("Condición de venta: {0}", borrador.CondicionVenta);
            Console.WriteLine("Fecha propuesta: {0:dd/MM/yyyy}", borrador.FechaEmisionPropuesta);
            Console.WriteLine("Estado: {0}", borrador.Estado);
            Console.WriteLine("========================================================");
        }

        private static void ValidarDecisionH22(
            BorradorFactura borrador, DecisionBorradorFactura decision)
        {
            bool comun = decision != null && decision.IdSolicitud == borrador.IdSolicitud &&
                decision.EstadoAnterior == "BORRADOR" && decision.FechaDecision != default(DateTime) &&
                decision.DecididoPor == "OPERADOR_LOCAL" && NoTienePropiedadH21("NumeroComprobante") &&
                NoTienePropiedadH21("Cae") && NoTienePropiedadH21("CAE") &&
                NoTienePropiedadH21("Qr") && NoTienePropiedadH21("QR") &&
                NoTienePropiedadH21("Pdf") && NoTienePropiedadH21("RutaQr") && NoTienePropiedadH21("RutaPdf");
            bool especifica = decision != null &&
                ((decision.Accion == "CONFIRMAR" && decision.EstadoResultante == "CONFIRMADA" &&
                  borrador.Estado == "CONFIRMADA" && decision.Motivo.Length == 0) ||
                 (decision.Accion == "RECHAZAR" && decision.EstadoResultante == "RECHAZADA" &&
                  borrador.Estado == "RECHAZADA" && !string.IsNullOrWhiteSpace(decision.Motivo)) ||
                 (decision.Accion == "CANCELAR" && decision.EstadoResultante == "BORRADOR" &&
                  borrador.Estado == "BORRADOR" && decision.Motivo.Length == 0));
            if (!comun || !especifica)
                throw new InvalidOperationException("La decisión no cumple las invariantes de H2.2.");
        }

        private static void MostrarDecisionH22(
            BorradorFactura borrador, DecisionBorradorFactura decision)
        {
            Console.WriteLine();
            if (decision.Accion == "CANCELAR")
            {
                Console.WriteLine("DECISIÓN HUMANA: CANCELADA SIN DECISIÓN");
                Console.WriteLine("Estado actual: {0}", borrador.Estado);
                return;
            }

            Console.WriteLine("DECISIÓN HUMANA: {0}", decision.EstadoResultante);
            Console.WriteLine("Estado anterior: {0}", decision.EstadoAnterior);
            Console.WriteLine("Estado nuevo: {0}", borrador.Estado);
            if (decision.Accion == "RECHAZAR") Console.WriteLine("Motivo: {0}", decision.Motivo);
            Console.WriteLine("Decidido por: {0}", decision.DecididoPor);
        }

        private static int EjecutarH21()
        {
            Console.WriteLine("Hito: H2.1 - Solicitud de Facturación + Borrador");
            Console.WriteLine("Modo: LOCAL / SIN ARCA");
            decimal importe = LeerImporteH21();
            string descripcion = LeerTextoH21("Descripcion", "Descripción del servicio: ", 2, 300, false);
            string condicionVenta = LeerTextoH21("CondicionVenta", "Condición de venta [Contado]: ", 1, 80, true);
            if (condicionVenta.Length == 0) condicionVenta = "Contado";

            DateTime ahoraLocal = DateTime.Now;
            var receptor = new ReceptorFacturacion(99, 0, 5, "Consumidor Final", "A CONSUMIDOR FINAL");
            var solicitud = new SolicitudFacturacion(
                Guid.NewGuid(), ahoraLocal, "CONSOLA_PILOTO",
                "LOCAL-" + ahoraLocal.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture) +
                    "-" + Guid.NewGuid().ToString("N").Substring(0, 8),
                "piloto-local", receptor, importe, descripcion, condicionVenta);
            BorradorFactura borrador = BorradorFacturaBuilder.Crear(solicitud, ahoraLocal);
            ValidarInvariantesH21(solicitud, borrador);

            Console.WriteLine();
            Console.WriteLine("SOLICITUD: VALIDADA");
            Console.WriteLine();
            Console.WriteLine("================ BORRADOR - NO EMITIDO ================");
            Console.WriteLine("Tipo: {0}", borrador.DescripcionTipoComprobante);
            Console.WriteLine("Punto de venta: {0:00000}", borrador.PuntoVenta);
            Console.WriteLine("Número: PENDIENTE DE AUTORIZACIÓN");
            Console.WriteLine("Concepto: Servicios");
            Console.WriteLine("Receptor: {0}", borrador.Receptor.Nombre);
            Console.WriteLine("Descripción: {0}", borrador.Descripcion);
            Console.WriteLine("Cantidad: {0} {1}", FormatearImporteH21(borrador.Cantidad), borrador.Unidad);
            Console.WriteLine("Importe: $ {0}", FormatearImporteH21(borrador.ImporteTotal));
            Console.WriteLine("Moneda: {0}", borrador.Moneda);
            Console.WriteLine("Condición de venta: {0}", borrador.CondicionVenta);
            Console.WriteLine("Fecha propuesta: {0:dd/MM/yyyy}", borrador.FechaEmisionPropuesta);
            Console.WriteLine("Estado: {0}", borrador.Estado);
            Console.WriteLine("========================================================");
            Console.WriteLine();
            Console.WriteLine("ARCA: NO INVOCADA");
            Console.WriteLine("CAE: NO SOLICITADO");
            Console.WriteLine("QR: NO GENERADO");
            Console.WriteLine("PDF: NO GENERADO");
            Console.WriteLine();
            Console.WriteLine(ResultadoH21Aprobado);
            return 0;
        }

        private static decimal LeerImporteH21()
        {
            Console.Write("Importe total: ");
            string valor = (ConsolaUnicodeReader.LeerLinea() ?? string.Empty).Trim();
            if (!Regex.IsMatch(valor, "^[0-9]+([,.][0-9]{1,2})?$"))
                throw new InvalidOperationException("El importe debe ser positivo, sin separadores de miles y con hasta dos decimales.");
            decimal importe;
            if (!decimal.TryParse(valor.Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out importe) || importe <= 0m)
                throw new InvalidOperationException("El importe total debe ser mayor que cero.");
            return importe;
        }

        private static string LeerTextoH21(string nombreCampo, string etiqueta, int minimo, int maximo, bool permitirVacio)
        {
            Console.Write(etiqueta);
            string valor = TextoFacturacionNormalizer.Normalizar(nombreCampo, ConsolaUnicodeReader.LeerLinea() ?? string.Empty);
            if (permitirVacio && valor.Length == 0) return string.Empty;
            if (valor.Length < minimo || valor.Length > maximo)
                throw new InvalidOperationException(string.Format(
                    "El dato ingresado debe tener entre {0} y {1} caracteres.", minimo, maximo));
            return valor;
        }

        private static void ValidarInvariantesH21(SolicitudFacturacion solicitud, BorradorFactura borrador)
        {
            DateTime fecha = borrador.FechaEmisionPropuesta;
            bool valido = borrador.IdSolicitud == solicitud.IdSolicitud && borrador.Estado == "BORRADOR" &&
                borrador.PuntoVenta == 4 && borrador.TipoComprobante == 11 && borrador.Concepto == 2 &&
                borrador.Receptor == solicitud.Receptor && borrador.Receptor.TipoDocumento == 99 &&
                borrador.Receptor.NumeroDocumento == 0 && borrador.Receptor.CondicionIvaId == 5 &&
                borrador.ImporteTotal == solicitud.ImporteTotal && borrador.ImporteNeto == solicitud.ImporteTotal &&
                borrador.ImporteNoGravado == 0m && borrador.ImporteExento == 0m &&
                borrador.ImporteTributos == 0m && borrador.ImporteIva == 0m &&
                borrador.Moneda == "PES" && borrador.Cotizacion == 1m &&
                borrador.Cantidad == 1m && borrador.Unidad == "Servicio" &&
                borrador.FechaServicioDesde == fecha && borrador.FechaServicioHasta == fecha &&
                borrador.FechaVencimientoPago == fecha && borrador.Descripcion == solicitud.Descripcion &&
                borrador.CondicionVenta == solicitud.CondicionVenta && NoTienePropiedadH21("NumeroComprobante") &&
                NoTienePropiedadH21("Cae") && NoTienePropiedadH21("CAE") && NoTienePropiedadH21("Qr") &&
                NoTienePropiedadH21("QR") && NoTienePropiedadH21("Pdf") &&
                NoTienePropiedadH21("RutaQr") && NoTienePropiedadH21("RutaPdf");
            if (!valido) throw new InvalidOperationException("El borrador no cumple las invariantes de H2.1.");
        }

        private static bool NoTienePropiedadH21(string nombre)
        {
            return typeof(BorradorFactura).GetProperty(nombre) == null;
        }

        private static string FormatearImporteH21(decimal valor)
        {
            var formato = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
            formato.NumberDecimalSeparator = ","; formato.NumberGroupSeparator = ".";
            return valor.ToString("N2", formato);
        }

        private static int EjecutarH14()
        {
            Console.WriteLine("Ambiente: HOMOLOGACION");
            Console.WriteLine("Servicio: WSFEv1");
            Console.WriteLine("Endpoint: {0}", Wsfev1HomologacionClient.Endpoint);
            Console.WriteLine("Método: FEDummy");

            var cliente = new Wsfev1HomologacionClient();
            FedummyResult resultado = cliente.Fedummy();

            Console.WriteLine("Conexión WSFEv1: OK");
            Console.WriteLine("AppServer: {0}", resultado.AppServer);
            Console.WriteLine("DbServer: {0}", resultado.DbServer);
            Console.WriteLine("AuthServer: {0}", resultado.AuthServer);
            Console.WriteLine();
            Console.WriteLine(ResultadoH14Aprobado);
            return 0;
        }

        private static int EjecutarH15b()
        {
            Console.Write("Ruta del archivo PFX: ");
            string rutaPfx = ConsolaUnicodeReader.LeerLinea();

            if (string.IsNullOrWhiteSpace(rutaPfx))
            {
                return InformarFallaH15b("La ruta del archivo PFX es obligatoria.");
            }

            rutaPfx = rutaPfx.Trim().Trim('"');

            if (!File.Exists(rutaPfx))
            {
                return InformarFallaH15b("El archivo PFX indicado no existe.");
            }

            Console.Write("Contraseña del PFX: ");

            using (SecureString contraseña = LeerContraseña())
            {
                X509Certificate2 certificado;

                try
                {
                    const X509KeyStorageFlags opciones = X509KeyStorageFlags.EphemeralKeySet;
                    certificado = new X509Certificate2(rutaPfx, contraseña, opciones);
                }
                catch (CryptographicException)
                {
                    return InformarFallaH15b(
                        "No se pudo abrir el PFX. Verifique que el archivo sea válido y que la contraseña sea correcta.");
                }

                using (certificado)
                {
                    ValidarCertificado(certificado);
                    long cuit = ObtenerCuitDesdeCertificado(certificado);

                    DateTimeOffset ahora = DateTimeOffset.Now;
                    uint uniqueId = ObtenerUniqueId(ahora);
                    string generationTime = FormatearFecha(ahora.AddMinutes(-10));
                    string expirationTime = FormatearFecha(ahora.AddMinutes(10));
                    byte[] xmlTra = GenerarXmlTra(uniqueId, generationTime, expirationTime);
                    string cmsBase64 = FirmarCms(xmlTra, certificado);
                    ValidarCms(cmsBase64, xmlTra, certificado);

                    Console.WriteLine();
                    Console.WriteLine("Ambiente: HOMOLOGACION");

                    var clienteWsaa = new WsaaHomologacionClient();
                    string loginTicketResponseXml = clienteWsaa.LoginCms(cmsBase64);
                    LoginTicketValidado ticket = ValidarLoginTicketResponse(loginTicketResponseXml);

                    Console.WriteLine("Servicio: WSFEv1");
                    Console.WriteLine("Metodo: FEParamGetTiposCbte");
                    Console.WriteLine("LoginCms: OK");
                    Console.WriteLine("Token: RECIBIDO");
                    Console.WriteLine("Sign: RECIBIDO");
                    Console.WriteLine("CUIT desde certificado: VALIDADA");

                    var clienteWsfev1 = new Wsfev1HomologacionClient();
                    TiposComprobanteConsultaResult consulta = clienteWsfev1.FeParamGetTiposCbte(
                        ticket.Token,
                        ticket.Sign,
                        cuit);

                    Console.WriteLine("Conexion WSFEv1: OK");

                    if (consulta.Errores.Length > 0)
                    {
                        foreach (WsfeMensaje error in consulta.Errores)
                        {
                            Console.WriteLine(
                                "Error WSFEv1: {0} - {1}",
                                error.Codigo,
                                SanitizarMensaje(error.Mensaje));
                        }

                        return InformarFallaH15b("WSFEv1 devolvió errores funcionales.");
                    }

                    if (consulta.TiposComprobante.Length == 0)
                    {
                        return InformarFallaH15b(
                            "WSFEv1 no devolvió ningún tipo de comprobante válido.");
                    }

                    Console.WriteLine(
                        "Tipos de comprobante recibidos: {0}",
                        consulta.TiposComprobante.Length);
                    Console.WriteLine();
                    Console.WriteLine(ResultadoH15bAprobado);
                    return 0;
                }
            }
        }

        private static int EjecutarH16()
        {
            Console.Write("Ruta del archivo PFX: ");
            string rutaPfx = ConsolaUnicodeReader.LeerLinea();

            if (string.IsNullOrWhiteSpace(rutaPfx))
            {
                return InformarFallaH16("La ruta del archivo PFX es obligatoria.");
            }

            rutaPfx = rutaPfx.Trim().Trim('"');

            if (!File.Exists(rutaPfx))
            {
                return InformarFallaH16("El archivo PFX indicado no existe.");
            }

            Console.Write("Contraseña del PFX: ");

            using (SecureString contraseña = LeerContraseña())
            {
                X509Certificate2 certificado;

                try
                {
                    const X509KeyStorageFlags opciones = X509KeyStorageFlags.EphemeralKeySet;
                    certificado = new X509Certificate2(rutaPfx, contraseña, opciones);
                }
                catch (CryptographicException)
                {
                    return InformarFallaH16(
                        "No se pudo abrir el PFX. Verifique que el archivo sea válido y que la contraseña sea correcta.");
                }

                using (certificado)
                {
                    ValidarCertificado(certificado);
                    long cuit = ObtenerCuitDesdeCertificado(certificado);

                    DateTimeOffset ahora = DateTimeOffset.Now;
                    uint uniqueId = ObtenerUniqueId(ahora);
                    string generationTime = FormatearFecha(ahora.AddMinutes(-10));
                    string expirationTime = FormatearFecha(ahora.AddMinutes(10));
                    byte[] xmlTra = GenerarXmlTra(uniqueId, generationTime, expirationTime);
                    string cmsBase64 = FirmarCms(xmlTra, certificado);
                    ValidarCms(cmsBase64, xmlTra, certificado);

                    Console.WriteLine();
                    Console.WriteLine("Ambiente: HOMOLOGACION");
                    Console.WriteLine("Servicio WSAA: {0}", Servicio);

                    var clienteWsaa = new WsaaHomologacionClient();
                    string loginTicketResponseXml = clienteWsaa.LoginCms(cmsBase64);
                    LoginTicketValidado ticket = ValidarLoginTicketResponse(loginTicketResponseXml);

                    Console.WriteLine("LoginCms: OK");
                    Console.WriteLine("Token: RECIBIDO");
                    Console.WriteLine("Sign: RECIBIDO");
                    Console.WriteLine("CUIT desde certificado: VALIDADA");
                    Console.WriteLine("Servicio: WSFEv1");

                    var clienteWsfev1 = new Wsfev1HomologacionClient();
                    TiposComprobanteConsultaResult tipos = clienteWsfev1.FeParamGetTiposCbte(
                        ticket.Token,
                        ticket.Sign,
                        cuit);

                    foreach (WsfeMensaje evento in tipos.Eventos)
                    {
                        Console.WriteLine(
                            "Evento WSFEv1: {0} - {1}",
                            evento.Codigo,
                            SanitizarMensaje(evento.Mensaje));
                    }

                    if (tipos.Errores.Length > 0)
                    {
                        foreach (WsfeMensaje error in tipos.Errores)
                        {
                            Console.WriteLine(
                                "Error WSFEv1: {0} - {1}",
                                error.Codigo,
                                SanitizarMensaje(error.Mensaje));
                        }

                        return InformarFallaH16(
                            "FEParamGetTiposCbte devolvió errores funcionales.");
                    }

                    bool facturaCHabilitada = false;

                    foreach (TipoComprobante tipo in tipos.TiposComprobante)
                    {
                        if (tipo.Id == TipoComprobanteH16)
                        {
                            facturaCHabilitada = true;
                            break;
                        }
                    }

                    Console.WriteLine(
                        "Tipo 11 Factura C: {0}",
                        facturaCHabilitada ? "HABILITADO" : "NO HABILITADO");

                    if (!facturaCHabilitada)
                    {
                        return InformarFallaH16(
                            "FEParamGetTiposCbte no informó el tipo de comprobante 11.");
                    }

                    Console.WriteLine("Metodo: FECompUltimoAutorizado");
                    Console.WriteLine("Punto de venta consultado: {0}", PuntoVentaH16);
                    Console.WriteLine(
                        "Tipo de comprobante consultado: {0}",
                        TipoComprobanteH16);

                    UltimoAutorizadoConsultaResult ultimo =
                        clienteWsfev1.FeCompUltimoAutorizado(
                            ticket.Token,
                            ticket.Sign,
                            cuit,
                            PuntoVentaH16,
                            TipoComprobanteH16);

                    Console.WriteLine("Conexion WSFEv1: OK");

                    foreach (WsfeMensaje evento in ultimo.Eventos)
                    {
                        Console.WriteLine(
                            "Evento WSFEv1: {0} - {1}",
                            evento.Codigo,
                            SanitizarMensaje(evento.Mensaje));
                    }

                    if (ultimo.Errores.Length > 0)
                    {
                        bool puntoVentaNoHabilitado = false;

                        foreach (WsfeMensaje error in ultimo.Errores)
                        {
                            Console.WriteLine(
                                "Error WSFEv1: {0} - {1}",
                                error.Codigo,
                                SanitizarMensaje(error.Mensaje));

                            if (error.Codigo == 11002)
                            {
                                puntoVentaNoHabilitado = true;
                            }
                        }

                        return InformarFallaH16(
                            puntoVentaNoHabilitado
                                ? "ARCA informó que el punto de venta no está habilitado en WSFEv1 (11002)."
                                : "FECompUltimoAutorizado devolvió errores funcionales.");
                    }

                    if (!ultimo.PuntoVenta.HasValue
                        || ultimo.PuntoVenta.Value != PuntoVentaH16)
                    {
                        throw new Wsfev1InvalidResponseException(
                            "FECompUltimoAutorizado no confirmó el punto de venta solicitado.");
                    }

                    if (!ultimo.TipoComprobante.HasValue
                        || ultimo.TipoComprobante.Value != TipoComprobanteH16)
                    {
                        throw new Wsfev1InvalidResponseException(
                            "FECompUltimoAutorizado no confirmó el tipo de comprobante solicitado.");
                    }

                    Console.WriteLine(
                        "Ultimo comprobante informado: {0}",
                        ultimo.NumeroComprobante.HasValue
                            ? ultimo.NumeroComprobante.Value.ToString(CultureInfo.InvariantCulture)
                            : "NO INFORMADO");
                    Console.WriteLine();
                    Console.WriteLine(ResultadoH16Aprobado);
                    return 0;
                }
            }
        }

        private static int EjecutarH17()
        {
            Console.Write("Ruta del archivo PFX: ");
            string rutaPfx = ConsolaUnicodeReader.LeerLinea();
            if (string.IsNullOrWhiteSpace(rutaPfx)) return InformarFallaH17("La ruta del archivo PFX es obligatoria.");
            rutaPfx = rutaPfx.Trim().Trim('"');
            if (!File.Exists(rutaPfx)) return InformarFallaH17("El archivo PFX indicado no existe.");

            Console.Write("Contraseña del PFX: ");
            using (SecureString contraseña = LeerContraseña())
            {
                X509Certificate2 certificado;
                try
                {
                    certificado = new X509Certificate2(rutaPfx, contraseña, X509KeyStorageFlags.EphemeralKeySet);
                }
                catch (CryptographicException)
                {
                    return InformarFallaH17("No se pudo abrir el PFX. Verifique archivo y contraseña.");
                }

                using (certificado)
                {
                    ValidarCertificado(certificado);
                    long cuit = ObtenerCuitDesdeCertificado(certificado);
                    DateTimeOffset ahora = DateTimeOffset.Now;
                    byte[] tra = GenerarXmlTra(ObtenerUniqueId(ahora),
                        FormatearFecha(ahora.AddMinutes(-10)), FormatearFecha(ahora.AddMinutes(10)));
                    string cms = FirmarCms(tra, certificado);
                    ValidarCms(cms, tra, certificado);

                    Console.WriteLine();
                    Console.WriteLine("Ambiente: HOMOLOGACION");
                    Console.WriteLine("Servicio WSAA: {0}", Servicio);
                    var wsaa = new WsaaHomologacionClient();
                    LoginTicketValidado ticket = ValidarLoginTicketResponse(wsaa.LoginCms(cms));
                    Console.WriteLine("LoginCms: OK");
                    Console.WriteLine("Token: RECIBIDO");
                    Console.WriteLine("Sign: RECIBIDO");
                    Console.WriteLine("CUIT desde certificado: VALIDADA");

                    var wsfe = new Wsfev1HomologacionClient();
                    TiposComprobanteConsultaResult tipos = wsfe.FeParamGetTiposCbte(ticket.Token, ticket.Sign, cuit);
                    ImprimirMensajes("Evento", tipos.Eventos);
                    ImprimirMensajes("Error", tipos.Errores);
                    if (tipos.Errores.Length > 0 || !ContieneTipoComprobante(tipos, TipoComprobanteH17))
                        return InformarFallaH17("Factura C no está habilitada o su consulta devolvió errores.");
                    Console.WriteLine("Tipo 11 Factura C: HABILITADO");

                    CondicionesIvaReceptorConsultaResult condiciones =
                        wsfe.FeParamGetCondicionIvaReceptor(ticket.Token, ticket.Sign, cuit, "C");
                    ImprimirMensajes("Evento", condiciones.Eventos);
                    ImprimirMensajes("Error", condiciones.Errores);
                    if (condiciones.Errores.Length > 0 || !ContieneCondicionIva(condiciones, CondicionIvaReceptorH17, "C"))
                        return InformarFallaH17("La condición IVA 5 no está habilitada para comprobantes clase C.");
                    Console.WriteLine("Condicion IVA receptor 5 / clase C: HABILITADA");

                    UltimoAutorizadoConsultaResult ultimo = wsfe.FeCompUltimoAutorizado(
                        ticket.Token, ticket.Sign, cuit, PuntoVentaH17, TipoComprobanteH17);
                    ImprimirMensajes("Evento", ultimo.Eventos);
                    ImprimirMensajes("Error", ultimo.Errores);
                    if (ultimo.Errores.Length > 0 || !ultimo.PuntoVenta.HasValue || ultimo.PuntoVenta.Value != PuntoVentaH17 ||
                        !ultimo.TipoComprobante.HasValue || ultimo.TipoComprobante.Value != TipoComprobanteH17 ||
                        !ultimo.NumeroComprobante.HasValue || ultimo.NumeroComprobante.Value < 0)
                        return InformarFallaH17("FECompUltimoAutorizado devolvió un resultado inválido o incompleto.");
                    if (ultimo.NumeroComprobante.Value == long.MaxValue)
                        return InformarFallaH17("No puede calcularse el próximo número sin overflow.");

                    long numeroNuevo = checked(ultimo.NumeroComprobante.Value + 1);
                    string fecha = DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
                    var solicitud = new FeCaeSolicitud
                    {
                        PuntoVenta = PuntoVentaH17, TipoComprobante = TipoComprobanteH17,
                        Concepto = 2, DocTipo = 99, DocNro = 0,
                        CondicionIvaReceptorId = CondicionIvaReceptorH17,
                        NumeroComprobante = numeroNuevo, Fecha = fecha,
                        ImporteTotal = 100.00m, ImporteNoGravado = 0.00m, ImporteNeto = 100.00m,
                        ImporteExento = 0.00m, ImporteTributos = 0.00m, ImporteIva = 0.00m,
                        FechaServicioDesde = fecha, FechaServicioHasta = fecha,
                        FechaVencimientoPago = fecha, Moneda = "PES", CotizacionMoneda = 1m
                    };

                    MostrarResumenH17(solicitud);
                    Console.WriteLine();
                    Console.WriteLine("ADVERTENCIA: se solicitará un CAE real exclusivamente en HOMOLOGACION.");
                    Console.Write("Para continuar escriba exactamente EMITIR: ");
                    if (!string.Equals(ConsolaUnicodeReader.LeerLinea(), "EMITIR", StringComparison.Ordinal))
                    {
                        Console.WriteLine("H1.7 fue cancelado por el usuario. No se llamó a FECAESolicitar.");
                        return 1;
                    }

                    try
                    {
                        FeCaeResultado resultado = wsfe.FeCaeSolicitar(ticket.Token, ticket.Sign, cuit, solicitud);
                        return EvaluarCae(resultado, solicitud);
                    }
                    catch (Wsfev1TransportException ex)
                    {
                        return RecuperarEmisionIndeterminada(wsfe, ticket, cuit, solicitud,
                            "La solicitud quedó indeterminada por una falla de transporte", ex.Message);
                    }
                    catch (Wsfev1InvalidResponseException ex)
                    {
                        return RecuperarEmisionIndeterminada(wsfe, ticket, cuit, solicitud,
                            "La respuesta a la solicitud fue inválida y el resultado quedó indeterminado", ex.Message);
                    }
                }
            }
        }

        private static int EjecutarH19B()
        {
            Console.Write("Ruta del archivo PFX: ");
            string rutaPfx = ConsolaUnicodeReader.LeerLinea();
            if (string.IsNullOrWhiteSpace(rutaPfx)) return InformarFallaH19B("La ruta del archivo PFX es obligatoria.");
            rutaPfx = rutaPfx.Trim().Trim('"');
            if (!File.Exists(rutaPfx)) return InformarFallaH19B("El archivo PFX indicado no existe.");

            Console.Write("Contraseña del PFX: ");
            using (SecureString contraseña = LeerContraseña())
            {
                X509Certificate2 certificado;
                try
                {
                    certificado = new X509Certificate2(rutaPfx, contraseña, X509KeyStorageFlags.EphemeralKeySet);
                }
                catch (CryptographicException)
                {
                    return InformarFallaH19B("No se pudo abrir el PFX. Verifique archivo y contraseña.");
                }

                using (certificado)
                {
                    ValidarCertificado(certificado);
                    long cuit = ObtenerCuitDesdeCertificado(certificado);
                    DateTimeOffset ahora = DateTimeOffset.Now;
                    byte[] tra = GenerarXmlTra(ObtenerUniqueId(ahora),
                        FormatearFecha(ahora.AddMinutes(-10)), FormatearFecha(ahora.AddMinutes(10)));
                    string cms = FirmarCms(tra, certificado);
                    ValidarCms(cms, tra, certificado);

                    Console.WriteLine();
                    Console.WriteLine("Ambiente: HOMOLOGACION");
                    Console.WriteLine("Hito: H1.9B - PDF Factura C");
                    var wsaa = new WsaaHomologacionClient();
                    LoginTicketValidado ticket = ValidarLoginTicketResponse(wsaa.LoginCms(cms));
                    var wsfe = new Wsfev1HomologacionClient();
                    ComprobanteConsultaResult consulta = wsfe.FeCompConsultar(
                        ticket.Token, ticket.Sign, cuit,
                        TipoComprobanteH19B, NumeroComprobanteH19B, PuntoVentaH19B);
                    ImprimirMensajes("Evento", consulta.Eventos);
                    ImprimirMensajes("Error", consulta.Errores);
                    if (consulta.Comprobante == null)
                        return InformarFallaH19B("FECompConsultar no devolvió el comprobante solicitado.");

                    ComprobanteConsultado c = consulta.Comprobante;
                    ImprimirMensajes("Observacion", c.Observaciones);
                    bool fiscalValido = consulta.Errores.Length == 0 &&
                        c.PuntoVenta == PuntoVentaH19B && c.TipoComprobante == TipoComprobanteH19B &&
                        c.CbteDesde == NumeroComprobanteH19B && c.CbteHasta == NumeroComprobanteH19B &&
                        c.Concepto == 2 && c.DocTipo == 99 && c.DocNro == 0 && c.Fecha == "20260814" &&
                        c.ImporteTotal == 100m && c.ImporteNeto == 100m && c.ImporteNoGravado == 0m &&
                        c.ImporteExento == 0m && c.ImporteTributos == 0m && c.ImporteIva == 0m &&
                        c.Moneda == "PES" && c.Cotizacion == 1m && c.Resultado == "A" &&
                        c.EmisionTipo == "CAE" && EsCodigoAutorizacionValido(c.CodigoAutorizacion) &&
                        EsFechaValida(c.FechaVencimiento, "yyyyMMdd") &&
                        c.FechaServicioDesde == "20260814" && c.FechaServicioHasta == "20260814" &&
                        c.FechaVencimientoPago == "20260814";
                    if (!fiscalValido)
                        return InformarFallaH19B("Los datos fiscales recuperados contradicen el comprobante validado.");
                    Console.WriteLine("Comprobante ARCA: VALIDADO");

                    string razonSocial = LeerTextoPiloto("Razón social del emisor: ", 2, 150, false);
                    string domicilio = LeerTextoPiloto("Domicilio comercial: ", 2, 200, false);
                    string ingresosBrutos = LeerTextoPiloto(
                        "Ingresos Brutos / Convenio Multilateral / condición: ", 1, 120, false);
                    DateTime inicioActividades = LeerFechaPiloto(
                        "Fecha de inicio de actividades (dd/MM/yyyy): ");
                    Console.WriteLine("Datos del emisor: VALIDADOS");
                    string descripcion = LeerTextoPiloto("Descripción del servicio: ", 2, 300, false);
                    string condicionVenta = LeerTextoPiloto("Condición de venta [Contado]: ", 1, 80, true);
                    if (string.IsNullOrEmpty(condicionVenta)) condicionVenta = "Contado";
                    Console.WriteLine("Detalle comercial: VALIDADO");

                    string baseSalida = AppDomain.CurrentDomain.BaseDirectory;
                    string rutaQr = Path.Combine(baseSalida, "Salida", "H1.9A",
                        "QR_FacturaC_PV00004_00000001.png");
                    var datosQr = new ArcaQrData
                    {
                        FechaComprobante = c.Fecha, CuitEmisor = cuit,
                        PuntoVenta = c.PuntoVenta, TipoComprobante = c.TipoComprobante,
                        NumeroComprobante = c.CbteDesde, Importe = c.ImporteTotal,
                        Moneda = c.Moneda, Cotizacion = c.Cotizacion,
                        TipoDocumentoReceptor = c.DocTipo, NumeroDocumentoReceptor = c.DocNro,
                        EmisionTipo = c.EmisionTipo, CodigoAutorizacion = c.CodigoAutorizacion
                    };
                    ArcaQrGenerator.Generar(datosQr, rutaQr);
                    Console.WriteLine("QR fiscal: VALIDADO");

                    var datosPdf = new FacturaPdfData
                    {
                        RazonSocial = razonSocial, DomicilioComercial = domicilio,
                        IngresosBrutos = ingresosBrutos, FechaInicioActividades = inicioActividades,
                        CuitEmisor = cuit, PuntoVenta = c.PuntoVenta,
                        TipoComprobante = c.TipoComprobante, NumeroComprobante = c.CbteDesde,
                        FechaEmision = ParsearFechaArca(c.Fecha, "fecha de emisión"),
                        FechaServicioDesde = ParsearFechaArca(c.FechaServicioDesde, "inicio del servicio"),
                        FechaServicioHasta = ParsearFechaArca(c.FechaServicioHasta, "fin del servicio"),
                        FechaVencimientoPago = ParsearFechaArca(c.FechaVencimientoPago, "vencimiento de pago"),
                        CondicionVenta = condicionVenta, DescripcionServicio = descripcion,
                        ImporteNeto = c.ImporteNeto, ImporteTributos = c.ImporteTributos,
                        ImporteTotal = c.ImporteTotal,
                        IvaContenidoTransparencia = 0m,
                        OtrosImpuestosNacionalesIndirectos = 0m,
                        Cae = c.CodigoAutorizacion,
                        VencimientoCae = ParsearFechaArca(c.FechaVencimiento, "vencimiento del CAE"),
                        RutaQrPng = rutaQr
                    };
                    string rutaPdf = Path.Combine(baseSalida, "Salida", "H1.9B",
                        "FacturaC_HOMO_PV00004_00000001.pdf");
                    FacturaPdfGenerator.Generar(datosPdf, rutaPdf);
                    Console.WriteLine("PDF Mdoc: GENERADO");
                    Console.WriteLine("PDF estructura: VALIDADA");
                    Console.WriteLine("Archivo: {0}", Path.GetFullPath(rutaPdf));
                    Console.WriteLine();
                    Console.WriteLine(ResultadoH19BAprobado);
                    return 0;
                }
            }
        }

        private static int EjecutarH19A()
        {
            Console.Write("Ruta del archivo PFX: ");
            string rutaPfx = ConsolaUnicodeReader.LeerLinea();
            if (string.IsNullOrWhiteSpace(rutaPfx))
                return InformarFallaH19A("La ruta del archivo PFX es obligatoria.");
            rutaPfx = rutaPfx.Trim().Trim('"');
            if (!File.Exists(rutaPfx))
                return InformarFallaH19A("El archivo PFX indicado no existe.");

            Console.Write("Contraseña del PFX: ");
            using (SecureString contraseña = LeerContraseña())
            {
                X509Certificate2 certificado;
                try
                {
                    certificado = new X509Certificate2(
                        rutaPfx, contraseña, X509KeyStorageFlags.EphemeralKeySet);
                }
                catch (CryptographicException)
                {
                    return InformarFallaH19A(
                        "No se pudo abrir el PFX. Verifique archivo y contraseña.");
                }

                using (certificado)
                {
                    ValidarCertificado(certificado);
                    long cuit = ObtenerCuitDesdeCertificado(certificado);
                    DateTimeOffset ahora = DateTimeOffset.Now;
                    byte[] tra = GenerarXmlTra(
                        ObtenerUniqueId(ahora),
                        FormatearFecha(ahora.AddMinutes(-10)),
                        FormatearFecha(ahora.AddMinutes(10)));
                    string cms = FirmarCms(tra, certificado);
                    ValidarCms(cms, tra, certificado);

                    Console.WriteLine();
                    Console.WriteLine("Ambiente: HOMOLOGACION");
                    Console.WriteLine("Hito: H1.9A - QR fiscal ARCA");
                    var wsaa = new WsaaHomologacionClient();
                    LoginTicketValidado ticket = ValidarLoginTicketResponse(wsaa.LoginCms(cms));
                    Console.WriteLine("Servicio: WSFEv1");
                    Console.WriteLine("Metodo: FECompConsultar");

                    var wsfe = new Wsfev1HomologacionClient();
                    ComprobanteConsultaResult consulta = wsfe.FeCompConsultar(
                        ticket.Token, ticket.Sign, cuit,
                        TipoComprobanteH19A, NumeroComprobanteH19A, PuntoVentaH19A);
                    ImprimirMensajes("Evento", consulta.Eventos);
                    ImprimirMensajes("Error", consulta.Errores);
                    if (consulta.Comprobante == null)
                        return InformarFallaH19A("FECompConsultar no devolvió el comprobante solicitado.");

                    ComprobanteConsultado c = consulta.Comprobante;
                    ImprimirMensajes("Observacion", c.Observaciones);
                    bool comprobanteValido = consulta.Errores.Length == 0 &&
                        c.PuntoVenta == PuntoVentaH19A && c.TipoComprobante == TipoComprobanteH19A &&
                        c.CbteDesde == NumeroComprobanteH19A && c.CbteHasta == NumeroComprobanteH19A &&
                        c.Concepto == 2 && c.DocTipo == 99 && c.DocNro == 0 &&
                        string.Equals(c.Fecha, "20260814", StringComparison.Ordinal) &&
                        c.ImporteTotal == 100.00m && string.Equals(c.Moneda, "PES", StringComparison.Ordinal) &&
                        c.Cotizacion == 1m && string.Equals(c.Resultado, "A", StringComparison.Ordinal) &&
                        string.Equals(c.EmisionTipo, "CAE", StringComparison.Ordinal) &&
                        EsCodigoAutorizacionValido(c.CodigoAutorizacion) &&
                        EsFechaValida(c.FechaVencimiento, "yyyyMMdd");
                    if (!comprobanteValido)
                        return InformarFallaH19A(
                            "El comprobante recuperado no coincide inequívocamente con H1.7/H1.8.");

                    string rutaPng = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "Salida", "H1.9A", "QR_FacturaC_PV00004_00000001.png");
                    var datosQr = new ArcaQrData
                    {
                        FechaComprobante = c.Fecha,
                        CuitEmisor = cuit,
                        PuntoVenta = c.PuntoVenta,
                        TipoComprobante = c.TipoComprobante,
                        NumeroComprobante = c.CbteDesde,
                        Importe = c.ImporteTotal,
                        Moneda = c.Moneda,
                        Cotizacion = c.Cotizacion,
                        TipoDocumentoReceptor = c.DocTipo,
                        NumeroDocumentoReceptor = c.DocNro,
                        EmisionTipo = c.EmisionTipo,
                        CodigoAutorizacion = c.CodigoAutorizacion
                    };

                    ArcaQrResult qr = ArcaQrGenerator.Generar(datosQr, rutaPng);
                    Console.WriteLine("Comprobante: PV {0} / Tipo {1} / Numero {2}",
                        c.PuntoVenta, c.TipoComprobante, c.CbteDesde);
                    Console.WriteLine("Fecha: {0}", qr.FechaRfc3339);
                    Console.WriteLine("Importe: {0}", c.ImporteTotal.ToString("0.00", CultureInfo.InvariantCulture));
                    Console.WriteLine("Moneda: {0}", c.Moneda);
                    Console.WriteLine("Cotizacion: {0}", c.Cotizacion.ToString("0.######", CultureInfo.InvariantCulture));
                    Console.WriteLine("Tipo autorizacion QR: {0}", qr.TipoCodigoAutorizacion);
                    Console.WriteLine("CAE: VALIDADO");
                    Console.WriteLine("Payload JSON QR: VALIDADO");
                    Console.WriteLine("Base64 QR: VALIDADO");
                    Console.WriteLine("URL QR: CONSTRUIDA");
                    Console.WriteLine("PNG QR: {0}", qr.RutaPng);
                    Console.WriteLine();
                    Console.WriteLine(ResultadoH19AAprobado);
                    return 0;
                }
            }
        }

        private static int EjecutarH18()
        {
            Console.Write("Ruta del archivo PFX: ");
            string rutaPfx = ConsolaUnicodeReader.LeerLinea();
            if (string.IsNullOrWhiteSpace(rutaPfx))
                return InformarFallaH18("La ruta del archivo PFX es obligatoria.");

            rutaPfx = rutaPfx.Trim().Trim('"');
            if (!File.Exists(rutaPfx))
                return InformarFallaH18("El archivo PFX indicado no existe.");

            Console.Write("Contraseña del PFX: ");
            using (SecureString contraseña = LeerContraseña())
            {
                X509Certificate2 certificado;
                try
                {
                    certificado = new X509Certificate2(
                        rutaPfx, contraseña, X509KeyStorageFlags.EphemeralKeySet);
                }
                catch (CryptographicException)
                {
                    return InformarFallaH18(
                        "No se pudo abrir el PFX. Verifique archivo y contraseña.");
                }

                using (certificado)
                {
                    ValidarCertificado(certificado);
                    long cuit = ObtenerCuitDesdeCertificado(certificado);
                    DateTimeOffset ahora = DateTimeOffset.Now;
                    byte[] tra = GenerarXmlTra(
                        ObtenerUniqueId(ahora),
                        FormatearFecha(ahora.AddMinutes(-10)),
                        FormatearFecha(ahora.AddMinutes(10)));
                    string cms = FirmarCms(tra, certificado);
                    ValidarCms(cms, tra, certificado);

                    Console.WriteLine();
                    Console.WriteLine("Ambiente: HOMOLOGACION");
                    Console.WriteLine("Servicio WSAA: {0}", Servicio);
                    var wsaa = new WsaaHomologacionClient();
                    LoginTicketValidado ticket = ValidarLoginTicketResponse(wsaa.LoginCms(cms));
                    Console.WriteLine("LoginCms: OK");
                    Console.WriteLine("Token: RECIBIDO");
                    Console.WriteLine("Sign: RECIBIDO");
                    Console.WriteLine("CUIT desde certificado: VALIDADA");
                    Console.WriteLine("Servicio: WSFEv1");

                    var wsfe = new Wsfev1HomologacionClient();
                    UltimoAutorizadoConsultaResult ultimo = wsfe.FeCompUltimoAutorizado(
                        ticket.Token, ticket.Sign, cuit,
                        PuntoVentaH18, TipoComprobanteH18);
                    ImprimirMensajes("Evento", ultimo.Eventos);
                    ImprimirMensajes("Error", ultimo.Errores);

                    if (ultimo.Errores.Length > 0 ||
                        !ultimo.PuntoVenta.HasValue || ultimo.PuntoVenta.Value != PuntoVentaH18 ||
                        !ultimo.TipoComprobante.HasValue || ultimo.TipoComprobante.Value != TipoComprobanteH18 ||
                        !ultimo.NumeroComprobante.HasValue)
                    {
                        return InformarFallaH18(
                            "FECompUltimoAutorizado devolvió un resultado inválido o incompleto.");
                    }

                    Console.WriteLine("Ultimo comprobante autorizado: {0}",
                        ultimo.NumeroComprobante.Value.ToString(CultureInfo.InvariantCulture));
                    if (ultimo.NumeroComprobante.Value < NumeroComprobanteH18)
                        return InformarFallaH18("El último comprobante autorizado es menor que el número a consultar.");

                    Console.WriteLine("Metodo: FECompConsultar");
                    Console.WriteLine("Punto de venta: {0}", PuntoVentaH18);
                    Console.WriteLine("Tipo de comprobante: {0} - Factura C", TipoComprobanteH18);
                    Console.WriteLine("Numero consultado: {0}", NumeroComprobanteH18);

                    ComprobanteConsultaResult consulta = wsfe.FeCompConsultar(
                        ticket.Token, ticket.Sign, cuit,
                        TipoComprobanteH18, NumeroComprobanteH18, PuntoVentaH18);
                    ImprimirMensajes("Evento", consulta.Eventos);
                    ImprimirMensajes("Error", consulta.Errores);

                    if (consulta.Comprobante == null)
                        return InformarFallaH18("FECompConsultar no devolvió el comprobante solicitado.");

                    ComprobanteConsultado c = consulta.Comprobante;
                    ImprimirMensajes("Observacion", c.Observaciones);
                    Console.WriteLine("Resultado: {0}", SanitizarMensaje(c.Resultado));
                    Console.WriteLine("CAE: {0}", string.IsNullOrWhiteSpace(c.CodigoAutorizacion)
                        ? "NO INFORMADO" : c.CodigoAutorizacion);
                    Console.WriteLine("Vencimiento CAE: {0}", SanitizarMensaje(c.FechaVencimiento));
                    Console.WriteLine("Fecha proceso: {0}", SanitizarMensaje(c.FechaProceso));
                    Console.WriteLine("Importe total: {0}",
                        c.ImporteTotal.ToString("0.00", CultureInfo.InvariantCulture));

                    bool coincide = consulta.Errores.Length == 0 &&
                        c.PuntoVenta == PuntoVentaH18 && c.TipoComprobante == TipoComprobanteH18 &&
                        c.CbteDesde == NumeroComprobanteH18 && c.CbteHasta == NumeroComprobanteH18 &&
                        c.Concepto == 2 && c.DocTipo == 99 && c.DocNro == 0 &&
                        string.Equals(c.Fecha, "20260814", StringComparison.Ordinal) &&
                        c.ImporteTotal == 100.00m && string.Equals(c.Resultado, "A", StringComparison.Ordinal) &&
                        EsCodigoAutorizacionValido(c.CodigoAutorizacion) &&
                        string.Equals(c.EmisionTipo, "CAE", StringComparison.Ordinal) &&
                        EsFechaValida(c.FechaVencimiento, "yyyyMMdd") &&
                        EsFechaProcesoConsultaValida(c.FechaProceso);

                    if (!coincide)
                        return InformarFallaH18(
                            "El comprobante recuperado contradice o no confirma inequívocamente los datos de H1.7.");

                    Console.WriteLine();
                    Console.WriteLine(ResultadoH18Aprobado);
                    return 0;
                }
            }
        }

        private static bool ContieneTipoComprobante(TiposComprobanteConsultaResult r, int id)
        { foreach (TipoComprobante t in r.TiposComprobante) if (t.Id == id) return true; return false; }

        private static bool ContieneCondicionIva(CondicionesIvaReceptorConsultaResult r, int id, string clase)
        { foreach (CondicionIvaReceptor c in r.Condiciones)
              if (c.Id == id && string.Equals(c.ClaseComprobante, clase, StringComparison.OrdinalIgnoreCase)) return true;
          return false; }

        private static string LeerTextoPiloto(
            string etiqueta, int longitudMinima, int longitudMaxima, bool permitirVacio)
        {
            Console.Write(etiqueta);
            string valor = ConsolaUnicodeReader.LeerLinea();
            if (valor == null) valor = string.Empty;
            valor = valor.Replace('\r', ' ').Replace('\n', ' ').Trim();
            if (permitirVacio && valor.Length == 0) return string.Empty;
            if (valor.Length < longitudMinima || valor.Length > longitudMaxima)
                throw new InvalidOperationException(
                    string.Format("El dato ingresado debe tener entre {0} y {1} caracteres.",
                        longitudMinima, longitudMaxima));
            return valor;
        }

        private static DateTime LeerFechaPiloto(string etiqueta)
        {
            string valor = LeerTextoPiloto(etiqueta, 10, 10, false);
            DateTime fecha;
            if (!DateTime.TryParseExact(valor, "dd/MM/yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out fecha))
                throw new InvalidOperationException("La fecha ingresada no tiene formato dd/MM/yyyy válido.");
            return fecha;
        }

        private static DateTime ParsearFechaArca(string valor, string nombre)
        {
            DateTime fecha;
            if (!DateTime.TryParseExact(valor, "yyyyMMdd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out fecha))
                throw new Wsfev1InvalidResponseException(
                    string.Format("El campo {0} no contiene una fecha ARCA válida.", nombre));
            return fecha;
        }

        private static void ImprimirMensajes(string categoria, WsfeMensaje[] mensajes)
        { foreach (WsfeMensaje m in mensajes) Console.WriteLine("{0} WSFEv1: {1} - {2}",
              categoria, m.Codigo, SanitizarMensaje(m.Mensaje)); }

        private static void MostrarResumenH17(FeCaeSolicitud s)
        {
            Console.WriteLine(); Console.WriteLine("Resumen previo de emisión:");
            Console.WriteLine("Ambiente: HOMOLOGACION");
            Console.WriteLine("Punto de venta: {0}", s.PuntoVenta);
            Console.WriteLine("Tipo de comprobante: {0} - Factura C", s.TipoComprobante);
            Console.WriteLine("Numero a solicitar: {0}", s.NumeroComprobante);
            Console.WriteLine("Concepto: {0} - Servicios", s.Concepto);
            Console.WriteLine("Documento receptor: tipo {0}, numero {1}", s.DocTipo, s.DocNro);
            Console.WriteLine("Condicion IVA receptor: {0} - Consumidor Final", s.CondicionIvaReceptorId);
            Console.WriteLine("Fecha: {0}", s.Fecha);
            Console.WriteLine("Periodo del servicio: {0} a {1}", s.FechaServicioDesde, s.FechaServicioHasta);
            Console.WriteLine("Vencimiento: {0}", s.FechaVencimientoPago);
            Console.WriteLine("Importe total: {0}", s.ImporteTotal.ToString("0.00", CultureInfo.InvariantCulture));
            Console.WriteLine("Moneda: {0} (cotizacion {1})", s.Moneda,
                s.CotizacionMoneda.ToString("0.00", CultureInfo.InvariantCulture));
        }

        private static int EvaluarCae(FeCaeResultado r, FeCaeSolicitud s)
        {
            ImprimirMensajes("Evento", r.Eventos); ImprimirMensajes("Error", r.Errores);
            Console.WriteLine("Resultado cabecera: {0}", SanitizarMensaje(r.Resultado));
            Console.WriteLine("Fecha proceso: {0}", SanitizarMensaje(r.FechaProceso));
            if (r.Detalles.Length != 1 || r.PuntoVenta != s.PuntoVenta || r.TipoComprobante != s.TipoComprobante ||
                r.CantidadRegistros != 1) return InformarFallaH17("La cabecera o cantidad de detalles no coincide con la solicitud.");
            FeCaeDetalleResultado d = r.Detalles[0];
            ImprimirMensajes("Observacion", d.Observaciones);
            Console.WriteLine("Resultado: {0}", SanitizarMensaje(d.Resultado));
            Console.WriteLine("CAE: {0}", string.IsNullOrWhiteSpace(d.Cae) ? "NO INFORMADO" : d.Cae);
            Console.WriteLine("Vencimiento CAE: {0}", string.IsNullOrWhiteSpace(d.VencimientoCae) ? "NO INFORMADO" : d.VencimientoCae);
            bool coherente = d.Concepto == s.Concepto && d.DocTipo == s.DocTipo && d.DocNro == s.DocNro &&
                d.CbteDesde == s.NumeroComprobante && d.CbteHasta == s.NumeroComprobante && d.Fecha == s.Fecha;
            bool cabeceraAprobada = string.Equals(r.Resultado, "A", StringComparison.Ordinal) &&
                EsFechaValida(r.FechaProceso, "yyyyMMddHHmmss");
            if (coherente && cabeceraAprobada && string.Equals(d.Resultado, "A", StringComparison.Ordinal) &&
                !string.IsNullOrWhiteSpace(d.Cae) && !string.IsNullOrWhiteSpace(d.VencimientoCae) && r.Errores.Length == 0)
            { Console.WriteLine(ResultadoH17Aprobado); return 0; }
            if (string.Equals(d.Resultado, "R", StringComparison.OrdinalIgnoreCase))
            { Console.WriteLine(ResultadoH17Rechazado); return 1; }
            return InformarFallaH17("La respuesta de FECAESolicitar es inconsistente o incompleta.");
        }

        private static int EvaluarRecuperacion(ComprobanteConsultaResult r, FeCaeSolicitud s)
        {
            ImprimirMensajes("Evento", r.Eventos); ImprimirMensajes("Error", r.Errores);
            if (r.Comprobante != null) ImprimirMensajes("Observacion", r.Comprobante.Observaciones);
            ComprobanteConsultado c = r.Comprobante;
            bool aprobado = c != null && r.Errores.Length == 0 && c.PuntoVenta == s.PuntoVenta &&
                c.TipoComprobante == s.TipoComprobante && c.CbteDesde == s.NumeroComprobante &&
                c.CbteHasta == s.NumeroComprobante && c.Concepto == s.Concepto &&
                c.DocTipo == s.DocTipo && c.DocNro == s.DocNro && c.Fecha == s.Fecha &&
                c.ImporteTotal == s.ImporteTotal && string.Equals(c.Resultado, "A", StringComparison.Ordinal) &&
                EsCodigoAutorizacionValido(c.CodigoAutorizacion) && EsFechaValida(c.FechaVencimiento, "yyyyMMdd") &&
                string.Equals(c.EmisionTipo, "CAE", StringComparison.Ordinal) && EsFechaProcesoConsultaValida(c.FechaProceso);
            if (aprobado)
            {
                Console.WriteLine("CAE recuperado: {0}", c.CodigoAutorizacion);
                Console.WriteLine("Vencimiento CAE: {0}", c.FechaVencimiento);
                Console.WriteLine("Confirmacion recuperada mediante FECompConsultar despues de una falla de transporte.");
                Console.WriteLine(ResultadoH17Aprobado); return 0;
            }
            Console.WriteLine("No debe volver a ejecutarse H1.7 sin verificar antes el estado del numero {0}.", s.NumeroComprobante);
            Console.WriteLine(ResultadoH17Indeterminado); return 1;
        }

        private static int RecuperarEmisionIndeterminada(
            Wsfev1HomologacionClient wsfe, LoginTicketValidado ticket, long cuit,
            FeCaeSolicitud solicitud, string descripcion, string detalle)
        {
            Console.WriteLine("{0}: {1}", descripcion, SanitizarMensaje(detalle));
            Console.WriteLine("No se repetirá FECAESolicitar. Se intentará FECompConsultar.");
            try
            {
                ComprobanteConsultaResult consulta = wsfe.FeCompConsultar(ticket.Token, ticket.Sign, cuit,
                    solicitud.TipoComprobante, solicitud.NumeroComprobante, solicitud.PuntoVenta);
                return EvaluarRecuperacion(consulta, solicitud);
            }
            catch (Exception ex)
            {
                Console.WriteLine("FECompConsultar no permitió resolver el estado: {0}", SanitizarMensaje(ex.Message));
                Console.WriteLine("No debe volver a ejecutarse H1.7 sin verificar antes el estado del numero {0}.",
                    solicitud.NumeroComprobante);
                Console.WriteLine(ResultadoH17Indeterminado);
                return 1;
            }
        }

        private static bool EsCodigoAutorizacionValido(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor) || valor.Length != 14) return false;
            foreach (char caracter in valor) if (caracter < '0' || caracter > '9') return false;
            return true;
        }

        private static bool EsFechaProcesoConsultaValida(string valor)
        {
            return EsFechaValida(valor, "yyyyMMddHHmmss") || EsFechaValida(valor, "yyyyMMdd");
        }

        private static bool EsFechaValida(string valor, string formato)
        {
            DateTime fecha;
            return !string.IsNullOrWhiteSpace(valor) && DateTime.TryParseExact(
                valor, formato, CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha);
        }

        private static SecureString LeerContraseña()
        {
            var contraseña = new SecureString();

            while (true)
            {
                ConsoleKeyInfo tecla = Console.ReadKey(true);

                if (tecla.Key == ConsoleKey.Enter)
                {
                    break;
                }

                if (tecla.Key == ConsoleKey.Backspace)
                {
                    if (contraseña.Length > 0)
                    {
                        contraseña.RemoveAt(contraseña.Length - 1);
                    }

                    continue;
                }

                if (!char.IsControl(tecla.KeyChar))
                {
                    contraseña.AppendChar(tecla.KeyChar);
                }
            }

            Console.WriteLine();
            contraseña.MakeReadOnly();
            return contraseña;
        }

        private static void ValidarCertificado(X509Certificate2 certificado)
        {
            if (!certificado.HasPrivateKey)
            {
                throw new InvalidOperationException("El certificado no contiene una clave privada.");
            }

            DateTime ahora = DateTime.Now;

            if (ahora < certificado.NotBefore)
            {
                throw new InvalidOperationException("El certificado todavía no se encuentra vigente.");
            }

            if (ahora > certificado.NotAfter)
            {
                throw new InvalidOperationException("El certificado está vencido.");
            }

            if (!string.Equals(certificado.GetKeyAlgorithm(), RsaOid, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("El certificado no utiliza una clave RSA compatible con WSAA.");
            }
        }

        private static long ObtenerCuitDesdeCertificado(X509Certificate2 certificado)
        {
            string subject = certificado.SubjectName.Decode(X500DistinguishedNameFlags.UseNewLines);
            MatchCollection coincidencias = Regex.Matches(
                subject,
                "^[ \\t]*SERIALNUMBER[ \\t]*=[ \\t]*CUIT[ \\t]+([0-9]{11})[ \\t]*\\r?$",
                RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.CultureInvariant);

            if (coincidencias.Count != 1)
            {
                throw new InvalidOperationException(
                    "No se pudo obtener inequívocamente la CUIT desde el certificado.");
            }

            string cuitTexto = coincidencias[0].Groups[1].Value;
            long cuit;

            if (cuitTexto.Length != 11
                || !long.TryParse(
                    cuitTexto,
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out cuit)
                || cuit <= 0)
            {
                throw new InvalidOperationException(
                    "La CUIT del certificado no es un entero positivo de exactamente 11 dígitos.");
            }

            return cuit;
        }

        private static uint ObtenerUniqueId(DateTimeOffset ahora)
        {
            long segundosUnix = ahora.ToUnixTimeSeconds();

            if (segundosUnix < uint.MinValue || segundosUnix > uint.MaxValue)
            {
                throw new InvalidOperationException("No se pudo generar un uniqueId unsignedInt válido.");
            }

            return (uint)segundosUnix;
        }

        private static string FormatearFecha(DateTimeOffset fecha)
        {
            return fecha.ToString("yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture);
        }

        private static byte[] GenerarXmlTra(uint uniqueId, string generationTime, string expirationTime)
        {
            var configuracion = new XmlWriterSettings
            {
                Encoding = new UTF8Encoding(false),
                Indent = false,
                OmitXmlDeclaration = false
            };

            using (var memoria = new MemoryStream())
            {
                using (XmlWriter xml = XmlWriter.Create(memoria, configuracion))
                {
                    xml.WriteStartDocument();
                    xml.WriteStartElement("loginTicketRequest");
                    xml.WriteAttributeString("version", "1.0");
                    xml.WriteStartElement("header");
                    xml.WriteElementString("uniqueId", uniqueId.ToString(CultureInfo.InvariantCulture));
                    xml.WriteElementString("generationTime", generationTime);
                    xml.WriteElementString("expirationTime", expirationTime);
                    xml.WriteEndElement();
                    xml.WriteElementString("service", Servicio);
                    xml.WriteEndElement();
                    xml.WriteEndDocument();
                }

                return memoria.ToArray();
            }
        }

        private static string FirmarCms(byte[] xmlTra, X509Certificate2 certificado)
        {
            var contenido = new ContentInfo(xmlTra);
            var cms = new SignedCms(contenido, false);
            var firmante = new CmsSigner(SubjectIdentifierType.IssuerAndSerialNumber, certificado)
            {
                DigestAlgorithm = new Oid(Sha1Oid),
                IncludeOption = X509IncludeOption.EndCertOnly
            };

            cms.ComputeSignature(firmante);
            return Convert.ToBase64String(cms.Encode());
        }

        private static void ValidarCms(
            string cmsBase64,
            byte[] xmlOriginal,
            X509Certificate2 certificadoOriginal)
        {
            byte[] cmsCodificado = Convert.FromBase64String(cmsBase64);
            var cms = new SignedCms();
            cms.Decode(cmsCodificado);

            if (cms.Detached)
            {
                throw new InvalidOperationException("El CMS generado contiene una firma detached.");
            }

            if (cms.SignerInfos.Count != 1)
            {
                throw new InvalidOperationException("El CMS no contiene exactamente un firmante.");
            }

            SignerInfo firmante = cms.SignerInfos[0];

            if (cms.Certificates.Count == 0 || firmante.Certificate == null)
            {
                throw new InvalidOperationException("El CMS no incluye el certificado firmante.");
            }

            if (!string.Equals(
                firmante.Certificate.Thumbprint,
                certificadoOriginal.Thumbprint,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("El certificado incluido en el CMS no coincide con el firmante.");
            }

            if (!string.Equals(firmante.DigestAlgorithm.Value, Sha1Oid, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("El CMS no utiliza el algoritmo SHA1 requerido por WSAA.");
            }

            cms.CheckSignature(true);

            if (!ContenidosIguales(cms.ContentInfo.Content, xmlOriginal))
            {
                throw new InvalidOperationException("El contenido recuperado del CMS no coincide con el XML firmado.");
            }
        }

        private static bool ContenidosIguales(byte[] primero, byte[] segundo)
        {
            if (primero == null || segundo == null || primero.Length != segundo.Length)
            {
                return false;
            }

            for (int indice = 0; indice < primero.Length; indice++)
            {
                if (primero[indice] != segundo[indice])
                {
                    return false;
                }
            }

            return true;
        }

        private static LoginTicketValidado ValidarLoginTicketResponse(string loginTicketResponseXml)
        {
            if (string.IsNullOrWhiteSpace(loginTicketResponseXml))
            {
                throw new WsaaInvalidResponseException("LoginTicketResponse está vacío.");
            }

            XmlDocument documento;

            try
            {
                var configuracion = new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null,
                    MaxCharactersInDocument = 4 * 1024 * 1024
                };

                documento = new XmlDocument
                {
                    XmlResolver = null
                };

                using (var texto = new StringReader(loginTicketResponseXml))
                using (XmlReader lector = XmlReader.Create(texto, configuracion))
                {
                    documento.Load(lector);
                }
            }
            catch (XmlException)
            {
                throw new WsaaInvalidResponseException("LoginTicketResponse no contiene XML válido.");
            }

            XmlElement raiz = documento.DocumentElement;

            if (raiz == null || !string.Equals(
                raiz.LocalName,
                "loginTicketResponse",
                StringComparison.Ordinal))
            {
                throw new WsaaInvalidResponseException(
                    "El elemento raíz no es loginTicketResponse.");
            }

            decimal version;

            if (!decimal.TryParse(
                raiz.GetAttribute("version"),
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out version)
                || version != 1.0m)
            {
                throw new WsaaInvalidResponseException(
                    "La versión de LoginTicketResponse no es 1.0.");
            }

            XmlElement header = ObtenerElementoObligatorio(raiz, "header");
            XmlElement credentials = ObtenerElementoObligatorio(raiz, "credentials");

            string source = ObtenerTextoObligatorio(header, "source");
            ObtenerTextoObligatorio(header, "destination");

            if (source.IndexOf("cn=wsaahomo", StringComparison.OrdinalIgnoreCase) < 0)
            {
                throw new WsaaInvalidResponseException(
                    "El source recibido no corresponde a WSAA homologación.");
            }

            string uniqueIdRecibidoTexto = ObtenerTextoObligatorio(header, "uniqueId");
            uint uniqueIdRecibido;

            if (!uint.TryParse(
                uniqueIdRecibidoTexto,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out uniqueIdRecibido))
            {
                throw new WsaaInvalidResponseException(
                    "El uniqueId recibido no es un entero de 32 bits sin signo.");
            }

            string generationTime = ObtenerTextoObligatorio(header, "generationTime");
            string expirationTime = ObtenerTextoObligatorio(header, "expirationTime");
            DateTimeOffset generationTimeValor = ParsearFechaWsaa(generationTime, "generationTime");
            DateTimeOffset expirationTimeValor = ParsearFechaWsaa(expirationTime, "expirationTime");

            if (generationTimeValor >= expirationTimeValor)
            {
                throw new WsaaInvalidResponseException(
                    "generationTime no es anterior a expirationTime.");
            }

            if (expirationTimeValor <= DateTimeOffset.Now)
            {
                throw new WsaaInvalidResponseException("El ticket recibido está vencido.");
            }

            string token = ObtenerTextoObligatorio(credentials, "token");
            string sign = ObtenerTextoObligatorio(credentials, "sign");

            return new LoginTicketValidado(generationTime, expirationTime,
                generationTimeValor, expirationTimeValor, token, sign);
        }

        private static XmlElement ObtenerElementoObligatorio(XmlElement padre, string nombreLocal)
        {
            XmlElement encontrado = null;

            foreach (XmlNode nodo in padre.ChildNodes)
            {
                var elemento = nodo as XmlElement;

                if (elemento == null
                    || !string.Equals(elemento.LocalName, nombreLocal, StringComparison.Ordinal))
                {
                    continue;
                }

                if (encontrado != null)
                {
                    throw new WsaaInvalidResponseException(
                        string.Format("LoginTicketResponse contiene más de un elemento {0}.", nombreLocal));
                }

                encontrado = elemento;
            }

            if (encontrado == null)
            {
                throw new WsaaInvalidResponseException(
                    string.Format("LoginTicketResponse no contiene el elemento {0}.", nombreLocal));
            }

            return encontrado;
        }

        private static string ObtenerTextoObligatorio(XmlElement padre, string nombreLocal)
        {
            XmlElement elemento = ObtenerElementoObligatorio(padre, nombreLocal);
            string valor = elemento.InnerText;

            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new WsaaInvalidResponseException(
                    string.Format("El elemento {0} está vacío.", nombreLocal));
            }

            return valor.Trim();
        }

        private static DateTimeOffset ParsearFechaWsaa(string valor, string nombreCampo)
        {
            try
            {
                return XmlConvert.ToDateTimeOffset(valor);
            }
            catch (FormatException)
            {
                throw new WsaaInvalidResponseException(
                    string.Format("{0} no contiene una fecha XML válida.", nombreCampo));
            }
        }

        private static bool EsErrorDeCertificadoOAutorizacion(WsaaSoapFaultException ex)
        {
            string detalle = string.Concat(ex.Codigo, " ", ex.Message);

            return detalle.IndexOf("coe.", StringComparison.OrdinalIgnoreCase) >= 0
                || detalle.IndexOf("cms.cert.", StringComparison.OrdinalIgnoreCase) >= 0
                || detalle.IndexOf("cms.sign.", StringComparison.OrdinalIgnoreCase) >= 0
                || detalle.IndexOf("notAuthorized", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string SanitizarMensaje(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return "sin detalle";
            }

            string mensaje = valor.Replace('\r', ' ').Replace('\n', ' ').Trim();
            mensaje = Regex.Replace(
                mensaje,
                "[A-Za-z0-9+/=]{80,}",
                "[dato extenso omitido]",
                RegexOptions.CultureInvariant);
            mensaje = Regex.Replace(
                mensaje,
                "(?<![0-9])[0-9]{11}(?![0-9])",
                "[identificador omitido]",
                RegexOptions.CultureInvariant);

            const int longitudMaxima = 500;

            if (mensaje.Length > longitudMaxima)
            {
                mensaje = mensaje.Substring(0, longitudMaxima) + "...";
            }

            return mensaje;
        }

        private sealed class LoginTicketValidado
        {
            public LoginTicketValidado(
                string generationTime,
                string expirationTime,
                DateTimeOffset generationTimeValor,
                DateTimeOffset expirationTimeValor,
                string token,
                string sign)
            {
                GenerationTime = generationTime;
                ExpirationTime = expirationTime;
                GenerationTimeValor = generationTimeValor;
                ExpirationTimeValor = expirationTimeValor;
                Token = token;
                Sign = sign;
            }

            public string GenerationTime { get; private set; }

            public string ExpirationTime { get; private set; }

            public DateTimeOffset GenerationTimeValor { get; private set; }

            public DateTimeOffset ExpirationTimeValor { get; private set; }

            public string Token { get; private set; }

            public string Sign { get; private set; }
        }

        private static int InformarFalla(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", mensaje);
            Console.WriteLine(ResultadoFalla);
            return 1;
        }

        private static int InformarFallaH14(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", mensaje);
            Console.WriteLine(ResultadoH14Falla);
            return 1;
        }

        private static int InformarFallaH15(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", mensaje);
            Console.WriteLine(ResultadoH15Falla);
            return 1;
        }

        private static int InformarFallaH15b(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", mensaje);
            Console.WriteLine(ResultadoH15bFalla);
            return 1;
        }

        private static int InformarFallaH16(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", mensaje);
            Console.WriteLine(ResultadoH16Falla);
            return 1;
        }

        private static int InformarFallaH17(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", SanitizarMensaje(mensaje));
            Console.WriteLine(ResultadoH17Falla);
            return 1;
        }

        private static int InformarFallaH18(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", SanitizarMensaje(mensaje));
            Console.WriteLine(ResultadoH18Falla);
            return 1;
        }

        private static int InformarFallaH19A(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", SanitizarMensaje(mensaje));
            Console.WriteLine(ResultadoH19AFalla);
            return 1;
        }

        private static int InformarFallaH19B(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", SanitizarMensaje(mensaje));
            Console.WriteLine(ResultadoH19BFalla);
            return 1;
        }

        private static int InformarFallaH21(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", SanitizarMensaje(mensaje));
            Console.WriteLine(ResultadoH21Falla);
            return 1;
        }

        private static int InformarFallaH22(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", SanitizarMensaje(mensaje));
            Console.WriteLine(ResultadoH22Falla);
            return 1;
        }

        private static int InformarFallaH23(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", SanitizarMensaje(mensaje));
            Console.WriteLine(ResultadoH23Falla);
            return 1;
        }

        private static int InformarFallaH24A(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", SanitizarMensaje(mensaje));
            Console.WriteLine(ResultadoH24AFalla);
            return 1;
        }

        private static int InformarFallaH24B(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", SanitizarMensaje(mensaje));
            Console.WriteLine(ResultadoH24BFalla);
            return 1;
        }

        private static int InformarFallaH25(string mensaje)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", SanitizarMensaje(mensaje));
            Console.WriteLine(ResultadoH25Falla);
            return 1;
        }

        private static int InformarFallaH26A(string mensaje)
        {
            Console.WriteLine(); Console.WriteLine("ERROR: {0}", SanitizarMensaje(mensaje));
            Console.WriteLine(ResultadoH26AFalla); return 1;
        }

        private static int InformarFallaH26B(string mensaje)
        {string seguro=SanitizarMensaje(mensaje);IntentarLogError("H2.6B: "+seguro);Console.WriteLine();Console.WriteLine("ERROR: {0}",seguro);Console.WriteLine(ResultadoH26BFalla);return 1;}

        private static int InformarFallaH26C2(string mensaje)
        {
            string seguro = SanitizarMensaje(mensaje);
            IntentarLogError("H2.6C2: " + seguro +
                " Store de emisiones no modificado. FECAESolicitar: NO INVOCADO; documentación bloqueada.");
            Console.WriteLine();
            Console.WriteLine("ERROR: {0}", seguro);
            Console.WriteLine("VERIFICACIÓN FISCAL: FALLA");
            Console.WriteLine("DOCUMENTACIÓN: BLOQUEADA");
            Console.WriteLine("QR: NO GENERADO");
            Console.WriteLine("PDF: NO GENERADO");
            Console.WriteLine("STORE: NO MODIFICADO");
            Console.WriteLine("FECAESolicitar: NO INVOCADO");
            Console.WriteLine(ResultadoH26C2Falla);
            return 1;
        }

        private static int InformarFallaH26C3(string mensaje)
        {
            string seguro=SanitizarMensaje(mensaje);
            IntentarLogError("H2.6C3: " + seguro + " Store no modificado; FECAESolicitar no invocado.");
            Console.WriteLine(); Console.WriteLine("ERROR: {0}",seguro);
            Console.WriteLine("DOCUMENTACIÓN: BLOQUEADA");
            Console.WriteLine("STORE: NO MODIFICADO");
            Console.WriteLine("FECAESolicitar: NO INVOCADO");
            Console.WriteLine(ResultadoH26C3Falla); return 1;
        }

        private static int InformarFallaH26C4(string mensaje)
        {
            string seguro=SanitizarMensaje(mensaje);
            IntentarLogError("H2.6C4: "+seguro+" Cierre documental bloqueado.");
            Console.WriteLine();Console.WriteLine("ERROR: {0}",seguro);
            Console.WriteLine("CIERRE DOCUMENTAL: BLOQUEADO");
            Console.WriteLine("FECAESolicitar: NO INVOCADO");
            Console.WriteLine(ResultadoH26C4Falla);return 1;
        }

        private static void IntentarLogError(string mensaje)
        {
            try { Logs.LogError(mensaje); }
            catch (Exception) { }
        }
    }
}
