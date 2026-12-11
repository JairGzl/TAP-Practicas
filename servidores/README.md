# Servidores SIGA · P10 y P11 (.NET 9)

Ejecuta los comandos de PowerShell desde la raíz del repositorio. Se requiere el SDK .NET 9 indicado por `global.json` y SQL Server Express o LocalDB. No se requiere un workload de MAUI.

## Preparar `ControlVuelos`

Para SQL Server Express local:

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -b -f 65001 -i database/ControlVuelos.sql
```

Si usas LocalDB, sustituye `'.\SQLEXPRESS'` por `'(localdb)\MSSQLLocalDB'`. El script crea `ControlVuelos`, `dbo.Vuelos` y tres vuelos de ejemplo. Se puede ejecutar de nuevo: solo inserta ejemplos faltantes y no actualiza los existentes. Si ya existe una base sin el marcador `TAP_Practicas_ControlVuelos=lab-v1`, se detiene sin adoptarla ni modificarla. Si el primer intento se interrumpe después de crear la base pero antes de confirmar el esquema, el siguiente intento también se detiene sin el marcador; revisa esa base antes de decidir cómo recuperarla.

## Ejecutar las API

Abre una terminal por práctica. La configuración predeterminada apunta a LocalDB. Para Express, define esta variable en **cada** terminal antes de ejecutar `dotnet run`:

```powershell
$env:ConnectionStrings__ControlVuelos = 'Server=.\SQLEXPRESS;Database=ControlVuelos;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5'
```

```powershell
# Terminal 1
 dotnet run --project servidores/ServidorVuelosApi-P10
# Terminal 2
 dotnet run --project servidores/ServidorVuelosApi-P11
```

| Servidor | Ruta | Resultado |
| --- | --- | --- |
| P10 `http://localhost:5000` y P11 `http://localhost:5001` | `GET /api/vuelos` | Lista SQL ordenada por `id` con `numero`, `origen`, `destino` y `estado`. Si falla la consulta, devuelve `503` sin detalles internos. |
| P11 | `POST /api/posiciones` | Recibe `numero`, `latitud` [-90, 90], `longitud` [-180, 180] y `fecha` ISO 8601. Responde `200` con la posición o `400` si no es válida. Persiste solo en memoria la última recepción por número, normalizado a mayúsculas, con fecha UTC asignada por el servidor. |
| P11 | `GET /api/posiciones` | Lista las últimas posiciones. Empieza vacía y se pierde al reiniciar. |
| P11 | `/torre.html` (también desde `/`) | Radar esquemático y tabla de posiciones. Actualización cada 2 s tras cada consulta; naranja después de 30 s, conserva los últimos datos si falla la API. |

`localhost` solo funciona desde el equipo que ejecuta la API. Para una prueba desde otro equipo en una red de laboratorio autorizada, cambia la escucha con `-- --urls http://<IP-LAN-DEL-SERVIDOR>:5001` (o 5000 para P10) y usa esa IP y puerto en el cliente. Estas API de laboratorio no tienen autenticación. No las publiques en Internet, no envíes ubicaciones personales y limita `TrustServerCertificate=True` a la configuración local de laboratorio.

## Verificar con datos simulados

En MEmu, si el transporte ADB admite `reverse`, usa `adb -s <serial> reverse tcp:5000 tcp:5000` para P10 o `adb -s <serial> reverse tcp:5001 tcp:5001` para P11. La URL `127.0.0.1` de cada app solo alcanza su API en el host si se configuró ese reenvío; si no está disponible, usa la IP autorizada de laboratorio descrita arriba.

Con las dos API iniciadas y P11 recién arrancada, ejecuta `python scripts/test-phase4-api.py`. El script hace peticiones HTTP al servidor real y publica dos vuelos ficticios. Abre <http://localhost:5001/torre.html> para ver los puntos; los registros cambiarán de verde a naranja al superar 30 s. Reinicia P11 para repetir la prueba desde una lista vacía.
