# Estado del proyecto LogisticaFacturacion

Estado actualizado al 18 de agosto de 2026.

## Proyecto

- La solución continúa conteniendo `LogisticaFacturacion.ArcaPilot`, aplicación de consola C# sobre .NET Framework 4.8.
- Se creó además `LogisticaFacturacion.Web` como ASP.NET Web Site en C#, Web Forms y .NET Framework 4.8.
- El Web Site fue agregado correctamente a la solución junto al proyecto de consola.
- La consola validada debe conservarse intacta.

## Hitos validados

- H1.1 PFX: **APROBADO**.
- H1.2 TRA/CMS: **APROBADO**.
- H1.3 LoginCms WSAA homologación: **APROBADO**.
- H1.4 FEDummy WSFEv1 homologación: **APROBADO**.
- H1.5 FEParamGetPtosVenta: inicialmente devolvió `502 - Sin Resultados`; no se falseó el resultado.
- H1.5b FEParamGetTiposCbte: **APROBADO**; la respuesta real incluyó 36 tipos de comprobante.
- H1.6 FECompUltimoAutorizado: **APROBADO**.
- H1.7 primera FECAESolicitar real en homologación: **APROBADO**.
- H1.8 consulta independiente mediante FECompConsultar: **APROBADO**.
- H1.9A generación y validación del QR fiscal ARCA: **APROBADO**.
- H1.9B representación PDF profesional de Factura C: **APROBADO**.
- H2.1 modelo interno de solicitud de facturación y borrador: **APROBADO**.
- H2.2 decisión humana sobre el borrador: **APROBADO**.
- H2.3 preparación fiscal de un borrador confirmado: **APROBADO**.
- H2.4A cache local seguro del Ticket de Acceso WSAA: **APROBADO**.
- H2.4B integración real del cache TA con WSAA: **APROBADO**.
- H2.5 adaptador de solicitud preparada a `FeCaeSolicitud`: **APROBADO**.
- H2.6A preflight real del circuito nuevo sin emisión: **APROBADO**.
- H2.6B emisión supervisada durable del circuito nuevo: **APROBADO**.
- H2.6C0A infraestructura de configuración INI y logs: **APROBADO**.
- H2.6C0B migración segura de persistencia legacy a `RutaDatosAplicacion`: **APROBADO**.
- H2.6C1 store V2 retrocompatible y modelo de evidencia documental: **APROBADO**.
- H2.6C2 verificación fiscal documental mediante FECompConsultar: **APROBADO**.
- H2.6C3 generación documental segura QR/PDF/hashes: **APROBADO**.
- H2.6C4 cierre durable documental V1 a V2: **APROBADO**.

## Resultado real de H1.6

- Ambiente: HOMOLOGACIÓN.
- Servicio WSAA: `wsfe`.
- LoginCms: OK.
- Token y Sign: recibidos y mantenidos en memoria.
- CUIT desde certificado: validada, sin registrar ni mostrar el valor completo.
- WSFEv1: OK.
- Factura C / CbteTipo 11: habilitada.
- Punto de venta 4: reconocido.
- Último comprobante autorizado para punto de venta 4 y tipo 11: `0`.
- Resultado: `RESULTADO H1.6: APROBADO`.

## Configuración ARCA relevante

- Punto de venta: 4.
- Nombre de fantasía: LogisticaFacturacion WebService.
- Sistema: Factura Electrónica - Monotributo - Web Services.
- Actividad principal verificada: 620100.

## TA WSAA — RESUELTO EN H2.4A/H2.4B

- Cache cifrado mediante DPAPI `CurrentUser`.
- Reutilización mientras el TA permanece vigente, con margen preventivo local de cinco minutos.
- Nuevo `LoginCms` únicamente cuando no existe un TA local reutilizable.
- `coe.alreadyAuthenticated` tratado sin esperas ni reintentos automáticos.
- Validación real de reutilización entre dos procesos aprobada.

## Diseño acordado para H1.7

H1.7: primera llamada real a FECAESolicitar, exclusivamente en HOMOLOGACIÓN.

Antes de realizar la prueba real de H1.7:

- Mantener verificados el manual y WSDL oficial vigentes.
- Definir junto con el usuario los datos exactos del comprobante de prueba.
- Verificar todos los campos obligatorios actuales.
- Consultar FECompUltimoAutorizado y utilizar el siguiente número.
- No hardcodear la numeración.
- No emitir hasta que el diseño del comprobante haya sido acordado.

## Resultado real de H1.7

**H1.7 — APROBADO**.

- Prueba manual realizada el 14 de agosto de 2026 exclusivamente en homologación.
- Punto de venta 4, Factura C tipo 11, comprobante 1.
- Concepto Servicios, Consumidor Final, importe total `100.00`, moneda `PES`.
- Cabecera y detalle aprobados; CAE recibido con vencimiento `20260824`.
- Código de salida `0`; resultado: `RESULTADO H1.7: APROBADO`.
- El CAE completo no se registra en este documento.

## Resultado real de H1.8

**H1.8 — APROBADO**.

- Prueba manual realizada el 14 de agosto de 2026 exclusivamente en homologación.
- `FECompUltimoAutorizado` informó como último comprobante el número 1 para punto de venta 4 y Factura C tipo 11.
- `FECompConsultar` recuperó correctamente el comprobante 1 autorizado previamente mediante H1.7.
- Resultado `A`, código de autorización recuperado, vencimiento `20260824`, fecha de proceso `20260814073303` e importe total `100.00`.
- Código de salida `0`; resultado: `RESULTADO H1.8: APROBADO`.
- Fue una validación independiente de solo lectura, sin nueva emisión. El CAE completo no se registra en este documento.

## Fuera de alcance por ahora

- Producción.
- Gmail.
- Arquitectura definitiva.
- Múltiples comprobantes.
- Persistencia definitiva del TA.

## Resultado real de H1.9A

**H1.9A — APROBADO**.

