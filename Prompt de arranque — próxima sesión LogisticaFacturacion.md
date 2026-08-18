Buen día.

Vamos a continuar el proyecto `LogisticaFacturacion.ArcaPilot`.

Primero lee COMPLETO el ContextPack de cierre del 15/08/2026 y este Prompt.

Después espera a que yo te entregue el ZIP completo más reciente.

REGLA PRINCIPAL:

El ZIP que yo entregue será la ÚNICA FUENTE DE VERDAD del código.

No asumas que los archivos son iguales a los de una conversación anterior.

Antes de proponer o modificar algo:

1. inspecciona la estructura real del ZIP;
2. lee `AGENTS.md`;
3. lee `docs/PROJECT_STATUS.md`;
4. inspecciona los archivos reales relevantes;
5. reconstruye el estado;
6. confirma si coincide con el ContextPack;
7. recién después proponemos el siguiente paso.

No inventes clases, archivos, métodos ni estado del proyecto.

No hagas cambios sólo por memoria del chat.

## Estado esperado al comenzar

H2.6B — APROBADO  
H2.6C0A — APROBADO  
H2.6C0B — APROBADO  
H2.6C1 — APROBADO

Debe existir una Factura C real de homologación:

- PV 4
- tipo 11
- número 2
- importe 185000
- estado `AUTORIZADA_PENDIENTE_DOCUMENTO`

El store activo debe estar bajo `RutaDatosAplicacion`.

Debe existir un marcador de migración válido.

La Factura Nº2 debe continuar siendo Version 1.

El nuevo `OperacionEmisionStore` debe soportar:

- V1 estricto: 38 elementos;
- V2 estricto: 43 elementos.

V2 agrega:

- FechaDocumentacion
- RutaQrRelativa
- HashQrSha256
- RutaPdfRelativa
- HashPdfSha256

`COMPLETADA` solamente existe en V2.

H2.6B debe continuar creando V1.

No debe existir promoción automática de V1 a V2.

## Configuración actual

`LogisticaFacturacion.ini`:

Logs:
`C:\EDMS\Logs`

DocumentosFacturas:
`C:\Users\omard\Documents\LogisticaFacturacion-Secrets\Homologacion\Facturas`

DatosAplicacion:
`C:\Users\omard\Documents\LogisticaFacturacion-Secrets\Homologacion\Datos`

Trabajo:
`C:\Users\omard\Documents\LogisticaFacturacion-Secrets\Homologacion\Trabajo`

ConnectionString actualmente vacía.

## Próximo trabajo

El siguiente hito previsto es:

`H2.6C2 — verificación fiscal documental del comprobante autorizado pendiente`.

NO implementarlo inmediatamente.

Primero inspeccionar el ZIP real.

Después analizar conmigo el diseño exacto.

Dirección conceptual acordada:

- tomar el comprobante Nº2 pendiente;
- autenticar mediante infraestructura existente;
- utilizar únicamente `FECompConsultar`;
- comparar estrictamente ARCA contra el snapshot durable;
- si coincide, considerar la verificación fiscal satisfactoria;
- si no coincide, bloquear documentación;
- no modificar todavía la operación;
- no convertir V1→V2;
- no generar QR;
- no generar PDF;
- no pasar a COMPLETADA;
- jamás llamar `FECAESolicitar` desde H2.6C2.

Antes de implementar debemos inspeccionar, entre otros:

- `Program.cs`
- `OperacionEmisionPiloto.cs`
- `OperacionEmisionStore.cs`
- `Wsfev1HomologacionClient.cs`
- modelos de `FECompConsultar`
- `WsaaTicketProvider.cs`
- `RutasPersistenciaAplicacion.cs`
- `ConfiguracionSistema.cs`
- `Logs.cs`
- `ArcaQrGenerator.cs`
- `FacturaPdfGenerator.cs`

Mantener el método colaborativo y profesional.

Si detectas una arquitectura mejor o un riesgo, indícalo antes de implementar.

No tocar áreas ya aprobadas sin evidencia concreta.