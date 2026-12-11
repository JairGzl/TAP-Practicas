# Estado del proyecto

Fases 0 a 2: estructura local y código P03–P06. P07–P11, servidores y base de datos siguen reservados.

## Alcance técnico de las entregas

Priorizar programación, compilación, pruebas funcionales y corrección de errores. Publicar en GitHub solo con autorización explícita. Evitar auditorías redundantes. La documentación académica se prepara externamente: no producir manuales extensos, Word, PDF, reportes académicos ni respuestas a cuestionarios.

Por práctica, entregar únicamente un informe técnico breve en `PracticaNNMovil/INFORME-TECNICO.md`: archivos creados, funcionalidades, dependencias, ejecución básica, pruebas realizadas y resultados. Guardar las capturas reales en `evidencias/PracticaNNMovil/`, identificadas por caso y entorno (MEmu o teléfono; simulada o física cuando aplique). Enlazar las evidencias desde el informe y marcar como pendiente lo que no se haya probado.

| Elemento | Selección |
| --- | --- |
| SDK .NET | 9.0.311 exacto (`global.json`) |
| Workload del runner | `maui-android`, conjunto [9.0.311](https://www.nuget.org/packages/Microsoft.NET.Workloads.9.0.300/9.311.0) (se fija en el workflow, no en el SDK local) |
| Controles MAUI | 9.0.120 |
| Android | Compila con API 35 y build-tools 35.0.0; mínimo API 28; Microsoft JDK 17 en el runner |
| APK de laboratorio | Debug autocontenido respecto al despliegue rápido, firma de depuración, un ABI por APK: `android-x64` o `android-arm64` |

Al fijar el workload en `global.json`, el SDK local no podía compilar ni el arnés sin Android (MSB4242). Se movió la fijación al workflow; no se instaló ningún workload local. [.NET MAUI 9](https://dotnet.microsoft.com/platform/support/policy/maui) terminó soporte el 12 de mayo de 2026 y [.NET 9](https://dotnet.microsoft.com/platform/support/policy/dotnet-core) el 10 de noviembre de 2026. Se conservan por la guía académica. No se deben usar estos APK en producción; cualquier migración se decide explícitamente.

## Verificado y pendiente

- Lógica C# compilada y ejecutada: P03 5/5 y P04 14/14.
- Código fuente publicado en el [repositorio privado](https://github.com/JairGzl/TAP-Practicas). GitHub Actions habilitado y workflow activo.
- CI autorizado tras comprobación manual de la cuota. El primer run (`48837352796`) falló con `sdkmanager: command not found`; se corrigió la detección del SDK del runner.
- Compilaciones correctas: [P03/P04](https://github.com/JairGzl/TAP-Practicas/actions/runs/48837808290) y [P05/P06](https://github.com/JairGzl/TAP-Practicas/actions/runs/48843999296). Ocho APK locales en `artifacts/apk/`, con manifiesto `SHA256-P03-P06.txt`. Los artefactos de Actions se eliminaron tras conservarlos y verificarlos.
- Se instalaron los cuatro APK x86_64 en MEmu Android 9 (API 28). Resultados y capturas por práctica. Los APK arm64 se verificaron estáticamente; no hubo pruebas en teléfono físico.
