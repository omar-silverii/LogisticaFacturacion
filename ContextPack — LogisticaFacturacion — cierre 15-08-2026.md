# CONTEXTPACK — LOGISTICAFacturacion / ARCA PILOT
## Cierre de jornada: 15/08/2026

## 1. MÉTODO PERMANENTE DE TRABAJO

La fuente de verdad del código será siempre el ZIP completo más reciente que Omar entregue al comenzar una sesión.

Orden obligatorio:

1. Leer ContextPack y Prompt.
2. Recibir el ZIP actualizado.
3. Inspeccionar los archivos reales del ZIP.
4. Reconstruir el estado desde esos archivos.
5. Recién después analizar/proponer cambios.
6. No inventar clases, archivos, comportamiento ni estado.
7. No asumir que el código continúa igual por memoria del chat.
8. Cambios pequeños, profesionales y validables.
9. Antes de implementación importante, acordar arquitectura y orden.
10. Al cierre de jornada generar ContextPack + Prompt para la siguiente sesión.

Omar puede plantear una necesidad funcional sin conocer la solución técnica. El asistente actúa como ingeniero del sistema, analiza implicancias productivas y propone el camino profesional.

---

# 2. PROYECTO

Proyecto:

`LogisticaFacturacion.ArcaPilot`

Tecnología actual:

- C#
- .NET Framework 4.8
- Visual Studio 2022
- aplicación de consola utilizada actualmente como banco de pruebas;
- no se considera que la UI productiva final vaya a ser una consola.

Ambiente habilitado:

`HOMOLOGACION`

Producción permanece bloqueada.

---

# 3. HITOS APROBADOS

Al cierre de hoy:

- H1.1 PFX — APROBADO
- H1.2 TRA/CMS — APROBADO
- H1.3 LoginCms — APROBADO
- H1.4 FEDummy — APROBADO
- H1.5b tipos de comprobante — APROBADO
- H1.6 FECompUltimoAutorizado — APROBADO
- H1.7 primera FECAESolicitar — APROBADO
- H1.8 FECompConsultar — APROBADO
- H1.9A QR ARCA — APROBADO
- H1.9B PDF Factura C con Mdoc.dll — APROBADO
- H2.1 solicitud/borrador — APROBADO
- H2.2 decisión humana — APROBADO
- H2.3 preparación fiscal — APROBADO
- H2.4A cache TA — APROBADO
- H2.4B cache TA + WSAA real — APROBADO
- H2.5 adapter FeCaeSolicitud — APROBADO
- H2.6A preflight — APROBADO
- H2.6B emisión supervisada durable — APROBADO
- H2.6C0A configuración INI + Logs — APROBADO
- H2.6C0B migración segura a RutaDatosAplicacion — APROBADO
- H2.6C1 Store V2 retrocompatible + evidencia documental — APROBADO MANUALMENTE AL CIERRE DEL 15/08/2026

Siguiente hito:

`H2.6C2`

---

# 4. COMPROBANTE REAL ACTUAL DE HOMOLOGACIÓN

Existe una Factura C real autorizada:

- Punto de venta: 4
- Tipo: 11
- Número: 2
- Importe: 185000
- Descripción: `Viaje Rosario - Córdoba`
- Condición: `Contado`
- Fecha: 20260815
- Estado durable actual:

`AUTORIZADA_PENDIENTE_DOCUMENTO`

Este comprobante es crítico y debe conservarse.

No crear otra factura mientras continúe pendiente de documentación.

---

# 5. H2.6B — CIERRE VALIDADO

Pruebas realizadas el 15/08/2026:

## Prueba A — cancelación segura

Se recorrió:

solicitud → borrador → confirmación → PFX → TA → mutex → FECompUltimoAutorizado → segunda barrera.

En la segunda barrera se escribió:

`CANCELAR`

Resultado:

- comprobante emitido: NO
- registro de emisión: NO CREADO
- FECAESolicitar: NO INVOCADO

## Prueba B — emisión real

Nueva ejecución.

El TA se reutilizó desde cache.

ARCA informó último autorizado 1 y se calculó el número 2.

Se escribió:

`EMITIR`

Resultado:

- `REGISTRO DURABLE: ENVIANDO`
- `FECAESolicitar: INVOCADO UNA VEZ`
- ARCA: AUTORIZADA
- CAE recibido y validado
- estado durable:
  `AUTORIZADA_PENDIENTE_DOCUMENTO`
