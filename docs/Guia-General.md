# Guía general · SIGA Móvil

## Descargar y abrir el código

Cuando se autorice y exista el repositorio en GitHub, usa **Code → Download ZIP** y extrae el contenido completo. Abre la solución `.sln` de la práctica desde **Archivo → Abrir → Proyecto o solución** en Visual Studio. Conserva el `global.json` de la raíz. Si Visual Studio indica que falta MAUI o Android, no instales nada en la laptop de laboratorio: puedes consultar los archivos `.xaml` y `.cs` con un editor y ejecutar solo la prueba de lógica con el SDK .NET disponible.

## Compilar en GitHub (solo después de autorización)

1. En la cuenta u organización, revisa **Settings → Billing and licensing → Usage / Budgets**: minutos, almacenamiento y presupuesto de Actions. Si no puedes verificar el saldo o puede generar un cobro no autorizado, no inicies el flujo.
2. En **Actions → APK Android de laboratorio → Run workflow**, selecciona la práctica o grupo y `android-x64` (MEmu), `android-arm64` (teléfono compatible) o ambas. Empieza con una sola práctica y ABI. Marca la confirmación de cuota solo después del paso 1.
3. Descarga el artefacto APK y los registros de la ejecución. Verifica que el APK corresponda a la práctica y al ABI. Guarda el ID de la ejecución y el resultado; no publiques en Releases antes de probarlo y obtener autorización.

El flujo instala MAUI Android y el SDK Android solo en el runner de GitHub. Comprueba firma de depuración, API mínima 28, ABI, paquete y actividad de arranque; no sustituye las pruebas en dispositivo. La firma de depuración puede cambiar entre ejecuciones, por lo que esos APK no son aptos para distribución final ni garantizan actualizaciones sobre una instalación anterior.

## Instalar el APK

Descarga un APK a la vez. En MEmu, abre únicamente la instancia 0. Desde PowerShell, en la carpeta que contiene el APK (ejemplo con P03):

```powershell
$adb = 'C:\Program Files\Microvirt\MEmu\adb.exe'
& $adb devices -l
& $adb -s 127.0.0.1:21503 shell getprop ro.product.cpu.abilist
& $adb -s 127.0.0.1:21503 install -r '.\Practica03Movil-android-x64-lab.apk'
```

Si el serial no aparece, no uses otro dispositivo por defecto; revisa que la instancia 0 esté iniciada. Abre SIGA desde el lanzador. Para diagnosticar fallos usa `& $adb -s 127.0.0.1:21503 logcat -d -s AndroidRuntime` sin limpiar el historial del dispositivo. `INSTALL_FAILED_NO_MATCHING_ABIS` indica un APK incompatible con el ABI; `INSTALL_FAILED_UPDATE_INCOMPATIBLE` suele indicar firma distinta. No desinstales sin confirmar que es tu app y que puedes perder sus datos.

Para teléfono: Android 9 o posterior y ABI `arm64-v8a`. Transfiere el APK `android-arm64` de una fuente de confianza, ábrelo desde Archivos y, si Android lo requiere, permite temporalmente la instalación desde esa fuente. Revoca el permiso al terminar. Las pruebas físicas quedan a cargo de la estudiante.

## Ejecutar solo las pruebas de lógica

Desde la raíz, con .NET 9.0.311 y sin workload de Android:

```powershell
dotnet run --project scripts/PruebasLogica
```

El arnés usa las mismas clases C# que las pantallas, sin paquetes de pruebas externos. No valida la interfaz ni el arranque en Android.
