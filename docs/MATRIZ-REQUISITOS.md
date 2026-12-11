# Matriz de requisitos

Implementado significa presente en código; las pruebas de consola no sustituyen la aceptación Android.

| ID | Requisito | Estado / Verificación |
| --- | --- | --- |
| F0-01 | Raíz existente, estructura, Git local y matriz | Implementado |
| P03-01 | Número, consulta, validación de vacío/espacios y recorte | Implementado; lógica probada |
| P03-02 | Limpiar campo y resultado; Información con texto y versión | Implementado; prueba Android pendiente |
| P03-03 | Siete casos manuales base | Documentados; [casos](../Practica03Movil/PRUEBAS.md) |
| P04-01 | Número, origen, destino, estado; cuatro opciones del Picker | Implementado; lógica probada, Picker por verificar en Android |
| P04-02 | Obligatorios, ciudades distintas sin distinguir mayúsculas, resumen | Implementado; lógica probada |
| P04-03 | `int.TryParse`, límites 1–300, valores 0/1/300/301 y texto | Implementado; lógica probada |
| P04-04 | Limpiar todo, incluida la selección | Implementado; [casos manuales](../Practica04Movil/PRUEBAS.md) pendientes |
| CI-01 | Ejecutar manualmente por práctica o grupo; dos ABI y API 28; firma y registros | Flujo preparado; cuota y ejecución pendientes |
| P05 | Colección observable, plantilla, alta múltiple, contador, aerolínea, duplicados, memoria | Fase 2; pendiente |
| P06 | Selección, edición con `IndexOf`, botones, contador, piloto y datos en memoria | Fase 2; pendiente |
| P07 | SQLite, tabla Vuelos, clave incremental, carga y persistencia, eliminación complementaria | Fase 3; pendiente |
| P08 | Eliminar con confirmación, recarga y manejo de excepciones | Fase 3; pendiente |
| P09 | Búsqueda SQL parametrizada, estado, filtros combinados y CRUD filtrado | Fase 3; pendiente |
| P10 | API GET, SQL Server / LocalDB, ADO.NET, servidor configurable y distinción local/remoto | Fase 4; pendiente |
| P11 | GPS en primer plano, envío manual/automático cancelable, API en memoria y radar web | Fase 4; pendiente |
| QA | Instalar y probar en MEmu; conservar registros y evidencias | Fase 5; pendiente |
| PUB | Releases y documentación final; pruebas físicas por la estudiante | Fase 6; pendiente |
