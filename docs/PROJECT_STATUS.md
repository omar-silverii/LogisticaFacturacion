# Estado del proyecto LogisticaFacturacion

Estado validado al 13 de agosto de 2026.

## Proyecto

- Proyecto: `LogisticaFacturacion.ArcaPilot`.
- Tipo: aplicación de consola C#.
- Framework: .NET Framework 4.8.

## Hitos validados

- H1.1 PFX: **APROBADO**.
- H1.2 TRA/CMS: **APROBADO**.
- H1.3 LoginCms WSAA homologación: **APROBADO**.
- H1.4 FEDummy WSFEv1 homologación: **APROBADO**.
- H1.5 FEParamGetPtosVenta: inicialmente devolvió `502 - Sin Resultados`; no se falseó el resultado.
- H1.5b FEParamGetTiposCbte: **APROBADO**; la respuesta real incluyó 36 tipos de comprobante.
- H1.6 FECompUltimoAutorizado: **APROBADO**.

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

## Pendiente técnico conocido

- Se observó `coe.alreadyAuthenticated` cuando se solicita un TA nuevo demasiado pronto.
- Todavía no existe una estrategia definitiva de reutilización o persistencia segura del TA.
- No resolver este pendiente automáticamente junto con otros hitos sin analizarlo primero.

## Próximo hito acordado

H1.7: primera llamada real a FECAESolicitar, exclusivamente en HOMOLOGACIÓN.

Antes de implementar H1.7:

- Revisar el manual y WSDL oficial vigentes.
- Definir junto con el usuario los datos exactos del comprobante de prueba.
- Verificar todos los campos obligatorios actuales.
- Consultar FECompUltimoAutorizado y utilizar el siguiente número.
- No hardcodear la numeración.
- No emitir hasta que el diseño del comprobante haya sido acordado.

## Fuera de alcance por ahora

- Producción.
- Gmail.
- PDF y QR.
- Arquitectura definitiva.
- Múltiples comprobantes.
- Persistencia definitiva del TA.

## Seguridad

No incluir en la documentación, código, configuración, logs ni repositorio credenciales, Token, Sign, CMS, contraseñas, PFX, claves privadas, clave fiscal ni CUIT completa.
