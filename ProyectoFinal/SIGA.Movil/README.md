# SIGA Móvil

Cliente Android en .NET 9 / MAUI 9 (API mínima 28), con interfaz en español. Usa el identificador `mx.edu.siga.proyectofinal` y conserva el arranque Android, recursos y versiones de SQLite de `Practica11Movil`. No comparte datos de aplicación con P11.

## Uso

- **Panel:** conexión al servidor, conteo de vuelos locales, vuelo remoto seleccionado, estado GPS y último envío confirmado de la sesión.
- **Vuelos locales:** altas, edición y baja confirmada en `siga.db3`. Filtra por estado y busca por número, ruta, aerolínea o piloto. El número se normaliza y es único. Estos datos no se publican ni se confunden con los IDs remotos.
- **Configuración:** IP/nombre y puerto persistentes; prueba `/api/health`. El valor inicial es `http://10.0.2.2:5001/` (emulador Android estándar). En un teléfono usa la IP LAN del servidor y el puerto configurado. HTTP está habilitado para laboratorio; no expongas ese servicio a Internet y usa HTTPS con un certificado válido fuera del laboratorio.
- **Vuelos del servidor:** lista de solo lectura de `/api/vuelos`; toca un vuelo para asociar el GPS a su ID y número del servidor.
- **GPS:** autoriza el uso de ubicación en primer plano. Envía una vez o cada ~5 segundos, según la duración de la lectura/red. Muestra coordenadas, hora de muestra y resultado. Cambiar de pantalla, ir al fondo o pulsar **Detener** cancela el ciclo. Solo HTTP 201 se considera confirmado; no se almacenan ni reenvían muestras pendientes.
- **Demostración:** busca `SIGA101` y `SIGA202` en el servidor y manda dos muestras ficticias en paralelo por ciclo. No solicita ni lee ubicación del dispositivo. El servidor debe tener ambas semillas.

## Comprobación

```sh
dotnet run --project ProyectoFinal/SIGA.Movil/Checks/Checks.csproj
python -B ProyectoFinal/SIGA.Movil/Checks/check_sqlite.py
dotnet build ProyectoFinal/SIGA.Movil/SIGA.Movil.csproj
```

Las comprobaciones independientes cubren las reglas, el contrato HTTP mediante un `HttpMessageHandler` de prueba y la consulta de búsqueda contra SQLite en memoria. Compilar y ejecutar la app requiere un entorno Android/MAUI ya preparado. En un dispositivo o emulador, verifica adicionalmente:

1. Registrar, buscar, filtrar, editar y borrar un vuelo local con el servidor desconectado; reabrir la app para comprobar persistencia.
2. Probar una dirección inválida, un servidor inaccesible y el servidor SIGA; seleccionar un vuelo remoto sin afectar el catálogo local.
3. Probar permiso GPS denegado y concedido, envío manual y periódico; confirmar que no se emiten nuevos envíos después de detener, cambiar de pantalla o ir al fondo.
4. Iniciar la demostración con ambas semillas y observar en el servidor dos vuelos con muestras simuladas y coordenadas cambiantes, sin solicitud de permiso GPS.

La compatibilidad nativa de 16 KiB debe validarse sobre el APK generado; conservar las dependencias de P11 no sustituye esta comprobación.
