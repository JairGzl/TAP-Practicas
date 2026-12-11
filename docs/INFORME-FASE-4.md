# SIGA Móvil · Fase 4

- P10 conserva SQLite local con CRUD y filtros. `ServicioVuelos.cs` consulta los vuelos SQL mediante una URL configurable; la vista remota no permite operaciones de escritura local.
- P11 añade ubicación durante el uso, lectura manual, transmisión secuencial con cancelación y cinco segundos de espera entre ciclos. `ServidorVuelosApi-P11` conserva en memoria la última posición por vuelo y sirve `wwwroot/torre.html`. Los pasos de ejecución de ambas API y el script `database/ControlVuelos.sql` están en [servidores/README.md](../servidores/README.md).
- Ambas API compilaron sin advertencias y respondieron con JSON de `ControlVuelos.dbo.Vuelos` en la instancia local `SQLEXPRESS`. Se comprobó la marca de propiedad de la base existente antes de hacer consultas; las pruebas HTTP no escriben en SQL. `scripts/test-phase4-api.py` validó POST/GET, rechazo de valores inválidos, reemplazo por vuelo, fecha UTC y entrega HTTP de la torre con dos vuelos ficticios. Esta prueba no certifica el renderizado ni el GPS Android.
- [SqlClient 5.2.3](https://www.nuget.org/packages/Microsoft.Data.SqlClient/5.2.3) no figura afectado directamente por [CVE-2024-0056](https://github.com/advisories/GHSA-98g6-xh36-x2p7). Las API usan 6.1.8, que incorpora la [corrección de dependencias criptográficas](https://github.com/dotnet/SqlClient/issues/4843); la consulta de NuGet del proyecto P10 no reportó vulnerabilidades directas ni transitivas con los orígenes disponibles.

## SQLite y páginas de 16 KiB

En los seis APK originales P07–P09, `libe_sqlite3.so` coincide byte a byte con `SQLitePCLRaw.lib.e_sqlite3.android` 2.1.2, incorporado por `sqlite-net-pcl` 1.9.172 vía `bundle_green`. En ambos ABI sus segmentos `PT_LOAD` usan alineación de 4 KiB (`0x1000`). Se fijó solo el paquete nativo Android a 2.1.14 en P07–P11, sin cambios de esquema ni en P03–P06. En el AAR 2.1.14 ambos ELF tienen todos sus segmentos alineados a 16 KiB (`0x4000`) y offsets congruentes. `scripts/check-apk-alignment.py` comprueba el ELF y el ZIP de los APK firmados en CI; la verificación del AAR no reemplaza esa prueba.

## Pendientes de entrega

- Compilación MAUI de P10/P11 y regeneración de P07–P09 en ambas ABI. GitHub devolvió `404` al consultar la cuota de la cuenta con las credenciales disponibles; no se despachó CI sin confirmar el uso incluido. Tampoco se cambiaron presupuestos ni firewall.
- Validación de P10/P11 en MEmu API 28, incluida caída de API y cancelación de GPS simulado; no hay pruebas en teléfono. Las capturas históricas uniformes de P03–P07 no son evidencias visuales válidas. Una captura de prueba por `adb screencap` en el MEmu recuperado también resultó uniforme.

P07 pasó en MEmu la persistencia tras reiniciar y la cancelación y confirmación de eliminación, con verificación tras reabrir la app. Esta prueba usó el APK original, no el ejecutable con la dependencia de 16 KiB.
