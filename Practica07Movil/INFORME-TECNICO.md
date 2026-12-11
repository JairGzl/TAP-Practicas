# P07 · Informe técnico

Implementación: `Vuelo.cs`, `BaseDatos.cs` y `MainPage.xaml(.cs)`. CRUD asíncrono en `vuelos.db3`, selección individual y eliminación con confirmación.

MEmu API 28: se registraron cinco vuelos en varios intentos del arnés. Se rechazó origen vacío, se cambió AM303 a Aterrizado sin duplicarlo, se comprobó Limpiar y se verificaron los cinco registros y el estado actualizado al forzar el cierre y reabrir. Capturas reales en `evidencias/Practica07Movil/`. Pendientes: persistencia después del reinicio de Android, eliminación persistente y operación con Internet deshabilitado. Deshabilitar Wi-Fi desconectó ADB; se reactivó desde Android. Después del reinicio de MEmu, ADB volvió a perder conexión.

Compilación: GitHub Actions [48849353046](https://github.com/JairGzl/TAP-Practicas/actions/runs/48849353046), éxito para Android x86_64 y arm64-v8a. Las dos arquitecturas se verificaron por integridad ZIP y biblioteca nativa de SQLite; arm64 no se ejecutó en teléfono físico. Android mínimo: API 28; MAUI 9.0.120; sqlite-net-pcl 1.9.172. Instalar el APK de la ABI correspondiente y abrir SIGA. La compilación avisa que la biblioteca SQLite de esta versión no está alineada a páginas de 16 KB.