- QR no generado
- PDF no generado
- código de salida 0

## Prueba C — protección posterior

Nueva ejecución:

- detectó comprobante 2 pendiente;
- nueva emisión bloqueada;
- FECAESolicitar NO INVOCADO;
- siguiente paso H2.6C.

H2.6B quedó APROBADO.

---

# 6. CONFIGURACIÓN PRODUCTIVA/PILOTO DEFINIDA

El programa usa:

`LogisticaFacturacion.ini`

Las rutas actuales elegidas por Omar son estables para este piloto:

[General]
NombreProyecto=LogisticaFacturacion

[Rutas]
Logs=C:\EDMS\Logs
DocumentosFacturas=C:\Users\omard\Documents\LogisticaFacturacion-Secrets\Homologacion\Facturas
DatosAplicacion=C:\Users\omard\Documents\LogisticaFacturacion-Secrets\Homologacion\Datos
Trabajo=C:\Users\omard\Documents\LogisticaFacturacion-Secrets\Homologacion\Trabajo

[BaseDatos]
ConnectionString=

La connection string está prevista para SQL Server futuro pero todavía no se utiliza.

No hardcodear rutas empresariales.

Las empresas pueden indicar rutas locales, unidades o servidores/UNC.

---

# 7. LOGGING

Infraestructura aprobada:

`Logs.LogProc(...)`
`Logs.LogError(...)`

Archivos diarios:

`LogisticaFacturacion_Proc_yyyyMMdd.txt`

`LogisticaFacturacion_Error_yyyyMMdd.txt`

El nombre lleva fecha sin hora.

Cada línea interna lleva timestamp completo.

Los logs son UTF-8.

Prueba Unicode aprobada con:

`Córdoba - O'Connor - Pingüino - José Muñoz & Hijos`

Nunca registrar:

- contraseña;
- PFX;
- clave privada;
- Token;
- Sign;
- CMS;
- clave fiscal;
- CUIT completa;
- connection string sensible;
- otros secretos.

---

# 8. H2.6C0B — PERSISTENCIA CONFIGURABLE

La persistencia activa ya no utiliza `%LOCALAPPDATA%`.

Raíz activa:

`ConfiguracionSistema.Actual.RutaDatosAplicacion`

Estructura actual:

Datos
├── EmisionesPiloto
├── WsaaCache
└── migracion-localappdata-v1.ok

La migración utilizada fue:

COPY → VALIDATE → ACTIVATE

La fuente legacy bajo `%LOCALAPPDATA%` no fue borrada.

Debe conservarse por ahora como respaldo histórico.

Con marcador presente:

- no volver a migrar;
- no hacer fallback silencioso al legacy;
- si el nuevo store falta/corrompe, bloquear.

El marcador conserva los IdOperacion originalmente migrados.

Cambiar RutaDatosAplicacion en el futuro requerirá una migración explícita nueva.

DPAPI sigue usando:

`DataProtectionScope.CurrentUser`

Esto deberá revisarse cuando exista una arquitectura productiva con cuenta de servicio, múltiples servidores o SQL Server.

---

# 9. H2.6C1 — STORE V1/V2

Estado al cierre:

`APROBADO`

## V1

Contrato existente:

- 38 elementos XML;
- mismos estados:
  - ENVIANDO
  - INDETERMINADA
  - AUTORIZADA_PENDIENTE_DOCUMENTO
  - RECHAZADA

H2.6B sigue creando:

`Version = 1`

No existe promoción automática al leer.

La Factura Nº2 continúa siendo V1.

## V2

Contrato:

43 elementos.

Agrega:

- FechaDocumentacion
- RutaQrRelativa
- HashQrSha256
- RutaPdfRelativa
- HashPdfSha256

Estado adicional:

`COMPLETADA`

COMPLETADA sólo es válida en Version 2.

Requiere evidencia documental íntegra y conservar autorización fiscal.

Las rutas persistidas son relativas a:

`RutaDocumentosFacturas`

No guardar rutas absolutas empresariales dentro del registro.

Hashes:

SHA-256 hexadecimal canónico:

- 64 caracteres
- `0-9`
- `A-F`

La entropía DPAPI permanece EXACTAMENTE:

`LogisticaFacturacion|EMISION|PILOTO|v1`

No cambiarla por una evolución del esquema.

---

# 10. PRUEBA REAL H2.6C1 REALIZADA AL CIERRE

