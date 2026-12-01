# Tarea 4: Pruebas automatizadas con Selenium

Pruebas automatizadas con Selenium WebDriver (C# + NUnit) sobre un gestor de productos con login y CRUD.

## Estructura
- `App/`: aplicación web (login + CRUD de productos).
- `TiendaTests/`: proyecto de pruebas automatizadas (15 pruebas).
- `Reportes/`: reporte HTML (`ReporteTarea4.html`) y capturas de pantalla (`Capturas/`).

## Tecnologías
C#, NUnit, Selenium WebDriver 4.54, ExtentReports 5.0.4, Google Chrome.

## Pruebas
5 historias de usuario, con 3 pruebas cada una: camino feliz, prueba negativa y prueba de límites (15 en total).

| Historia | Pruebas |
|---|---|
| HU-1 Inicio de sesión | HU1_Login_CaminoFeliz, HU1_Login_Negativa, HU1_Login_Limites |
| HU-2 Crear producto | HU2_Crear_CaminoFeliz, HU2_Crear_Negativa, HU2_Crear_Limites |
| HU-3 Consultar productos | HU3_Consultar_CaminoFeliz, HU3_Consultar_Negativa, HU3_Consultar_Limites |
| HU-4 Editar producto | HU4_Editar_CaminoFeliz, HU4_Editar_Negativa, HU4_Editar_Limites |
| HU-5 Eliminar producto | HU5_Eliminar_CaminoFeliz, HU5_Eliminar_Negativa, HU5_Eliminar_Limites |

## Cómo ejecutarlas
1. Abrir `TiendaTests.slnx` en Visual Studio (requiere Google Chrome e internet la primera vez).
2. Abrir Test Explorer y pulsar Run All Tests.
3. El reporte se genera en `Reportes/ReporteTarea4.html`. Para verlo, descargar la carpeta `Reportes` completa y abrir el HTML en el navegador.

Usuario de prueba de la app: `admin` / `1234`.

## Enlaces
- Tablero de Jira: https://jricardogm448.atlassian.net/jira/software/projects/T4S/boards/34
- Video demostrativo: (pendiente)
