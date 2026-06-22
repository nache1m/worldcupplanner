using Dominio;
using Dtos;

namespace Servicio.Interfaces;

public interface IServicioUsuario
{
    public void RegistrarUsuario(UsuarioDto usuarioDto);

    public Usuario IniciarSesion(string email, string password);
    public Usuario? ObtenerUsuarioLogeado();

    public void CerrarSesion();

    public Usuario? ObtenerUsuarioPorEmail(string email);

    public IEnumerable<Usuario> ObtenerUsuarios();

    public void EliminarUsuario(string email);

    public void ActualizarUsuario(string emailActual, UsuarioDto usuarioDto);

    public void ActualizarContrasenaUsuario(string email, string nuevaContrasena);

}