Después de implementar V1/V2 se ejecutó nuevamente el programa real.

Resultado del Proc:

- configuración cargada;
- logging inicializado;
- inicio de comprobación de persistencia;
- `Destino configurado activo; marcador de migración válido`;
- entrada H2.6B;
- operación `AUTORIZADA_PENDIENTE_DOCUMENTO` detectada;
- PV 4;
- Tipo 11;
- Número 2;
- nueva emisión bloqueada;
- código de salida 3.

Consola:

`OPERACIÓN AUTORIZADA PENDIENTE DE DOCUMENTO`

`NUEVA EMISIÓN: BLOQUEADA`

`PV: 4; Tipo: 11; Número: 2`

`FECAESolicitar: NO INVOCADO`

`SIGUIENTE PASO: H2.6C`

Esto prueba que el blob real V1 creado antes de H2.6C1 sigue siendo leído correctamente por el nuevo store V1/V2.

La Factura Nº2:

- no fue convertida a V2;
- no fue reescrita;
- conserva IdOperacion;
- conserva `AUTORIZADA_PENDIENTE_DOCUMENTO`.

Por lo tanto:

`H2.6C1 — APROBADO`

---

# 11. PRÓXIMO HITO — H2.6C2

No comenzar automáticamente al abrir la próxima sesión.

Primero inspeccionar el ZIP real.

Objetivo conceptual acordado:

Verificar fiscalmente el comprobante Nº2 antes de generar documentos.

H2.6C2 deberá:

1. detectar `AUTORIZADA_PENDIENTE_DOCUMENTO`;
2. usar exactamente el mismo comprobante PV 4 / tipo 11 / Nº2;
3. solicitar PFX/contraseña para autenticación;
4. obtener/reutilizar TA mediante infraestructura existente;
5. llamar únicamente a:

`FECompConsultar`

6. comparar estrictamente la respuesta ARCA con el snapshot durable;
7. si coincide, marcar solamente la verificación como exitosa durante esa ejecución;
8. NO convertir todavía V1→V2;
9. NO generar QR;
10. NO generar PDF;
11. NO pasar a COMPLETADA;
12. NO llamar FECAESolicitar.

Campos que se espera comparar, sujeto a revisión del código real:

- PV;
- tipo;
- número;
- concepto;
- receptor;
- fechas;
- importes;
- moneda;
- cotización;
- autorización/CAE;
- vencimiento;
- fecha de proceso.

Si existe contradicción:

`DOCUMENTACIÓN: BLOQUEADA`

Mantener:

`AUTORIZADA_PENDIENTE_DOCUMENTO`

y no modificar el store.

---

# 12. DESPUÉS DE H2.6C2

Plan tentativo, no implementar sin revisar y acordar:

H2.6C3:
- generación QR;
- generación PDF;
- usar `RutaDocumentosFacturas`;
- reutilizar `ArcaQrGenerator`;
- reutilizar `FacturaPdfGenerator` / Mdoc.dll;
- calcular hashes SHA-256.

H2.6C4:
- validar documentos;
- persistir evidencia;
- misma IdOperacion;
- transición V1 `AUTORIZADA_PENDIENTE_DOCUMENTO`
  → V2 `COMPLETADA`;
- relectura;
- prueba de reinicio.

Detalle futuro a considerar en H2.6C3:
endurecer nombres generados para evitar nombres reservados Windows y terminaciones problemáticas en punto/espacio.

No es un bloqueo actual.

---

# 13. REGLAS DE SEGURIDAD

HOMOLOGACIÓN solamente.

Producción bloqueada.

No registrar secretos.

No guardar CUIT completa.

No guardar claves fiscales.

No reintentar FECAESolicitar.

No reenviar una operación incierta.

No borrar registros corruptos automáticamente.

No tocar la Factura Nº2 sin una transición explícitamente diseñada y validada.

No borrar por ahora el store legacy `%LOCALAPPDATA%`.

No cambiar DPAPI CurrentUser todavía.

No asumir SQL Server implementado; sólo está previsto.

---

# 14. CIERRE

Estado estable al terminar la jornada:

H2.6B = APROBADO  
H2.6C0A = APROBADO  
H2.6C0B = APROBADO  
H2.6C1 = APROBADO  

Próximo hito:

`H2.6C2 — verificación fiscal documental mediante FECompConsultar, sin emisión y sin documentos todavía`.