# Casos de prueba · P04

Datos base (salvo indicación): `MX101`, `Saltillo`, `Monterrey`, `Programado`, `12`.

| Caso | Acción | Resultado esperado | MEmu | Teléfono |
| --- | --- | --- | --- | --- |
| 04-01 | Dejar un campo vacío; repetir por campo y sin estado | Aviso de campos obligatorios. Repetir con espacios. | Pendiente | Pendiente |
| 04-02 | Origen `Saltillo`, destino `sAlTiLLo` | Aviso de origen y destino diferentes. | Pendiente | Pendiente |
| 04-03 | Pasajeros `0` | Rechazado: entero de 1 a 300. | Pendiente | Pendiente |
| 04-04 | Pasajeros `1` | Resumen con los cinco datos y 1 pasajero. | Pendiente | Pendiente |
| 04-05 | Pasajeros `300` | Resumen con 300 pasajeros. | Pendiente | Pendiente |
| 04-06 | Pasajeros `301` | Rechazado: entero de 1 a 300. | Pendiente | Pendiente |
| 04-07 | Pegar `abc`; repetir con `1.5` | Rechazado si el teclado permite capturarlo; si lo bloquea, probar la lógica por consola. | Pendiente | Pendiente |
| 04-08 | Repetir con cada opción del Picker | El resumen muestra el estado elegido. | Pendiente | Pendiente |
| 04-09 | Tocar Limpiar tras registrar | Entradas, selección y resumen se vacían. | Pendiente | Pendiente |

**Resultado real de lógica C#: 14/14 casos pasaron** con el SDK .NET 9.0.311. El APK y la UI no se han probado.

**Evidencia MEmu:** pendiente; anota caso, ABI, APK y archivo de captura.

**Evidencia física:** pendiente; anota caso, modelo, Android, ABI, APK y archivo de captura.
