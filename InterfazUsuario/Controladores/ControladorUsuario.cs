using Dominio;
using Dtos;
using Servicio.Interfaces;

namespace InterfazUsuario.Controladores;

public class ControladorUsuario
{
    private readonly IServicioUsuario _servicioUsuario;

    public ControladorUsuario(IServicioUsuario servicioUsuario)
    {
        _servicioUsuario = servicioUsuario;
    }

    public void RegistrarUsuario(UsuarioDto usuarioDto)
    {
        _servicioUsuario.RegistrarUsuario(usuarioDto);
    }

    public Usuario IniciarSesion(string email, string password)
    {
        return _servicioUsuario.IniciarSesion(email, password);
    }

    public Usuario? ObtenerUsuarioLogeado()
    {
        return _servicioUsuario.ObtenerUsuarioLogeado();
    }

    public void CerrarSesion()
    {
        _servicioUsuario.CerrarSesion();
    }
    
    public Usuario? ObtenerUsuarioPorEmail(string email)
    {
        return _servicioUsuario.ObtenerUsuarioPorEmail((email));
    }

    public IEnumerable<Usuario> ObtenerUsuarios()
    {
        return _servicioUsuario.ObtenerUsuarios();
    }

    public void EliminarUsuario(string email)
    {
        _servicioUsuario.EliminarUsuario(email);
    }

    public void ActualizarUsuario(string emailActual, UsuarioDto usuarioDto)
    {
        _servicioUsuario.ActualizarUsuario(emailActual, usuarioDto);
    }

    public void ActualizarContrasenaUsuario(string email, string nuevaContrasena)
    {
        _servicioUsuario.ActualizarContrasenaUsuario(email, nuevaContrasena);
    }

}