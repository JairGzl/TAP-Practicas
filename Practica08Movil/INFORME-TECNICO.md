# P08 · Informe técnico

Implementación: `Vuelo.cs`, `BaseDatos.cs` y `MainPage.xaml(.cs)`. CRUD asíncrono con confirmación Sí/No, eliminación por Id y recarga desde SQLite.

MEmu: instalación y aceptación pendientes. ADB perdió conexión tras las pruebas de P07; no hay evidencia funcional ni capturas de P08.

Compilación: GitHub Actions [48849353046](https://github.com/JairGzl/TAP-Practicas/actions/runs/48849353046), éxito para Android x86_64 y arm64-v8a. Las dos arquitecturas se verificaron por integridad ZIP y biblioteca nativa de SQLite; arm64 no se ejecutó en teléfono físico. Android mínimo: API 28; MAUI 9.0.120; sqlite-net-pcl 1.9.172. Instalar el APK de la ABI correspondiente y abrir SIGA. La compilación avisa que la biblioteca SQLite de esta versión no está alineada a páginas de 16 KB.
