# P04 · Informe técnico

- Archivos: solución y proyecto `Practica04Movil`, `App.cs`, `MauiProgram.cs`, `MainPage.xaml` y su código asociado, `FlightRegistration.cs`, manifiesto e inicio Android, icono y pantalla de arranque.
- Funciones: formulario con cuatro estados, campos obligatorios, ciudades distintas, pasajeros enteros de 1 a 300, resumen y limpieza del formulario.
- Dependencias: .NET SDK 9.0.311, MAUI 9.0.120; Android API 28 como mínimo.
- Ejecución: desde la raíz, `dotnet run --project scripts/PruebasLogica -- 04`. Para la app, instalar el APK de laboratorio generado por el workflow autorizado (`android-x64` en MEmu, `android-arm64` en teléfono compatible).
- Resultados: 14/14 en lógica. En MEmu se verificaron apertura, obligatorios, estado, ciudades iguales sin distinguir mayúsculas, rechazo de 0/301, aceptación de 1/300, resumen y limpieza. El campo numérico impidió introducir `abc`; el rechazo por `int.TryParse` se cubrió en lógica.
- Evidencias: [capturas de MEmu](../evidencias/Practica04Movil/). APK x64 y arm64 generados; arm64 sin prueba física.
