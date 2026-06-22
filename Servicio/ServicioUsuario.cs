using Dominio;
using Dtos;
using Repositorio.Interfaces;
using Servicio.Interfaces;

namespace Servicio;

public class ServicioUsuario: IServicioUsuario
{
    private readonly IRepositorioUsuario _repositorioUsuario;
    private readonly IServicioLogs? _servicioLogs;
    private Usuario? usuarioLogeado;

    public ServicioUsuario(IRepositorioUsuario repositorioUsuario, IServicioLogs? servicioLogs = null)
    {
        _repositorioUsuario = repositorioUsuario;
        _servicioLogs = servicioLogs;
    }

    public void RegistrarUsuario(UsuarioDto usuarioDto)
    {
        var usuario = usuarioDto.ToUsuario();
        _repositorioUsuario.Agregar(usuario);
        _servicioLogs?.RegistrarAccion("RegistrarUsuario", $"Usuario: {usuario.Email}", usuarioLogeado);
    }

    public Usuario IniciarSesion(string email, string password)
    {
        var usuario = _repositorioUsuario.ObtenerPorEmail(email);

        if (usuario is null)
            throw new InvalidOperationException("Email o contraseña incorrectos.");

        var a = Usuario.HashContrasena(password);
        
        if (usuario.Contrasena != Usuario.HashContrasena(password))
            throw new InvalidOperationException("Email o contraseña incorrectos.");

        usuarioLogeado = usuario;
        return usuario;
    }
    
    public virtual Usuario? ObtenerUsuarioLogeado()
    {
        return usuarioLogeado;
    }

    public void CerrarSesion()
    {
        usuarioLogeado = null;
    }

    public Usuario? ObtenerUsuarioPorEmail(string email)
    {
        return _repositorioUsuario.ObtenerPorEmail(email);
    }

    public IEnumerable<Usuario> ObtenerUsuarios()
    {
        return _repositorioUsuario.ObtenerTodos();
    }

    public void EliminarUsuario(string email)
    {
        _repositorioUsuario.Eliminar(email);
        _servicioLogs?.RegistrarAccion("EliminarUsuario", $"Usuario eliminado: {email}", usuarioLogeado);
    }
    
    public void ActualizarUsuario(string emailActual, UsuarioDto usuarioDto)
    {
        if (usuarioDto is null)
            throw new ArgumentNullException(nameof(usuarioDto));

        var usuarioActualizado = usuarioDto.ToUsuario();

        _repositorioUsuario.Actualizar(emailActual, usuarioActualizado);
        _servicioLogs?.RegistrarAccion(
            "ActualizarUsuario",
            $"Usuario actualizado: {emailActual} -> {usuarioActualizado.Email}",
            usuarioLogeado);
    }
    
    public void ActualizarContrasenaUsuario(string email, string nuevaContrasena)
    {
        var usuario = _repositorioUsuario.ObtenerPorEmail(email);

        if (usuario is null)
            throw new InvalidOperationException($"No existe un usuario con el email {email}.");

        usuario.CambiarContrasena(nuevaContrasena);
        
        _servicioLogs?.RegistrarAccion(
            "ActualizarContrasenaUsuario",
            $"Contraseña actualizada para usuario: {email}",
            usuarioLogeado);
    }
    
}
