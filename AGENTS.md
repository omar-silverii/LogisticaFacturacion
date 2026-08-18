# LogisticaFacturacion

- El proyecto utiliza C#, .NET Framework 4.8 y Visual Studio 2022.
- Inspeccionar los archivos reales antes de modificar.
- No inventar clases, archivos, contratos ni comportamiento.
- Verificar la documentación oficial actual de ARCA cuando corresponda.
- Producción permanece bloqueada hasta autorización explícita.
- No agregar URLs de producción.
- No guardar en código, configuración, logs ni repositorio PFX, contraseñas, claves privadas, Token, Sign, CMS, clave fiscal ni otros secretos.
- No agregar paquetes NuGet sin analizarlos y acordarlos primero.
- Realizar cambios pequeños, profesionales y validables.
- No mezclar varios hitos en una misma implementación.
- No ejecutar llamadas reales a ARCA con credenciales sin autorización explícita del usuario.
- Antes de implementar un nuevo hito importante, revisar `docs/PROJECT_STATUS.md`.
- Mantener compatibles y disponibles los hitos anteriores, salvo que exista una razón explícita para cambiarlos.

## Configuración y logging

- Toda ruta operativa configurable debe provenir de `LogisticaFacturacion.ini`; no hardcodear carpetas de instalación o de la empresa.
- Cargar el INI una sola vez al iniciar y compartir la misma configuración mediante `ConfiguracionSistema`; los componentes no deben releerlo ni depender de la consola.
- Las rutas configuradas pueden ser locales, unidades o rutas de servidor/UNC.
- Centralizar el logging mediante `Logs.LogProc` y `Logs.LogError`; no escribir archivos de log manualmente desde distintas clases.
- Ningún secreto ni dato fiscal protegido puede quedar en logs.
- Las connection strings pertenecen a la configuración y jamás deben escribirse en logs.
- No asumir que la ruta `Trabajo` es almacenamiento durable.
- Las persistencias activas deben tomar su raíz de `ConfiguracionSistema.Actual.RutaDatosAplicacion`.
- `%LOCALAPPDATA%` sólo puede conservarse como fuente legacy dentro de una migración explícita.
- Toda migración de persistencia crítica debe seguir `copy → validate → activate` y nunca eliminar automáticamente la fuente legacy.
- Si una persistencia nueva marcada como activa falta o está corrupta, bloquear; no realizar fallback silencioso al origen legacy.
- Mantener DPAPI `CurrentUser` hasta que exista una decisión arquitectónica explícita que cambie el modelo de protección.
- Cambiar una `RutaDatosAplicacion` ya activada requiere una migración futura explícita; no tratar la nueva raíz como otra migración automática desde `%LOCALAPPDATA%`.

## Versionado y evidencia documental del store

- Toda nueva versión del store debe conservar lectura explícita y estricta de las versiones anteriores soportadas.
- Nunca promover ni regrabar automáticamente un registro antiguo sólo por haber sido leído.
- El estado `COMPLETADA` requiere evidencia documental íntegra.
- Las referencias documentales persistidas deben ser relativas a `RutaDocumentosFacturas`, nunca rutas empresariales absolutas.
- Los hashes de evidencia documental usan SHA-256 hexadecimal canónico de 64 caracteres en mayúsculas.
- Al evolucionar una operación se debe conservar exactamente el mismo `IdOperacion`.
- La entropía DPAPI existente del store es parte del contrato de compatibilidad y no debe cambiar por una evolución del schema.

## Regla Unicode permanente

- Toda entrada externa debe decodificarse correctamente en su adaptador y normalizarse mediante Unicode NFC.
- Preservar el texto humano válido, incluidos acentos, `ñ`, diéresis, apóstrofos y demás símbolos admitidos.
- Nunca exigir sintaxis artificial al usuario ni eliminar o reemplazar silenciosamente caracteres inválidos; esos datos deben rechazarse.
- Codificar o escapar el texto únicamente en la frontera técnica de salida correspondiente.
- En la consola Windows del piloto, la lectura interactiva se realiza mediante `ConsolaUnicodeReader` y `ReadConsoleW`; el dominio no debe depender de esa implementación.

## Método permanente de cierre y continuidad de sesión

- Al cerrar una jornada, revisar el estado real del repositorio antes de documentar.
- `AGENTS.md` es único y permanente; sólo se modifica cuando aparece una nueva regla de trabajo duradera.
- `docs/PROJECT_STATUS.md` es único y vivo; se actualiza en cada cierre con el estado real, pruebas realizadas, decisiones, pendientes y próximo paso.
- No crear versiones duplicadas de `AGENTS.md` ni `PROJECT_STATUS.md`.
- Al finalizar una sesión, ChatGPT genera además un ContextPack y un Prompt de arranque para la próxima sesión.
- Omar genera después el ZIP completo del proyecto.
- En la siguiente sesión, ese ZIP completo más reciente será la única fuente de verdad del código.
- Antes de continuar, inspeccionar el ZIP real, leer `AGENTS.md` y `docs/PROJECT_STATUS.md` y reconstruir el estado.
- No continuar automáticamente un hito basándose únicamente en memoria de conversaciones anteriores.
