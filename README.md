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

## Demo pública en Vercel

`Dockerfile.vercel` arma un contenedor que no necesita SQL Server: con `BaseEnMemoria=true`, la aplicación arranca con un Mundial ya jugado y guarda los datos en memoria.

1. En Vercel, elegí **Add New > Project** e importá este repositorio desde GitHub.
2. Dejá la raíz del repositorio como carpeta del proyecto. Vercel detecta `Dockerfile.vercel`; si no, elegí **Container** como framework.
3. Publicá. No hace falta configurar variables de entorno.

Los cambios los ven todos los visitantes y se pierden cuando el contenedor se apaga, unos 5 minutos después de la última visita. En el plan gratuito, Vercel corta las conexiones a los 5 minutos: la página se reconecta sola o pide volver a cargar.

Para probarla en tu computadora sin SQL Server (en PowerShell):

```powershell
$env:BaseEnMemoria = "true"; dotnet run --project InterfazUsuario/InterfazUsuario.csproj
```

## Créditos

Banderas de [flag-icons](https://github.com/lipis/flag-icons), con licencia MIT.
