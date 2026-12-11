# P09 · Informe técnico

Implementación: `Vuelo.cs`, `BaseDatos.cs` y `MainPage.xaml(.cs)`. CRUD, búsqueda por número/origen/destino mediante LIKE parametrizado y filtro por estado; las operaciones exitosas restablecen los filtros.

SQLite local: 8/8 consultas con la expresión SQL de la aplicación y los datos de aceptación; AM101=1, Saltillo=2, Monterrey=2, AM=3, ZZ999=0, Mostrar todos=5, AM+Programado=2 y Cancelado=1. No sustituye pruebas en Android. MEmu: instalación, CRUD sobre resultados filtrados, persistencia y capturas pendientes por pérdida de ADB.

Compilación: GitHub Actions [48849353046](https://github.com/JairGzl/TAP-Practicas/actions/runs/48849353046), éxito para Android x86_64 y arm64-v8a. Las dos arquitecturas se verificaron por integridad ZIP y biblioteca nativa de SQLite; arm64 no se ejecutó en teléfono físico. Android mínimo: API 28; MAUI 9.0.120; sqlite-net-pcl 1.9.172. Instalar el APK de la ABI correspondiente y abrir SIGA. La compilación avisa que la biblioteca SQLite de esta versión no está alineada a páginas de 16 KB.
