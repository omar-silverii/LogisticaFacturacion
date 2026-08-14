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

## Regla Unicode permanente

- Toda entrada externa debe decodificarse correctamente en su adaptador y normalizarse mediante Unicode NFC.
- Preservar el texto humano válido, incluidos acentos, `ñ`, diéresis, apóstrofos y demás símbolos admitidos.
- Nunca exigir sintaxis artificial al usuario ni eliminar o reemplazar silenciosamente caracteres inválidos; esos datos deben rechazarse.
- Codificar o escapar el texto únicamente en la frontera técnica de salida correspondiente.
- En la consola Windows del piloto, la lectura interactiva se realiza mediante `ConsolaUnicodeReader` y `ReadConsoleW`; el dominio no debe depender de esa implementación.