- Prueba real realizada el 14 de agosto de 2026 exclusivamente en homologación.
- `FECompConsultar` recuperó el comprobante 1, Factura C tipo 11, del punto de venta 4, con moneda `PES` y cotización `1`.
- El payload QR oficial versión 1 y su codificación Base64 fueron validados; la URL ARCA fue construida sin registrarla completa.
- El PNG fue generado localmente y el QR se decodificó correctamente; sus datos fiscales coincidieron con el comprobante autorizado.
- Código de salida `0`; resultado: `RESULTADO H1.9A: APROBADO`.
- Fue una validación de solo lectura, sin nueva emisión. No se registran CUIT, CAE, JSON, Base64 ni URL completos.

## Resultado real de H1.9B

**H1.9B — APROBADO**.

- Prueba real realizada el 14 de agosto de 2026 exclusivamente en homologación.
- `FECompConsultar` recuperó y validó nuevamente la Factura C tipo 11, punto de venta 4, comprobante 1.
- Los importes, moneda, cotización y fechas fiscales coincidieron con el comprobante autorizado; se reutilizó el generador QR aprobado en H1.9A.
- `Mdoc.dll` 2.0.0 generó `FacturaC_HOMO_PV00004_00000001.pdf`, validado como PDF estructuralmente correcto de exactamente una página.
- La revisión visual independiente confirmó un diseño correcto con encabezado de homologación, datos del emisor de prueba, Factura C, consumidor final, detalle comercial, totales, Transparencia Fiscal, QR y CAE.
- Código de salida `0`; resultado: `RESULTADO H1.9B: APROBADO`.
- Fue una validación de solo lectura, sin nueva emisión ni llamada a `FECAESolicitar`. No se registran CUIT, CAE ni otros datos sensibles completos.

### Observación técnica no bloqueante

- La visualización del PDF es correcta, pero la extracción textual de algunas letras acentuadas mediante las fuentes base de Mdoc puede perder caracteres. Evaluar una fuente TrueType embebida cuando se cierre la plantilla productiva.

## Resultado local de H2.1

**H2.1 — APROBADO**.

- Se incorporaron `SolicitudFacturacion`, `ReceptorFacturacion` y `BorradorFactura`, junto con su transformación offline validada para el piloto local.
- `Origen + ReferenciaOrigen` desacopla la solicitud normalizada de su fuente y deja preparada conceptualmente una futura referencia externa, como Gmail, sin implementar todavía esa integración.
- Prueba local realizada el 14 de agosto de 2026 con importe ingresado `185000`, descripción `Viaje Rosario - Córdoba` y condición de venta `Contado`.
- `SolicitudFacturacion` fue validada y se generó un `BorradorFactura` como Factura C, punto de venta 4, concepto Servicios, receptor Consumidor Final y moneda `PES`.
- El importe mostrado fue `$ 185.000,00`; el número de comprobante permaneció como `PENDIENTE DE AUTORIZACIÓN` y el estado fue `BORRADOR`.
- ARCA no fue invocada, no se solicitó CAE y no se generaron QR ni PDF.
- Código de salida `0`; resultado: `RESULTADO H2.1: APROBADO`.
- No se incorporaron Gmail ni persistencia.

## Resultado local de H2.2

**H2.2 — APROBADO**.

- Se incorporaron `DecisionBorradorFactura` y `DecisionBorradorService` para modelar y aplicar una decisión humana explícita sin dispersar las reglas de transición en la consola.
- Desde `BORRADOR` se permite confirmar como `CONFIRMADA` o rechazar como `RECHAZADA`; cancelar conserva el estado `BORRADOR`.
- Una vez confirmada o rechazada, la decisión no puede repetirse ni revertirse mediante H2.2.
- El rechazo exige un motivo de entre 2 y 300 caracteres; el actor fijo y no sensible del piloto es `OPERADOR_LOCAL`.
- `CONFIRMADA` sólo identifica un borrador aceptado por una persona como candidato a una futura emisión; no significa emitido ni autorizado fiscalmente.
- Pruebas locales realizadas el 14 de agosto de 2026 sobre el mismo borrador: importe `185000`, descripción `Viaje Rosario - Córdoba` y condición de venta `Contado`.
- Confirmar, selección 1: transición `BORRADOR` → `CONFIRMADA`, actor `OPERADOR_LOCAL`, código de salida `0` y resultado `RESULTADO H2.2: APROBADO`.
- Rechazar, selección 2: transición `BORRADOR` → `RECHAZADA`, motivo `Importe incorrecto en la solicitud`, actor `OPERADOR_LOCAL`, código de salida `0` y resultado `RESULTADO H2.2: APROBADO`.
- Cancelar, selección 3: el estado permaneció `BORRADOR`; la cancelación fue tratada como un resultado válido de negocio, con código de salida `0` y resultado `RESULTADO H2.2: APROBADO`.
- En las tres pruebas ARCA no fue invocada, no se solicitó CAE, no se generaron QR ni PDF y no hubo PFX, WSAA, WSFEv1, Gmail ni persistencia.

## Resultado local de H2.3

**H2.3 — APROBADO**.

- Se incorporaron `SolicitudFiscalPreparada`, como snapshot inmutable, y `SolicitudFiscalPreparacionService`, responsable de validar y copiar exactamente el borrador confirmado.
- Sólo un borrador en estado `CONFIRMADA`, acompañado por su decisión `CONFIRMAR` correspondiente, puede transformarse en una solicitud fiscal `PREPARADA`.
- El rechazo y la cancelación bloquean la preparación: `RECHAZADA` no es elegible y la cancelación conserva `BORRADOR` sin crear `SolicitudFiscalPreparada`.
- La solicitud preparada conserva sin reinterpretar receptor, fechas, importes, moneda, cantidad, descripción y condición de venta del borrador confirmado.
- No contiene número definitivo de comprobante, CAE, QR, PDF, Token, Sign, CUIT emisora ni PFX.
- Pruebas locales realizadas el 14 de agosto de 2026 con importe `185000`, descripción `Viaje Rosario - Córdoba` y condición de venta `Contado`.
- Confirmar: transición `BORRADOR` → `CONFIRMADA`; se creó una `SolicitudFiscalPreparada` en estado `PREPARADA` y los datos confirmados y preparados coincidieron exactamente. El número ARCA permaneció sin asignar, ARCA no fue invocada y no se solicitaron ni generaron CAE, QR o PDF. Resultado: `RESULTADO H2.3: APROBADO`.
- Rechazar: transición `BORRADOR` → `RECHAZADA`, con motivo `Importe incorrecto en la solicitud`; la preparación fiscal quedó bloqueada y no existió `SolicitudFiscalPreparada`. Código de salida `0`; resultado: `RESULTADO H2.3: APROBADO`.
- Cancelar: el estado permaneció `BORRADOR`; la preparación fiscal quedó bloqueada por falta de confirmación y no existió `SolicitudFiscalPreparada`. Código de salida `0`; resultado: `RESULTADO H2.3: APROBADO`.
- En ninguna rama hubo PFX, WSAA, WSFEv1, `FECompUltimoAutorizado`, `FECAESolicitar`, `FECompConsultar`, CAE, QR, PDF, Gmail ni persistencia.

