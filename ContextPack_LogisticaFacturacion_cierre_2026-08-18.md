# ContextPack — LogisticaFacturacion — cierre 18-08-2026

## 1. Regla principal de trabajo

Este ContextPack resume el estado al cierre de la sesión del 18/08/2026.

En la próxima sesión, el ZIP completo más reciente que entregue Omar será la ÚNICA FUENTE DE VERDAD del código y de la estructura real del proyecto.

Método permanente de trabajo:
- primero leer este ContextPack y el Prompt de arranque;
- después recibir e inspeccionar el ZIP completo más reciente;
- leer `AGENTS.md` y `docs/PROJECT_STATUS.md` si existen en el ZIP;
- inspeccionar los archivos reales relevantes antes de proponer cambios;
- no inventar clases, tablas, páginas, archivos, handlers, controles ni estado del proyecto;
- no asumir que los archivos son iguales a versiones anteriores;
- preservar lo ya validado;
- discutir decisiones arquitectónicas importantes antes de implementarlas;
- Omar usa ChatGPT para análisis/diseño/revisión y Codex para modificar el repositorio;
- producción sigue bloqueada hasta decisión explícita.

IMPORTANTE AL RETOMAR:
Omar informó al cierre que habló con gente de su trabajo y que HAY UN CAMBIO DE PLANES que todavía no fue explicado en esta sesión.
Por lo tanto, en la próxima sesión NO continuar automáticamente con WebForms, SQL, H3 ni ningún hito nuevo hasta que Omar explique ese cambio.

---

## 2. Proyecto

Proyecto principal actual:
`LogisticaFacturacion.ArcaPilot`

Tecnología validada:
- C#
- Visual Studio 2022
- .NET Framework 4.8
- ARCA homologación
- `System.Data.SqlClient` es la decisión tomada para SQL Server cuando corresponda.

La aplicación de consola comenzó como piloto/harness de homologación y diagnóstico. Durante esta sesión se discutió evolucionar hacia una aplicación real de intranet, pero esa dirección queda ahora SUJETA AL CAMBIO DE PLANES que Omar explicará antes de continuar.

---

## 3. Hitos validados hasta el cierre

Estado formal según `docs/PROJECT_STATUS.md` actualizado el 18/08/2026:

- H1.1 PFX — APROBADO
- H1.2 TRA/CMS — APROBADO
- H1.3 LoginCms WSAA homologación — APROBADO
- H1.4 FEDummy WSFEv1 — APROBADO
- H1.5b FEParamGetTiposCbte — APROBADO
- H1.6 FECompUltimoAutorizado — APROBADO
- H1.7 primera FECAESolicitar real — APROBADO
- H1.8 FECompConsultar independiente — APROBADO
- H1.9A QR fiscal ARCA — APROBADO
- H1.9B PDF profesional Factura C — APROBADO
- H2.1 modelo solicitud/borrador — APROBADO
- H2.2 decisión humana — APROBADO
- H2.3 preparación fiscal — APROBADO
- H2.4A cache TA DPAPI — APROBADO
- H2.4B integración real cache TA/WSAA — APROBADO
- H2.5 adapter a FeCaeSolicitud — APROBADO
- H2.6A preflight real sin emisión — APROBADO
- H2.6B emisión supervisada durable — APROBADO
- H2.6C0A configuración INI + logs — APROBADO
- H2.6C0B migración de persistencia legacy — APROBADO
- H2.6C1 store V1/V2 — APROBADO
- H2.6C2 verificación fiscal documental — APROBADO
- H2.6C3 generación segura QR/PDF/hashes — APROBADO
- H2.6C4 cierre durable documental V1→V2 — APROBADO

H2.6C quedó formalmente cerrado.

---

## 4. Operación real de homologación que NO debe reemitirse

Factura C real de homologación:
- Punto de venta: 4
- Tipo de comprobante: 11
- Número: 2
- Importe: 185000
- Descripción: `Viaje Rosario - Córdoba`
- Condición de venta: `Contado`
- Cantidad: 1
- Unidad: `Servicio`

Estado final:
- `Version = 2`
- `Estado = COMPLETADA`
- mismo `IdOperacion` histórico
- QR y PDF existentes
- rutas relativas persistidas
- hashes SHA-256 persistidos y validados

Nunca volver a emitir el comprobante Nº2.

---

## 5. H2.6C4 — pruebas reales finales

Primera ejecución real:
- `OPERACIÓN V1: DETECTADA`
- `PREFLIGHT DURABLE: APROBADO`
- TA cache vigente y reutilizado
- `WSAA LoginCms: NO INVOCADO`
- `FECompConsultar: INVOCADO UNA VEZ`
- `VERIFICACIÓN FISCAL FINAL: APROBADA`
- QR existente validado
- PDF existente validado
- hash QR validado
- hash PDF validado
- `TRANSICIÓN: V1 -> V2`
- `STORE: GUARDADO UNA VEZ`
- `RELECTURA V2: APROBADA`
- `EVIDENCIA POST-COMMIT: ÍNTEGRA`
- `VERSION: 2`
- `ESTADO: COMPLETADA`
- `FECAESolicitar: NO INVOCADO`
- `RESULTADO H2.6C4: APROBADO`
- código de salida 0

