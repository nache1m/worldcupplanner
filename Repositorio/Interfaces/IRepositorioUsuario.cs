using Dominio;

namespace Repositorio.Interfaces;

public interface IRepositorioUsuario
{
    void Agregar(Usuario usuario);
    Usuario? ObtenerPorEmail(string email);
    Usuario? ObtenerPorNombreDeUsuario(string nombre);
    IEnumerable<Usuario> ObtenerTodos();
    bool Existe(string email);
    void Eliminar(string email);
    void Actualizar(string emailActual, Usuario usuarioActualizado);
}
