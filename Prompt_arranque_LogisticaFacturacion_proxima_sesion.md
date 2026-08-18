# Prompt de arranque — próxima sesión LogisticaFacturacion

Buen día.

Vamos a continuar el proyecto `LogisticaFacturacion`.

Primero lee COMPLETO el archivo:

`ContextPack — LogisticaFacturacion — cierre 18-08-2026.md`

Después espera a que yo te entregue el ZIP completo más reciente.

REGLA PRINCIPAL:

El ZIP que yo entregue será la ÚNICA FUENTE DE VERDAD del código y de la estructura actual.

No asumas que los archivos son iguales a una conversación anterior.

Antes de proponer o modificar algo:

1. inspecciona la estructura real del ZIP;
2. lee `AGENTS.md` si existe;
3. lee `docs/PROJECT_STATUS.md` si existe;
4. inspecciona los archivos reales relevantes;
5. reconstruye el estado actual;
6. confirma si coincide con el ContextPack;
7. recién después discutimos el siguiente paso.

No inventes clases, tablas, páginas, archivos, controles, servicios ni estado del proyecto.
No hagas cambios sólo por memoria del chat.
No reescribas áreas ya aprobadas sin evidencia concreta.

## Estado esperado al comenzar

H2.6C está formalmente cerrado y APROBADO.

La Factura C real de homologación:
- PV 4
- tipo 11
- número 2
- importe 185000
- `Version = 2`
- `Estado = COMPLETADA`

Tiene QR/PDF y hashes validados.
NO debe reemitirse.

SQL Server todavía no está implementado.
Cuando se implemente, la decisión actual es usar `System.Data.SqlClient`.

Existe un nuevo ASP.NET Web Site:
`LogisticaFacturacion.Web`

Esperado dentro del ZIP:
- `Web.config`
- `Site.master`
- `Site.master.cs`
- `App_Code/`
- `Content/`
- `Scripts/`

Todavía no debería tener:
- Bootstrap copiado;
- dashboard;
- Default.aspx funcional;
- tablas SQL;
- acceso SQL;
- migración de la Factura Nº2;
- autenticación;
- integración ARCA desde web.

## MUY IMPORTANTE

Al cerrar la sesión del 18/08/2026 yo informé que hablé con gente de mi trabajo y que HAY UN CAMBIO DE PLANES.

Por eso:

NO continúes automáticamente con WebForms, Site.Master, Bootstrap, SQL, H2.7, H3 ni ninguna implementación.

Después de inspeccionar el ZIP y confirmar el estado, primero espera que te explique el cambio de planes.

Quiero que mantengamos el método colaborativo:
yo puedo aportar la necesidad o idea mínima y vos actuás como ingeniero del sistema, analizás implicaciones, proponés el camino profesional, discutimos decisiones importantes y recién después Codex implementa.

ChatGPT analiza/diseña/revisa.
Codex modifica el repositorio.

Producción continúa bloqueada hasta decisión explícita.
