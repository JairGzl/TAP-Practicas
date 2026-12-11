# P04 · Informe técnico

- Archivos: solución y proyecto `Practica04Movil`, `App.cs`, `MauiProgram.cs`, `MainPage.xaml` y su código asociado, `FlightRegistration.cs`, manifiesto e inicio Android, icono y pantalla de arranque.
- Funciones: formulario con cuatro estados, campos obligatorios, ciudades distintas, pasajeros enteros de 1 a 300, resumen y limpieza del formulario.
- Dependencias: .NET SDK 9.0.311, MAUI 9.0.120; Android API 28 como mínimo.
- Ejecución: desde la raíz, `dotnet run --project scripts/PruebasLogica -- 04`. Para la app, instalar el APK de laboratorio generado por el workflow autorizado (`android-x64` en MEmu, `android-arm64` en teléfono compatible).
- Resultados: 14/14 pruebas de lógica correctas, incluidos 0, 1, 300, 301 y texto no numérico. APK e interfaz pendientes. Sin capturas reales disponibles.
