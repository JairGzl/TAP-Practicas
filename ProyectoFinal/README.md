# SIGA — Sistema Integral de Gestión Aeronáutica

Demostración académica basada en P11/P10. No es un sistema de navegación ni un servicio público.

```text
Android (SQLite: CRUD independiente)
   └── HTTP/JSON: consulta de vuelos remotos + envío de ubicaciones
         └── API ASP.NET Core :5001 ── ADO.NET ── SQL Server
               └── Torre web: consulta de API y radar Canvas
```

- `SIGA.sln`: solución Visual Studio 2022 Community con .NET 9 y carga MAUI Android. `SIGA.Movil/`: app XAML/C#; API mínima 28 y paquete `mx.edu.siga.proyectofinal`. Los vuelos locales no se sincronizan ni autorizan envíos; el servidor identifica los envíos mediante ID y número del vuelo remoto.
- `SIGA.Servidor/`: API y `wwwroot/torre.html`. `Database/`: script SQL idempotente para `SIGA_ProyectoFinal`. `Vuelos.Id` 1:N `PosicionesVuelo.VueloId`; la API impide eliminar vuelos con historial (`409`).
- `Tests/`: pruebas técnicas y compilación/verificación de APK. `Evidencias/`: capturas reales, no ejemplos recreados.

## Arranque

1. Ejecuta `Database/SIGA_ProyectoFinal.sql` con SQL Server Express o LocalDB mediante SSMS o `sqlcmd -b`. No uses la base `ControlVuelos`. Ajusta la clave de configuración `ConnectionStrings:ControlVuelos` (o la variable `ConnectionStrings__ControlVuelos`) para tu instancia de SQL Server, conservando `Database=SIGA_ProyectoFinal` y usando autenticación integrada cuando sea posible.
2. Desde `ProyectoFinal`, ejecuta `dotnet run --project SIGA.Servidor`. Comprueba `http://localhost:5001/api/health` y abre `http://localhost:5001/torre.html`.
3. En Android configura la IP alcanzable del equipo servidor y puerto `5001`. Para acceso fuera de loopback, configura la escucha de Kestrel en la IP LAN pertinente y permite únicamente el acceso en la red de laboratorio. No publiques ni reenvíes el puerto a Internet: no hay autenticación y HTTP no cifra coordenadas. Usa datos ficticios y no desactives el firewall.
4. En la app, consulta los vuelos del servidor y abre el monitor. El modo demostración identifica las posiciones de `SIGA101` y `SIGA202` como simuladas. Para GPS físico se requiere permiso de ubicación durante el uso y un dispositivo real.

## API

| Método | Ruta | Uso |
|---|---|---|
| GET | `/api/health` | Disponibilidad del servidor y de SQL |
| GET / POST | `/api/vuelos` | Catálogo remoto / alta |
| GET / PUT / DELETE | `/api/vuelos/{id}` | Detalle / modificación / baja |
| GET / POST | `/api/posiciones` | Última posición por vuelo / registro de posición |
| GET | `/api/posiciones/{numeroVuelo}` | Historial |

La app utiliza eventos XAML (`Clicked`, selección, búsqueda), `CollectionView` con binding, SQLite, `HttpClient` y JSON. El monitor usa tareas asíncronas cancelables; la torre consulta la API aproximadamente cada dos segundos sin solapar peticiones de radar. Verde: hasta 30 s; naranja: más de 30 s; gris: sin posición.

El workflow manual `APK SIGA Proyecto Final` requiere confirmar cuota. Verifica firma de prueba, ABI, API mínima y alineación ELF/ZIP de 16 KiB antes de subir los APK y `SHA256SUMS.txt`. No ejecuta las prácticas originales.
