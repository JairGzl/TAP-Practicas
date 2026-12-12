# SIGA Proyecto Final - Resultados tecnicos

Fecha: 11 de diciembre de 2026

## Pruebas aprobadas

- Compilacion ASP.NET Core Release: correcta.
- Logica movil C#: 22/22.
- SQLite: 6/6 casos.
- Radar Canvas: 2/2.
- Integracion API y SQL Server: 4/4 grupos.
- CRUD de vuelos: aprobado.
- Validacion HTTP 400, 404 y 409: aprobada.
- Registro de posiciones HTTP 201: aprobado.
- Eliminacion HTTP 204: aprobada.
- Proteccion del historial: aprobada.
- Torre web y consultas periodicas: operativas.
- SQL Server Express: operativo.

## Pendientes

- Compilacion APK arm64 y x86_64.
- Verificacion de firma y alineacion de 16 KiB.
- Ejecucion en Android.
- GPS fisico.
- Validacion visual de evidencias.
- Publicacion de Release.

## Limitaciones

Sistema exclusivamente academico.
Las coordenadas probadas son simuladas.
HTTP local sin autenticacion ni cifrado.
No exponer el servidor a Internet.

## Validacion funcional en Android - 11/12/2026

- Instalacion y ejecucion en MEmu x86_64: correcta.
- Registro y consulta de vuelos SQLite: correctos.
- CRUD local: funcional segun pruebas manuales reportadas.
- Conexion Android con API REST: correcta.
- Consulta de vuelos SQL Server: correcta.
- Seleccion de vuelos remotos: correcta.
- Transmision de coordenadas desde MEmu: correcta.
- Almacenamiento de posiciones SQL Server: correcto.
- Consulta de historial en torre de control: correcta.
- APK ARM32, ARM64 y x86_64 publicados.
- Integridad SHA-256 verificada.

### Limitaciones conocidas

- Reloj de MEmu desfasado respecto al servidor UTC.
- Actualizacion temporal del radar pendiente de reconfirmacion.
- GPS en dispositivo fisico pendiente.
- Superposicion de algunas etiquetas del radar.
- Sistema academico de laboratorio, no apto para aviacion real.
- Comunicacion HTTP limitada a entornos de prueba.

### Dictamen

Funcional para demostracion academica, con las limitaciones indicadas.
