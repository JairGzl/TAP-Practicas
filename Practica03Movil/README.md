# Práctica 03 · SIGA Móvil

**Objetivo:** Capturar un número de vuelo y mostrar una consulta simulada.

## Requisitos, descarga e instalación

Para instalar basta Android 9+ y un APK para el ABI correcto. Para consultar el código abre [`Practica03Movil.sln`](./Practica03Movil.sln) en Visual Studio. Consulta la [guía general](../docs/Guia-General.md) para descargar el ZIP y el APK de GitHub cuando estén disponibles e instalar en MEmu (`Practica03Movil-android-x64-lab.apk`) o teléfono (`Practica03Movil-android-arm64-lab.apk`). En el lanzador aparece como **SIGA P03**. No hay APK publicado todavía.

## Cómo leer el código

`MainPage.xaml` define los controles; `MainPage.xaml.cs` responde a los botones y actualiza la etiqueta de resultado. `FlightQuery.cs` comprueba si el número está vacío o contiene solo espacios y recorta los espacios de los extremos. Consultar muestra un mensaje: no usa una base de datos ni Internet. Información abre un diálogo y Limpiar borra el campo y el resultado.

## Pruebas y evidencias

Sigue [PRUEBAS.md](PRUEBAS.md) y registra por separado resultados de MEmu y teléfono. Las pruebas de lógica no verifican cómo se ve o responde la pantalla.

## Si algo falla

Si no aparece el resultado, comprueba que el número no esté vacío ni contenga solo espacios. Para errores de instalación o arranque, consulta la [guía general](../docs/Guia-General.md).

## Actividad complementaria

Añade un caso manual con otro número ficticio, como `AB202`, y verifica que Información no borre la captura.
