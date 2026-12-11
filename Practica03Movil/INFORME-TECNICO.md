# P03 · Informe técnico

- Archivos: solución y proyecto `Practica03Movil`, `App.cs`, `MauiProgram.cs`, `MainPage.xaml` y su código asociado, `FlightQuery.cs`, manifiesto e inicio Android, icono y pantalla de arranque.
- Funciones: consulta simulada por número de vuelo, rechazo de vacíos y espacios, limpieza e información de versión.
- Dependencias: .NET SDK 9.0.311, MAUI 9.0.120; Android API 28 como mínimo.
- Ejecución: desde la raíz, `dotnet run --project scripts/PruebasLogica -- 03`. Para la app, instalar el APK de laboratorio generado por el workflow autorizado (`android-x64` en MEmu, `android-arm64` en teléfono compatible).
- Resultados: 5/5 en lógica; en MEmu se observaron apertura, rechazo de vacío y espacios, consultas MX101 y AM250, recorte, limpieza e Información en varias ejecuciones. El arnés presentó intermitencias de entrada; no se declara una corrida integral verde.
- Evidencias: [capturas de MEmu](../evidencias/Practica03Movil/). APK x64 y arm64 generados; arm64 sin prueba física.
