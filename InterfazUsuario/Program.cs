using InterfazUsuario.Components;
using InterfazUsuario.Controladores;
using InterfazUsuario.Data;
using Dominio;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Repositorio;
using Repositorio.DataAccess;
using Repositorio.Interfaces;
using Servicio;
using Servicio.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var enMemoria = builder.Configuration.GetValue<bool>("BaseEnMemoria");
if (enMemoria) builder.Services.AddScoped<BaseDemo>();
builder.Services.AddDbContext<SqlContext>((servicios, options) =>
{
    if (enMemoria) servicios.GetRequiredService<BaseDemo>().Configurar(options);
    else options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});


// Con varias copias del servidor, una arma la página y otra puede atender la conexión: necesitan las mismas claves.
if (builder.Configuration["Claves"] is { } claves)
    builder.Services.AddDataProtection().SetApplicationName("InterfazUsuario")
        .SetDefaultKeyLifetime(TimeSpan.FromDays(3650)).PersistKeysToFileSystem(new DirectoryInfo(claves));

builder.Services.AddScoped<IRepositorioLogs, RepositorioLogs>();
builder.Services.AddScoped<IServicioLogs, ServicioLogs>();

builder.Services.AddScoped<IRepositorioEquipo, RepositorioEquipo>();
builder.Services.AddScoped<ServicioEquipo>();

builder.Services.AddScoped<IRepositorioEstadio, RepositorioEstadio>();
builder.Services.AddScoped<IServicioEstadio, ServicioEstadio>();

builder.Services.AddScoped<IRepositorioGrupo, RepositorioGrupo>();
builder.Services.AddScoped<ServicioGrupo>();

builder.Services.AddScoped<IRepositorioPartido, RepositorioPartido>();
builder.Services.AddScoped<ServicioPartido>();

builder.Services.AddScoped<IRepositorioUsuario, RepositorioUsuario>();
builder.Services.AddScoped<IServicioUsuario, ServicioUsuario>();

builder.Services.AddScoped<IRepositorioNotificacion, RepositorioNotificacion>();
builder.Services.AddScoped<IServicioNotificacion, ServicioNotificacion>();


builder.Services.AddScoped<LogicaSesion>();

builder.Services.AddScoped<IRepositorioParametrosFixture, RepositorioParametrosFixture>();

builder.Services.AddScoped<IMotorSimulacion, MotorProbabilistico>();
builder.Services.AddScoped<IMotorSimulacion, MotorAleatorio>();

builder.Services.AddScoped<ServicioEstadisticas>();
builder.Services.AddScoped<ServicioFixture>();
builder.Services.AddScoped<ServicioSimulacion>();

builder.Services.AddScoped<ServicioCruces>();

builder.Services.AddScoped<IServicioRanking, ServicioRanking>();

builder.Services.AddScoped<IServicioExportacion, ServicioExportacion>();
builder.Services.AddScoped<ControladorExportacion>();

builder.Services.AddScoped<ControladorPartido>();
builder.Services.AddScoped<ControladorNotificacion>();
builder.Services.AddScoped<ControladorSimulacion>();
builder.Services.AddScoped<ControladorUsuario>();
builder.Services.AddScoped<ControladorEstadio>();

var app = builder.Build();

if (!enMemoria) AsegurarUsuarioAdministradorInicial(app);

if (!enMemoria && app.Configuration.GetValue<bool>("Demo"))
{
    using var scope = app.Services.CreateScope();
    CuentasDemo.Crear(scope.ServiceProvider.GetRequiredService<SqlContext>());
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

static void AsegurarUsuarioAdministradorInicial(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<SqlContext>();

    const string emailAdmin = "admin@ort.edu.uy";
    var admin = context.usuarios.FirstOrDefault(u => u.Email.ToLower() == emailAdmin);

    if (admin is null && !context.usuarios.Any())
    {
        context.usuarios.Add(new Usuario("Admin", "Principal", emailAdmin,
            new DateOnly(2000, 1, 1), "Admin123!", Roles.Administrador));
        context.SaveChanges();
        return;
    }

    if (admin is not null && admin.Roles == (Roles.Administrador | Roles.Editor | Roles.Periodista))
    {
        admin.Roles = Roles.Administrador;
        context.SaveChanges();
    }
}