## Resultado local de H2.4A

**H2.4A — APROBADO**.

- Se incorporó un cache binario cifrado mediante DPAPI `ProtectedData` con alcance `CurrentUser` y entropía adicional fija específica de la aplicación.
- El cache queda fuera del repositorio, bajo `%LOCALAPPDATA%\LogisticaFacturacion\ArcaPilot\WsaaCache`, con XML UTF-8 versionado sólo en memoria y escritura segura mediante archivo temporal en la misma carpeta.
- La reutilización exige coincidencia de versión, ambiente, servicio y huella del certificado, además de credenciales y fechas válidas.
- Se aplica un margen preventivo local de cinco minutos antes del vencimiento; es una política de seguridad del piloto y no un requisito atribuido a ARCA.
- Prueba local realizada el 14 de agosto de 2026 con Token y Sign exclusivamente simulados.
- Prueba A aprobada: cache TA cifrado mediante DPAPI `CurrentUser`, recuperado correctamente y evaluado como `VIGENTE`; decisión: `REUTILIZAR`.
- Prueba B aprobada: TA simulado expirado detectado correctamente; decisión: `SOLICITAR NUEVO TA`.
- Prueba C aprobada: TA simulado dentro del margen preventivo local de cinco minutos, detectado como `NO REUTILIZABLE POR MARGEN`; decisión: `SOLICITAR NUEVO TA`.
- Prueba D aprobada: cache válido consultado bajo un contexto incorrecto, detectado como `NO CORRESPONDE AL CONTEXTO`.
- Al finalizar, el cache simulado fue eliminado. ARCA y WSAA `LoginCms` no fueron invocados; no se utilizaron Token ni Sign reales.
- Código de salida `0`; resultado: `RESULTADO H2.4A: APROBADO`.
- La integración posterior con `LoginCms` fue validada en H2.4B.

## Resultado real de H2.4B

**H2.4B — APROBADO**.

- El cache real quedó integrado como primera fuente de credenciales antes de solicitar un nuevo TA mediante `LoginCms`.
- El contexto queda ligado al certificado mediante SHA-256 de sus datos binarios, sin utilizar la ruta, el nombre del PFX, la CUIT ni mostrar la huella completa.
- `WsaaTicketProvider` coordina la reutilización o adquisición mediante un callback que puede invocar `LoginCms` como máximo una vez por operación.
- Un TA nuevo se guarda con DPAPI `CurrentUser`, se relee y debe validarse como vigente antes de utilizarse; una falla posterior a obtenerlo no provoca reintento automático.
- Tanto el TA cacheado como el nuevo se validan funcionalmente mediante `FEParamGetTiposCbte`, exigiendo Factura C tipo 11.
- `coe.alreadyAuthenticated` se trata como bloqueo por TA previo sin credenciales locales, sin espera, bucle ni reintento automático.
- Prueba real realizada el 14 de agosto de 2026 exclusivamente en homologación.
- Primera ejecución: cache TA ausente; decisión `SOLICITAR NUEVO`; `LoginCms` invocado una sola vez; TA nuevo recibido, guardado y validado en el cache real; origen `WSAA_NUEVO`.
- En la primera ejecución, WSFEv1 validó el TA mediante `FEParamGetTiposCbte` y confirmó Factura C tipo 11 habilitada. Código de salida `0`; resultado: `RESULTADO H2.4B: APROBADO`.
- Segunda ejecución inmediata: cache TA recuperado y vigente; decisión `REUTILIZAR`; `LoginCms` no invocado; origen `CACHE`.
- En la segunda ejecución, WSFEv1 volvió a validar el TA mediante `FEParamGetTiposCbte` y confirmó Factura C tipo 11 habilitada. Código de salida `0`; resultado: `RESULTADO H2.4B: APROBADO`.
- La reutilización del TA entre procesos quedó validada; Token y Sign permanecen persistidos mediante el cache DPAPI `CurrentUser` aprobado en H2.4A.
- No se llamó `FECAESolicitar`, no se emitió ningún comprobante y no se generaron CAE, QR ni PDF.
- No se registran Token, Sign, CUIT, huella completa ni otros datos sensibles.

## Resultado local de H2.5

**H2.5 — APROBADO**.

- Se incorporó `FeCaeSolicitudAdapter` para mapear exactamente una `SolicitudFiscalPreparada` válida al DTO técnico `FeCaeSolicitud` y ejecutar su validación existente.
- El número de comprobante se recibe obligatoriamente desde una etapa externa; el adaptador no lo calcula, consulta ni persiste.
- La prueba offline utiliza únicamente el número técnico simulado de H2.5, que no representa un número ARCA ni se envía a un servicio web.
- Se valida el mapeo campo por campo y se comprueba automáticamente que el número `0` sea rechazado.
- Descripción, condición de venta y demás datos comerciales permanecen en el modelo de negocio y no se agregaron al SOAP.
- H2.5 no accede al cache TA, PFX, WSAA, WSFEv1 ni ARCA, y no realiza emisión ni genera CAE, QR o PDF.
- Prueba local realizada el 14 de agosto de 2026 con importe `185000`, descripción `Viaje Rosario - Córdoba` y condición de venta `Contado`.
- El borrador pasó de `BORRADOR` a `CONFIRMADA`; la preparación fiscal y `FeCaeSolicitudAdapter` fueron validados, y el request FECAE quedó preparado sin envío.
- Los datos preparados y el request FECAE coincidieron; se utilizó exclusivamente el número técnico simulado H2.5 y la prueba con número `0` fue bloqueada correctamente.
- ARCA no fue invocada, el TA WSAA no fue utilizado y no se llamaron `FECompUltimoAutorizado` ni `FECAESolicitar`; no se generaron CAE, QR o PDF.
- Código de salida `0`; resultado: `RESULTADO H2.5: APROBADO`.

