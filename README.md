<div align="center">
  <img src="InterfazUsuario/wwwroot/favicon.png" alt="World Cup Planner 2026 logo" width="96" />

  # World Cup Planner 2026
  Solución web para administrar un torneo de fútbol con gestión de equipos, estadios, usuarios y partidos; generación de fixture, estadísticas y ranking; cruces eliminatorios; simulación de resultados; logs, notificaciones e importación/exportación de datos.
</div>

## Tecnologías utilizadas

- .NET 8
- Blazor Server
- Entity Framework Core
- SQL Server
- MSTest
- CsvHelper
- ClosedXML

## Estructura de la solución

| Proyecto | Responsabilidad |
| --- | --- |
| `Dominio` | Entidades, enums y reglas de negocio. |
| `Dtos` | Objetos de intercambio entre capas. |
| `Repositorio` | Acceso a datos, repositorios y `DbContext`. |
| `Servicio` | Lógica de negocio y casos de uso. |
| `InterfazUsuario` | Aplicación web y pantallas Blazor. |
| `Tests` | Pruebas unitarias e integración. |

## Instrucciones para su ejecución

1. Configurá la cadena de conexión en `InterfazUsuario/appsettings.json` si tu SQL Server usa otros datos.
2. Desde la raíz del repositorio, restaurá y compilá la solución:

```bash
dotnet restore ObligatorioDA1.sln
dotnet build ObligatorioDA1.sln
```

3. Aplicá las migraciones si necesitás crear o actualizar la base de datos:

```bash
dotnet ef database update --project Repositorio/Repositorio.csproj --startup-project InterfazUsuario/InterfazUsuario.csproj
```

4. Ejecutá la aplicación web:

```bash
dotnet run --project InterfazUsuario/InterfazUsuario.csproj
```

5. Usuarios iniciales. Con `"Demo": true` (activado en `appsettings.Development.json`), la aplicación crea al arrancar las cuentas `admin`, `editor1` y `periodista1` que falten, y la entrada permite usarlas con un clic. No lo actives donde haya datos reales.
-- admin@ort.edu.uy / admin2@demo.com: Admin123!
-- editor1@demo.com / editor2@demo.com: Editor123!
-- periodista1@demo.com / periodista2@demo.com: Periodista123!