Segunda ejecución real de reinicio:
- `OPERACIÓN: YA COMPLETADA`
- `VERSION: 2`
- `ESTADO: COMPLETADA`
- `QR: ÍNTEGRO`
- `PDF: ÍNTEGRO`
- `HASHES: COINCIDEN`
- `EVIDENCIA DOCUMENTAL: ÍNTEGRA`
- `STORE: NO MODIFICADO`
- `ARCA: NO INVOCADA`
- `RESULTADO H2.6C4: APROBADO POR REINICIO`
- código de salida 0

Conclusión:
H2.6C4 y todo H2.6C quedaron cerrados y aprobados.

---

## 6. Persistencia actual

La persistencia durable actual sigue siendo el store de archivos bajo `RutaDatosAplicacion`.

Configuración conocida:
- Logs: `C:\EDMS\Logs`
- DocumentosFacturas: `C:\Users\omard\Documents\LogisticaFacturacion-Secrets\Homologacion\Facturas`
- DatosAplicacion: `C:\Users\omard\Documents\LogisticaFacturacion-Secrets\Homologacion\Datos`
- Trabajo: `C:\Users\omard\Documents\LogisticaFacturacion-Secrets\Homologacion\Trabajo`
- `[BaseDatos] ConnectionString=` estaba vacía en la configuración vigente.

La connection string está prevista para SQL Server, pero al cierre de esta sesión SQL todavía NO fue implementado.

`OperacionEmisionStore`:
- persiste por operación;
- XML V1/V2;
- DPAPI `CurrentUser`;
- escritura atómica;
- validación estricta;
- detección de corrupción;
- V1 = 38 elementos;
- V2 = 43 elementos;
- V2 agrega:
  - `FechaDocumentacion`
  - `RutaQrRelativa`
  - `HashQrSha256`
  - `RutaPdfRelativa`
  - `HashPdfSha256`
- `COMPLETADA` sólo es válida en V2.

---

## 7. Relevamiento SQL realizado por Codex

Se pidió a Codex cerrar formalmente H2.6C4 y hacer únicamente relevamiento, sin implementar SQL.

Codex actualizó sólo `docs/PROJECT_STATUS.md` y confirmó:

Objetos reales existentes:
- `SolicitudFacturacion`: solicitud recibida, origen, remitente, receptor, importe y descripción.
- `BorradorFactura`: preparación fiscal/comercial previa a confirmación.
- `DecisionBorradorFactura`: decisión humana, estado anterior/resultado, fecha, operador y motivo.
- `SolicitudFiscalPreparada`: snapshot confirmado que alimenta la emisión.
- `OperacionEmisionPiloto`: concentra el registro durable final del proceso.

Responsabilidades hoy mezcladas en `OperacionEmisionStore`:
- persistencia de archivos;
- serialización/lectura XML V1/V2;
- protección DPAPI;
- escritura atómica;
- compatibilidad y validación de versiones;
- validación de estados/invariantes;
- validación Unicode, rutas y hashes;
- conversión de tipos/formatos;
- inspección/detección de corrupción.

Configuración SQL:
- `ConfiguracionAplicacion` contiene `ConnectionString`;
- `ConfiguracionIni` lee `BaseDatos/ConnectionString`;
- `ConfiguracionSistema` comparte la configuración inicializada;
- actualmente la connection string no tiene consumidores.

Estado SQL real:
- el proyecto referencia `System.Data`;
- no usa actualmente clases `System.Data.SqlClient`;
- `Microsoft.Data.SqlClient` no está instalado;
- no existen conexiones, comandos, transacciones, consultas SQL, scripts ni tablas;
- único paquete NuGet registrado en ese relevamiento: QRCodeR.

Decisión posterior de Omar:
cuando se implemente SQL, usar `System.Data.SqlClient`.

---

## 8. Discusión de arquitectura realizada

Omar observó correctamente que la aplicación de consola creció mucho más de lo previsto y preguntó qué tipo de aplicación real debía construirse.

Se discutió:
- no seguir haciendo crecer `Program.cs` como aplicación operativa;
- conservar la consola como piloto/harness de diagnóstico;
- construir una aplicación real de intranet;
- SQL Server central;
- interfaz WebForms;
- Bootstrap 5, CSS y JavaScript;
- estética moderna, agradable y profesional;
- funcionamiento de intranet;
- evitar dependencia de CDN/Internet;
- `System.Data.SqlClient`.

Omar rechazó MVC por preferencia personal derivada de una experiencia anterior.
Eligió WebForms.