## Resultado real de H2.6A

**H2.6A — APROBADO**.

- Integra el circuito H2.1–H2.5 con el TA reutilizable de H2.4B para realizar un preflight real de sólo lectura.
- Consulta `FECompUltimoAutorizado` con el punto de venta y tipo de la solicitud preparada y calcula dinámicamente el siguiente número candidato mediante suma comprobada.
- El candidato no se reserva ni persiste; H2.6B deberá consultar nuevamente ARCA inmediatamente antes de una eventual emisión.
- El request se construye mediante `FeCaeSolicitudAdapter` y se compara campo por campo con la solicitud preparada.
- Prueba real realizada el 14 de agosto de 2026 exclusivamente en homologación con importe `185000`, descripción `Viaje Rosario - Córdoba`, condición de venta `Contado`, Factura C, punto de venta 4, concepto Servicios y receptor Consumidor Final.
- La solicitud fue validada, el borrador pasó de `BORRADOR` a `CONFIRMADA` y la preparación fiscal quedó validada.
- El TA WSAA fue recuperado del cache vigente; decisión `REUTILIZAR`, `LoginCms` no invocado y origen del TA `CACHE`.
- `FECompUltimoAutorizado` finalizó correctamente e informó como último comprobante autorizado el número 1.
- El número 2 fue calculado dinámicamente y observado únicamente como candidato durante esta ejecución de preflight; no fue reservado ni persistido.
- `FeCaeSolicitudAdapter` utilizó el candidato obtenido y los datos confirmados, preparados y del request FECAE coincidieron exactamente.
- ARCA fue consultada únicamente en modo lectura. No se invocaron `FECAESolicitar` ni `FECompConsultar`, no se emitió ningún comprobante, no se reservó número y no se solicitaron ni generaron CAE, QR o PDF.
- No se creó persistencia de emisión ni se utilizó mutex.
- Código de salida `0`; resultado: `RESULTADO H2.6A: APROBADO`.
- H2.6B deberá volver a ejecutar `FECompUltimoAutorizado` justo antes de cualquier emisión y no deberá asumir que el número 2 continúa disponible.
- No se registran Token, Sign, CUIT, contraseña, PFX ni otros datos sensibles.

## Implementación de H2.6B

**Estado en ese momento: H2.6B — IMPLEMENTADO / PENDIENTE DE PRUEBA REAL FINAL EN HOMOLOGACIÓN**.

- Incorpora un store durable cifrado con DPAPI `CurrentUser`, fuera del repositorio y con un archivo por operación.
- Los registros corruptos no se eliminan y bloquean nuevas emisiones; las operaciones críticas se detectan antes de solicitar una nueva factura.
- Un mutex local por ambiente, punto de venta y tipo protege la nueva consulta de `FECompUltimoAutorizado`, la numeración, la segunda barrera exacta `EMITIR`, el envío y la recuperación.
- El snapshot `ENVIANDO` se guarda y relee antes de cruzar la frontera irreversible; `FECAESolicitar` no tiene reintentos y sólo aparece una vez en la ruta de envío.
- Una respuesta incierta se conserva como `INDETERMINADA` y se intenta resolver mediante `FECompConsultar` para el mismo número, sin reenviar.
- El éxito queda en `AUTORIZADA_PENDIENTE_DOCUMENTO`; una segunda ejecución bloquea nuevas emisiones y dirige a H2.6C.
- H2.6B no genera QR ni PDF; H2.6C será responsable de la documentación final y del estado `COMPLETADA`.
- Hardening H2.6B1: el rechazo ARCA exige validación estricta de identidad; una respuesta `R` incoherente permanece en el circuito `INDETERMINADA` y se resuelve por el mismo número mediante `FECompConsultar`.
- La relectura `ENVIANDO` valida además identidad de operación y solicitud, evidencia humana y datos comerciales antes de permitir `FECAESolicitar`.
- El hardening fue exclusivamente estático; no se realizó ninguna llamada a ARCA.

## Diagnóstico H2.6B2

- La prueba real de H2.6B llegó hasta la segunda barrera exacta `EMITIR` y falló antes de confirmar `REGISTRO DURABLE: ENVIANDO`; por lo tanto, H2.6B no se considera aprobado.
- El store real `EmisionesPiloto` fue inspeccionado únicamente en modo lectura: la carpeta existe y no contiene registros `op-*.dat` ni temporales `.tmp-*`.
- Se ejecutó un diagnóstico completamente offline y aislado en `DiagnosticoH26B2`, con una operación simulada; `Guardar` → `IntentarLeer` → comparación completa finalizó correctamente.
- No se reprodujo una falla del store. El tipo y el mensaje de la excepción original no pueden recuperarse porque la versión ejecutada durante aquella prueba los ocultó; no se atribuye una causa técnica sin evidencia.
- El `catch` genérico de H2.6B ahora informa tipo y mensaje sanitizados, sin stack trace ni datos sensibles, para identificar una eventual recurrencia.
- La carpeta temporal del diagnóstico fue eliminada al finalizar. No se borró ni modificó ningún registro durable real.
- El diagnóstico no invocó ARCA, WSAA, WSFEv1, `FECompUltimoAutorizado`, `FECAESolicitar` ni `FECompConsultar`.
- **Estado en ese momento: H2.6B — IMPLEMENTADO / PENDIENTE DE PRUEBA REAL EN HOMOLOGACIÓN**.

## Hardening H2.6B3 — validación XML estricta

