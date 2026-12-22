using Dominio;
using Servicio.Interfaces;

namespace InterfazUsuario.Data;

public class LogicaSesion
{
    private readonly IServicioUsuario _servicioUsuario;
    private Usuario? _usuarioActual;

    public event Action? SesionCambiada;

    public LogicaSesion(IServicioUsuario servicioUsuario)
    {
        _servicioUsuario = servicioUsuario;
    }

    public Task IniciarSesion(string usuario, string contrasena)
    {
        _usuarioActual = _servicioUsuario.IniciarSesion(usuario, contrasena);
        SesionCambiada?.Invoke();
        return Task.CompletedTask;
    }

    public Task CerrarSesion()
    {
        _usuarioActual = null;
        _servicioUsuario.CerrarSesion();
        SesionCambiada?.Invoke();
        return Task.CompletedTask;
    }

    public Usuario? ObtenerUsuarioActual() => _usuarioActual ?? _servicioUsuario.ObtenerUsuarioLogeado();

    public Task<bool> EsUsuarioActivo() => Task.FromResult(EsUsuarioActivoSync());

    public bool EsUsuarioActivoSync() => ObtenerUsuarioActual() is not null;

    public Task<bool> EsUsuario(string rol) => Task.FromResult(EsUsuarioSync(rol));

    public bool EsUsuarioSync(string rol) =>
        ObtenerUsuarioActual() is { } usuario && Enum.TryParse(rol, out Roles rolBuscado) &&
        usuario.Roles.HasFlag(rolBuscado);

    public Task<bool> EsUsuarioExclusivo(string rol) => Task.FromResult(EsUsuarioExclusivoSync(rol));

    public bool EsUsuarioExclusivoSync(string rol) =>
        ObtenerUsuarioActual() is { } usuario && Enum.TryParse(rol, out Roles rolBuscado) &&
        usuario.Roles == rolBuscado;
}