Después se discutió Web Application vs Web Site.
Omar preguntó específicamente por Web Site y se acordó que visualmente puede tener la misma calidad que Workflow Studio.

Finalmente se decidió probar:
- ASP.NET Web Site
- C#
- .NET Framework 4.8
- WebForms
- `Site.Master`
- Bootstrap 5 local
- CSS propio
- JavaScript propio
- `App_Code`
- `System.Data.SqlClient`
- intranet.

También se decidió que, a diferencia de Workflow Studio, se probaría `Site.Master` directamente sin encapsular el layout principal en un UserControl, porque este proyecto se esperaba más pequeño y convencional.

IMPORTANTE:
esta arquitectura NO debe considerarse definitiva al retomar, porque Omar anunció un CAMBIO DE PLANES antes de cerrar la sesión.

---

## 9. Web Site creado manualmente durante esta sesión

Dentro de la solución/carpeta principal se creó:

`LogisticaFacturacion.Web`

Tipo:
ASP.NET Web Site, no Web Application.

La primera vez Visual Studio lo abrió como solución separada; luego se volvió a abrir la solución original `LogisticaFacturacion.sln` y se agregó correctamente el sitio web existente.

Al cierre, la solución visible contenía:
- `LogisticaFacturacion.ArcaPilot`
- `LogisticaFacturacion.Web`

En `LogisticaFacturacion.Web` se creó:

- `Web.config`
- `Site.master`
- `Site.master.cs`
- `App_Code/`
- `Content/`
- `Scripts/`

`Web.config` fue corregido para:
- `targetFramework="4.8"`
- `<httpRuntime targetFramework="4.8" />`
- `debug="true"` durante desarrollo.

La primera `Site.master` se creó accidentalmente en VB.
Se eliminó.
Se recreó correctamente en C#.

Directiva correcta observada:
`<%@ Master Language="C#" AutoEventWireup="true" CodeFile="Site.master.cs" Inherits="Site" %>`

Todavía NO se hizo:
- copiar Bootstrap al nuevo Web Site;
- crear `Content/logistica.css`;
- crear `Scripts/logistica.js`;
- diseñar el encabezado;
- crear `Default.aspx`;
- crear dashboard;
- agregar SQL;
- migrar código de consola;
- crear tablas;
- crear base de datos;
- implementar autenticación;
- conectar ARCA desde la web.

El siguiente paso que se iba a hacer era copiar desde Workflow Studio:
- `bootstrap.min.css`
- `bootstrap.bundle.min.js`

pero Omar pidió detenerse antes de hacerlo.

---

## 10. Workflow Studio usado sólo como referencia visual/estructural

Omar entregó un ZIP de Workflow Studio únicamente para mostrar el estilo y la forma de trabajo que le gusta.

Se acordó tomar como referencia:
- aplicación de intranet;
- Bootstrap local;
- estética moderna;
- dashboard con cards;
- páginas limpias;
- encabezado común;
- CSS y JavaScript locales;
- sin depender de Internet/CDN.

No copiar código de Workflow Studio sin necesidad.
No asumir que LogisticaFacturacion debe tener la misma complejidad.

---

## 11. Seguridad no negociable

No incluir en código, documentación, logs, ContextPack ni repositorio:
- contraseñas;
- PFX;
- clave privada;
- Token;
- Sign;
- CMS;
- clave fiscal;
- CUIT completa;
- connection string sensible;
- CAE completo cuando no sea necesario.

Producción sigue fuera de alcance hasta autorización explícita.

---

## 12. Estado exacto para retomar

1. H2.6C está completamente APROBADO y cerrado.
2. Factura C Nº2 quedó V2 `COMPLETADA`, con QR/PDF y hashes íntegros.
3. No reemitir Nº2.
4. SQL Server todavía no fue implementado.
5. Decisión de proveedor SQL: `System.Data.SqlClient`.
6. Existe un Web Site nuevo `LogisticaFacturacion.Web` con esqueleto mínimo.
7. No se copió Bootstrap todavía.
8. No hay Default/dashboard todavía.
9. No hay tablas SQL.
10. No hay migración de la Factura Nº2 a SQL.
11. Omar va a generar un ZIP completo nuevo.
12. Omar anunció un CAMBIO DE PLANES que debe explicar antes de continuar cualquier implementación.

---

## 13. Primera acción obligatoria en la próxima sesión

Después de leer este ContextPack y el Prompt:

- esperar el ZIP completo nuevo;
- inspeccionarlo como única fuente de verdad;
- confirmar el estado real;
- luego escuchar primero el CAMBIO DE PLANES de Omar;
- recién después discutir arquitectura y próximo hito.

NO continuar automáticamente con:
- copiar Bootstrap;
- Site.Master;
- dashboard;
- SQL;
- H2.7;
- H3;
- migraciones;
- nuevas emisiones.