- Una segunda prueba real de H2.6B volvió a detenerse después de la segunda confirmación humana y antes de `REGISTRO DURABLE: ENVIANDO`.
- La excepción concreta identificó un carácter no permitido por XML 1.0: `U+0000`. `FECAESolicitar` no fue alcanzado.
- El store valida explícitamente todos los campos de texto mediante `XmlConvert.VerifyXmlChars` antes de serializar y convierte una infracción en una `InvalidOperationException` de dominio con nombre del campo, código Unicode y posición, sin mostrar el contenido completo.
- H2.6B valida en memoria la persistibilidad del snapshot candidato antes de mostrar la segunda barrera `EMITIR`; una infracción bloquea el flujo sin crear un registro durable ni invocar `FECAESolicitar`.
- Los caracteres inválidos no se eliminan, sustituyen, recortan ni normalizan silenciosamente: el dato original se rechaza sin modificación.
- Diagnóstico completamente offline: el caso normal completó `Validar` → `Guardar` → `IntentarLeer` → comparación; los casos con `U+0000` en `Descripcion` y `Unidad` fueron rechazados de forma controlada antes de guardar.
- La carpeta temporal `DiagnosticoH26B3` fue eliminada al finalizar y el store real no fue modificado.
- **Estado en ese momento: H2.6B — IMPLEMENTADO / PENDIENTE DE PRUEBA REAL EN HOMOLOGACIÓN**.

## Hardening H2.6B4 — validación de texto en el borde de entrada

- H2.6B3 identificó inequívocamente `Descripcion` como el campo que contenía el carácter no permitido `U+0000`.
- `TextoFacturacionValidator` valida ahora los textos en el borde de entrada, sin acoplar la regla a la consola ni a XML como fuente de negocio.
- `LeerTextoH21` rechaza inmediatamente caracteres no permitidos en `Descripcion` y `CondicionVenta`, antes de crear la solicitud, solicitar el PFX, utilizar el TA, adquirir el mutex o consultar ARCA.
- `SolicitudFacturacion` valida independientemente `Origen`, `ReferenciaOrigen`, `Remitente`, `Descripcion` y `CondicionVenta`; `ReceptorFacturacion` valida sus textos descriptivos.
- El dato inválido no se elimina, reemplaza, recorta ni transforma silenciosamente: se rechaza intacto indicando campo, código Unicode y posición.
- `OperacionEmisionStore.ValidarParaPersistencia` conserva la validación independiente de todos los textos persistidos como defensa final.
- Pruebas exclusivamente offline: entrada y solicitud normales aprobadas; `U+0000` en `Descripcion` y `CondicionVenta` bloqueado en la entrada; `U+0000` en `Descripcion` bloqueado también al construir directamente el modelo sin pasar por la consola.
- En los casos inválidos no se creó `SolicitudFacturacion`, no se solicitó PFX y ARCA no fue invocada.
- **Estado en ese momento: H2.6B — IMPLEMENTADO / PENDIENTE DE PRUEBA REAL EN HOMOLOGACIÓN**.

## H2.6B5 — entrada Unicode canónica

- `Console.InputEncoding` y `Console.OutputEncoding` se configuran explícitamente como UTF-8 una sola vez al comienzo de `Main`, antes de cualquier lectura interactiva o acceso al circuito fiscal.
- Si la configuración Unicode de la consola falla, el proceso se detiene con un diagnóstico controlado antes de solicitar datos o invocar ARCA.
- `TextoFacturacionNormalizer` valida el texto externo, lo normaliza mediante Unicode Form C (NFC), vuelve a validarlo y entrega el string canónico al modelo.
- No existe sintaxis artificial para el usuario: no se requieren escapes, entidades, Base64 ni códigos manuales.
- Acentos, diéresis, `ñ`, apóstrofos ASCII y tipográfico, guiones y símbolos válidos como `&` se preservan; no se cambian mayúsculas ni se eliminan marcas lingüísticas.
- `U+0000` y los demás caracteres no representables continúan bloqueados sin eliminación, reemplazo ni transformación.
- `LeerTextoH21` normaliza antes de validar la longitud. `SolicitudFacturacion` y `ReceptorFacturacion` normalizan y validan nuevamente de forma independiente de la consola, preparando la misma garantía para futuras fuentes externas.
- El store durable no normaliza: conserva `TextoFacturacionValidator.Validar` como defensa final y persiste exactamente el dato canónico recibido.
- Pruebas exclusivamente offline aprobaron `Córdoba`, `O'Connor`, `O’Connor`, `Pingüino`, `José Pérez`, `Muñoz & Hijos`, `Camión Nº 1`, `García-López` y `D'Ángelo`.
- La forma descompuesta `o + U+0301` produjo por NFC la misma representación ordinal que `ó`; ambos caminos, incluido el constructor directo del modelo, quedaron validados.
- La prueba con `U+0000` en `Descripcion` fue bloqueada y no devolvió una cadena corregida.
- No se invocaron ARCA, WSAA, WSFEv1, `FECompUltimoAutorizado`, `FECAESolicitar` ni `FECompConsultar`; no hubo emisión ni generación de CAE, QR o PDF.
- **Estado en ese momento: H2.6B — IMPLEMENTADO / PENDIENTE DE PRUEBA REAL EN HOMOLOGACIÓN**.

## H2.6B6 — lectura Unicode nativa de consola Windows

