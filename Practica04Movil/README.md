# Práctica 04 · SIGA Móvil

**Objetivo:** Validar un formulario y mostrar el resumen de un vuelo sin guardarlo.

## Requisitos, descarga e instalación

Para instalar basta Android 9+ y un APK para el ABI correcto. Para consultar el código abre [`Practica04Movil.sln`](./Practica04Movil.sln) en Visual Studio. Consulta la [guía general](../docs/Guia-General.md) para descargar el ZIP y el APK de GitHub cuando estén disponibles e instalar en MEmu (`Practica04Movil-android-x64-lab.apk`) o teléfono (`Practica04Movil-android-arm64-lab.apk`). En el lanzador aparece como **SIGA P04**. No hay APK publicado todavía.

## Cómo leer el código

`MainPage.xaml` define los controles; `MainPage.xaml.cs` responde a los botones y actualiza la etiqueta de resultado. `FlightRegistration.cs` comprueba los campos obligatorios, recorta espacios y compara origen y destino sin distinguir mayúsculas. `int.TryParse` evita errores con texto y el intervalo `1..300` incluye ambos extremos. El `Picker` muestra Programado, En vuelo, Aterrizado y Cancelado. Limpiar borra los campos, el resumen y la selección.

## Pruebas y evidencias

Sigue [PRUEBAS.md](PRUEBAS.md) y registra por separado resultados de MEmu y teléfono. Las pruebas de lógica no verifican cómo se ve o responde la pantalla.

## Si algo falla

Si se rechazan los pasajeros, evita decimales y usa un entero de 1 a 300. Si se rechaza la ruta, usa ciudades distintas y verifica que elegiste un estado. Para errores de instalación o arranque, consulta la [guía general](../docs/Guia-General.md).

## Actividad complementaria

Prueba el mismo vuelo con los cuatro estados. Explica por qué el resumen se reemplaza en vez de agregar un elemento a una lista.