- La prueba interactiva posterior a H2.6B5 confirmó que configurar `Console.InputEncoding` como UTF-8 no resolvía por sí solo la entrada desde la consola de depuración de Visual Studio: una descripción Unicode válida volvía a llegar con `U+0000` y era bloqueada antes de emitir.
- Se incorporó `ConsolaUnicodeReader`, con interoperabilidad mínima contra `GetStdHandle`, `GetConsoleMode` y `ReadConsoleW` de `kernel32.dll`.
- Cuando la entrada estándar corresponde a una consola Windows real, cada línea se recibe nativamente como UTF-16 mediante `ReadConsoleW`.
- El string se construye exclusivamente con la cantidad informada por `charsRead`; no se convierte nunca el buffer completo. Sólo se retiran los caracteres `CR` y `LF` finales.
- Si la entrada está redirigida o el handle no corresponde a una consola real, se utiliza una ruta separada mediante `Console.In.ReadLine`.
- Todas las lecturas interactivas por línea de `Program.cs` pasan por la nueva capa: textos comerciales, condición de venta, selecciones, motivos de rechazo, rutas PFX y confirmaciones `EMITIR`.
- La contraseña no cambió y continúa leyéndose de forma segura mediante `Console.ReadKey(true)`.
- La salida de `ReadConsoleW` continúa atravesando `TextoFacturacionNormalizer` y `SolicitudFacturacion`; se mantienen NFC, el bloqueo de `U+0000` y la validación final independiente del store.
- No se modificó la lógica fiscal ni se ejecutó H2.6B. No se invocaron ARCA, WSAA, WSFEv1, `FECompUltimoAutorizado`, `FECAESolicitar` ni `FECompConsultar`.
- Prueba interactiva de H2.6B6 realizada el 14 de agosto de 2026 con importe `180000`, condición de venta `Contado` y descripción `Viaje Córdoba - O'Connor - Pingüino - José Muñoz & Hijos`.
- La descripción fue capturada y mostrada completa; se preservaron correctamente acentos, apóstrofo, diéresis, `ñ` y `&`.
- La solicitud fue validada y el borrador se generó correctamente. Se eligió `3 - CANCELAR SIN DECISIÓN` y la decisión humana quedó como `CANCELADA SIN DECISIÓN`.
- La emisión fue bloqueada por decisión de negocio antes de solicitar PFX o acceder a ARCA. `FECAESolicitar` no fue invocado.
- Código de salida `0`; resultado: `RESULTADO H2.6B: APROBADO SIN EMISIÓN`.
- **H2.6B6 — VALIDADO INTERACTIVAMENTE**.
- **Estado en ese momento: H2.6B — IMPLEMENTADO / PENDIENTE DE PRUEBA REAL FINAL EN HOMOLOGACIÓN**.

## Resultado real final de H2.6B

**H2.6B — APROBADO**.

- Pruebas manuales realizadas el 15 de agosto de 2026 exclusivamente en homologación.
- Cancelación en la segunda barrera exacta `EMITIR`: no se creó un registro durable y `FECAESolicitar` no fue invocado.
- Emisión real: `FECAESolicitar` fue invocado una única vez; ARCA autorizó la Factura C tipo 11, punto de venta 4, comprobante 2, y el registro quedó en estado `AUTORIZADA_PENDIENTE_DOCUMENTO`.
- Una ejecución posterior detectó la operación autorizada pendiente, bloqueó una nueva emisión y mostró `FECAESolicitar: NO INVOCADO`.
- El registro durable del comprobante 2 debe conservarse intacto hasta que H2.6C complete su documentación fiscal.

## Resultado local de H2.6C0A

**H2.6C0A — APROBADO**.

- Se incorporó configuración externa UTF-8 mediante `LogisticaFacturacion.ini`, buscado de forma determinista junto al ejecutable.
- `ConfiguracionSistema` conserva explícitamente la misma instancia inmutable cargada al inicio para que futuros componentes puedan consultarla sin depender de `Program`, de la consola ni de una nueva lectura del INI.
- La configuración carga el nombre del proyecto, las raíces de logs, documentos fiscales, datos de aplicación y trabajo, y conserva en memoria una connection string futura sin utilizarla ni registrarla.
- Se incorporó logging centralizado y sincronizado mediante `Logs.LogProc` y `Logs.LogError`, con archivos diarios UTF-8 y timestamp completo por entrada.
- La inicialización valida que la carpeta de logs pueda crearse y escribirse antes de permitir el ingreso al circuito fiscal.
- La integración se limita al inicio y fin del programa, entrada a H2.6B, errores relevantes y detección de `AUTORIZADA_PENDIENTE_DOCUMENTO`.
- No se modificaron las rutas efectivas bajo `%LOCALAPPDATA%` de `OperacionEmisionStore` ni del cache WSAA; el registro real del comprobante 2 permanece en su ubicación actual.
- No se modificaron QR, PDF ni la lógica fiscal de emisión, y no se invocó ARCA durante la implementación.
- Prueba local real realizada el 15 de agosto de 2026: `LogProc` y `LogError` crearon correctamente sus archivos diarios separados.
- El log de proceso preservó correctamente `Córdoba - O'Connor - Pingüino - José Muñoz & Hijos`.
- Una ejecución normal posterior cargó configuración y logs, entró a H2.6B y detectó la operación `AUTORIZADA_PENDIENTE_DOCUMENTO`, PV 4, tipo 11, comprobante 2.
- La nueva emisión quedó bloqueada, el proceso terminó con código 3 y no se llegó a una nueva emisión.

## Resultado local de H2.6C0B

**H2.6C0B — APROBADO**.

- La persistencia activa de emisiones y del cache WSAA toma ahora su raíz de `ConfiguracionSistema.Actual.RutaDatosAplicacion`.
- `RutasPersistenciaAplicacion` centraliza las rutas activas y conserva `%LOCALAPPDATA%` únicamente como origen legacy explícito.
- `MigradorPersistenciaLegacy` prepara el cambio mediante `COPY → VALIDATE → ACTIVATE`, preserva los blobs originales y no elimina ni mueve la fuente legacy.
- El store fiscal legacy se inspecciona antes de copiar; el destino se compara byte por byte, se vuelve a inspeccionar y debe conservar cantidad e identidades, incluido el estado `AUTORIZADA_PENDIENTE_DOCUMENTO` del comprobante 2 cuando está presente.
- Un marcador atómico versionado activa el destino sólo después de validar store y cache; con marcador presente no existe fallback silencioso al legacy.
- El marcador conserva, en orden determinista, los `IdOperacion` existentes al activar la migración; cada identidad debe continuar presente en arranques posteriores aunque su estado pueda evolucionar legítimamente.
- El marcador rechaza cantidades incoherentes, GUID inválidos, duplicados o desordenados, y detecta la desaparición de una operación originalmente migrada aunque existan operaciones nuevas.
- El cache WSAA se copia antes de validarse y `IntentarLeer()` se ejecuta únicamente contra la copia destino; un cache no reutilizable no invalida el store fiscal.
- Los blobs continúan protegidos con DPAPI `CurrentUser` y ligados a la identidad Windows que los creó; otra cuenta, servidor o arquitectura distribuida requerirá una decisión futura explícita.
- Durante la implementación no se ejecutó la migración real, no se modificó el comprobante 2 y no se invocó ARCA.
- Cambiar posteriormente una `RutaDatosAplicacion` ya activa requerirá otro hito de migración explícito y no reutilizará automáticamente el origen `%LOCALAPPDATA%`.
- Prueba manual real realizada el 15 de agosto de 2026: la primera ejecución detectó el store legacy, copió y validó store y cache WSAA, creó el marcador y activó el destino configurado.
- H2.6B leyó desde el nuevo store la operación `AUTORIZADA_PENDIENTE_DOCUMENTO`, PV 4, tipo 11, comprobante 2; bloqueó una nueva emisión, informó `FECAESolicitar: NO INVOCADO` y finalizó con código 3.
- Una segunda ejecución validó el marcador existente sin repetir la migración, volvió a encontrar el comprobante 2 pendiente y bloqueó nuevamente la emisión con código 3.

## Resultado real de H2.6C1

**H2.6C1 — APROBADO**.

- `OperacionEmisionStore` lee y escribe explícitamente los contratos XML V1 y V2 sin promover ni reserializar automáticamente registros existentes.
- V1 conserva estrictamente sus 38 elementos, estados existentes y la misma entropía DPAPI; H2.6B continúa creando operaciones V1.
- V2 contiene 43 elementos y agrega fecha de documentación, rutas relativas y hashes SHA-256 para QR y PDF.
- `COMPLETADA` se admite exclusivamente en V2 y exige evidencia documental íntegra junto con la autorización fiscal ya existente.
- Las rutas documentales se persisten como referencias relativas seguras a `RutaDocumentosFacturas`; no se almacenan rutas empresariales absolutas.
- Los hashes se validan como hexadecimal SHA-256 canónico de 64 caracteres en mayúsculas.
- No se convirtió ni se accedió al comprobante real 2, no se generaron QR/PDF y no se invocó ARCA durante la implementación.
- Prueba manual real realizada el 15 de agosto de 2026 después de implementar el soporte V1/V2.
- La configuración y el logging se inicializaron correctamente y comenzó la comprobación de persistencia.
- El marcador H2.6C0B fue validado y se informó `Destino configurado activo; marcador de migración válido`.
- H2.6B ingresó utilizando el store activo configurado; el nuevo `OperacionEmisionStore` leyó correctamente el comprobante real 2.
- La operación conservó el estado `AUTORIZADA_PENDIENTE_DOCUMENTO`, PV 4, tipo 11, número 2 e importe `185000`.
- La nueva emisión quedó bloqueada, se informó `FECAESolicitar: NO INVOCADO` y el proceso finalizó con código 3.
- La prueba confirmó compatibilidad real hacia atrás: el blob V1 creado antes de H2.6C1 continúa siendo legible, no fue promovido automáticamente a V2 ni reserializado por su lectura, y conserva el mismo `IdOperacion` y su estado pendiente.
- No se generaron QR/PDF y no se invocó ARCA.

## Resultado real de H2.6C2

**H2.6C2 — APROBADO**.

- Se incorporó un camino aislado de verificación fiscal documental que selecciona desde el store la única operación `AUTORIZADA_PENDIENTE_DOCUMENTO` de homologación.
- El preflight durable exige un snapshot V1 autorizado, íntegro y apto para comparación antes de solicitar PFX, obtener TA o consultar ARCA.
- Como barrera adicional exclusiva de la prueba piloto, la operación obtenida del store debe corresponder a PV 4, tipo 11 y número 2; cualquier diferencia bloquea antes de solicitar PFX, TA o invocar ARCA.
- La única operación fiscal del camino es `FECompConsultar`, utilizando tipo, número y punto de venta leídos del registro durable.
- Un comparador específico confronta todos los campos fiscales comunes disponibles, con igualdad exacta de CAE, vencimiento de autorización y fecha de proceso contra el store.
- Ante datos faltantes, ambigüedad, error o diferencia, la documentación queda bloqueada y se informan únicamente los nombres seguros de los campos discrepantes.
- Una relectura final compara el snapshot completo para confirmar que la operación no fue modificada.
- H2.6C2 no llama `FECAESolicitar`, no consulta `FECompUltimoAutorizado`, no guarda la operación, no convierte V1 a V2 y no genera QR ni PDF.
- La solución compila en Debug con cero errores y cero advertencias. No se ejecutó ninguna llamada a ARCA durante la implementación.
- Prueba manual real ejecutada correctamente en homologación el 18 de agosto de 2026.
- Se detectó desde el store la operación durable correspondiente a PV 4, tipo 11 y comprobante 2, con `Version = 1` y estado `AUTORIZADA_PENDIENTE_DOCUMENTO`; el preflight durable fue aprobado.
- El cache TA existente fue recuperado pero se encontraba expirado; la infraestructura decidió `SOLICITAR NUEVO`, invocó `WSAA LoginCms` una vez y guardó y validó correctamente el nuevo TA.
- `FECompConsultar` fue invocado una única vez y la comparación fiscal resultó satisfactoria.
- CAE, vencimiento de autorización y fecha de proceso coincidieron estrictamente con el snapshot durable, junto con los demás campos fiscales comparables.
- La documentación quedó habilitada exclusivamente para el siguiente hito durante esa ejecución; no se generaron QR ni PDF.
- El store no fue modificado: la Factura Nº2 continúa en `Version = 1`, conserva el estado `AUTORIZADA_PENDIENTE_DOCUMENTO` y no fue convertida a V2.
- `FECAESolicitar` no fue invocado y no se emitió ningún comprobante nuevo.
- Código de salida `0`; resultado: `RESULTADO H2.6C2: APROBADO`.

## Resultado real de H2.6C3

**H2.6C3 — APROBADO**.

- H2.6C3 vuelve a localizar y validar la única operación V1 `AUTORIZADA_PENDIENTE_DOCUMENTO`, aplica la barrera piloto PV 4 / tipo 11 / número 2 y repite la verificación fiscal estricta de H2.6C2 mediante una única llamada a `FECompConsultar`.
- Los datos fiscales de QR y PDF proceden del comprobante consultado y validado; descripción y condición de venta proceden del snapshot durable. La plantilla aprobada exige y valida cantidad `1` y unidad `Servicio`.
- La CUIT emisora se obtiene del certificado. Los datos ficticios restantes del emisor se obtienen mediante el mismo mecanismo interactivo aprobado en H1.9B, sin agregar configuración permanente al INI.
- Los documentos se ubican bajo `RutaDocumentosFacturas`, con estructura determinística por año fiscal, punto de venta y tipo, y nombres basados únicamente en la identidad fiscal.
- QR y PDF se generan y validan primero en una carpeta temporal controlada dentro de la carpeta documental final. La publicación crea el archivo final sin reemplazar evidencia existente.
- Un QR preexistente sólo se reutiliza si coincide byte por byte. Un PDF preexistente se valida como una página y se compara contra un candidato nuevo por contenido de página y recursos gráficos embebidos, además de sus marcadores fiscales y comerciales.
- La prueba offline confirmó primera generación y segunda ejecución idempotente: ambos documentos fueron reutilizados, sus hashes se conservaron y no se crearon duplicados.
- Los hashes SHA-256 se calculan sobre los archivos finales y se validan como hexadecimal canónico de 64 caracteres en mayúsculas; todavía no se persisten.
- H2.6C3 relee el snapshot completo al finalizar y exige igualdad exacta. No llama `store.Guardar()`, `FECAESolicitar` ni `FECompUltimoAutorizado`.
- No convierte V1 a V2, no modifica estado ni fecha de actualización y no realiza la transición a `COMPLETADA`.
- La solución compila en Debug con cero errores y cero advertencias. No se ejecutó ninguna llamada a ARCA durante la implementación.
- La prueba manual real en homologación detectó la Factura C, PV 4, tipo 11, número 2, todavía V1 y `AUTORIZADA_PENDIENTE_DOCUMENTO`.
- El QR y el PDF fueron generados y validados; la revisión visual del PDF fue satisfactoria y ambos hashes SHA-256 fueron calculados correctamente.
- Una segunda ejecución confirmó idempotencia: `QR: REUTILIZADO Y VALIDADO` y `PDF: REUTILIZADO Y VALIDADO`.
- El store permaneció intacto, `FECAESolicitar` no fue invocado y el proceso finalizó con código `0`.

## Resultado real de H2.6C4

**H2.6C4 — APROBADO**.

- Se incorporó la transición explícita y única desde V1 `AUTORIZADA_PENDIENTE_DOCUMENTO` hacia V2 `COMPLETADA`, conservando el mismo `IdOperacion` y todos los campos históricos.
- Antes del cierre se repiten el preflight durable, la barrera piloto y una última comparación fiscal estricta mediante una única llamada a `FECompConsultar`.
- La evidencia existente se valida sin reemplazarla: QR contra el comprobante fiscal, PDF de una página contra datos fiscales/comerciales, rutas bajo `RutaDocumentosFacturas` y hashes SHA-256 recalculados sobre los archivos finales.
- El commit está protegido por un mutex local ligado al `IdOperacion`; dentro de la exclusión se releen V1 y documentos, se construye explícitamente V2, se valida y se ejecuta una única llamada a `store.Guardar()`.
- Después del commit se exige relectura V2 idéntica y coincidencia de los hashes físicos contra las rutas relativas recién persistidas.
- El camino de reinicio reconoce V2 `COMPLETADA`, no solicita PFX, no invoca WSAA ni ARCA y no escribe; valida offline contrato, rutas, archivos, estructura PDF y hashes.
- H2.6C4 no llama `FECAESolicitar` ni `FECompUltimoAutorizado`, no genera documentos nuevos, no cambia la entropía DPAPI y no incorpora SQL Server.
- Primera prueba manual real en homologación: se ejecutó la transición V1 → V2, el store fue guardado una única vez, la relectura V2 fue aprobada y la evidencia post-commit resultó íntegra.
- Después del primer cierre, la Factura Nº2 quedó en `Version = 2` y estado `COMPLETADA`; `FECAESolicitar` no fue invocado. Código de salida `0`; resultado: `RESULTADO H2.6C4: APROBADO`.
- Segunda prueba manual real de reinicio: se detectó la operación V2 `COMPLETADA`, QR y PDF resultaron íntegros y los hashes físicos coincidieron exactamente con los persistidos.
- En la segunda ejecución el store no fue modificado y ARCA no fue invocada. Código de salida `0`; resultado: `RESULTADO H2.6C4: APROBADO POR REINICIO`.
- Con H2.6C4 aprobado queda formalmente cerrado H2.6C.

## Preparación inicial del Web Site

- Se creó `Web.config` con compilación y runtime configurados para .NET Framework 4.8.
- Se creó `Site.master` correctamente en C# junto con su code-behind `Site.master.cs`.
- Se crearon las carpetas `App_Code`, `Content` y `Scripts`.
- Todavía **NO** se copió Bootstrap.
- Todavía **NO** se creó `Default.aspx` ni un dashboard.
- Todavía **NO** existe acceso SQL ni se crearon tablas SQL.
- Todavía **NO** se migró lógica de ARCA al Web Site.
- La consola validada permanece como implementación que debe conservarse intacta.
- El diseño técnico del proyecto independiente de lectura de facturas desde Gmail no forma parte de este repositorio ni de este estado documental.

## Próximo hito previsto

`H2.7A — relevamiento y diseño de persistencia SQL Server`.

- H2.7A sigue siendo el próximo hito conceptual previsto.
- El proyecto queda **PAUSADO** en este punto.
- H2.7A no debe iniciarse hasta que Omar decida retomar `LogisticaFacturacion`.
- La pausa responde a una prioridad laboral independiente; no implica abandono ni modifica los hitos ya aprobados.
- SQL Server aún no fue implementado y no se crearon tablas ni base de datos.

## Seguridad

No incluir en la documentación, código, configuración, logs ni repositorio credenciales, Token, Sign, CMS, contraseñas, PFX, claves privadas, clave fiscal ni CUIT completa.
