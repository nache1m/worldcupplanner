using Dominio;

namespace Repositorio.Interfaces;

public interface IRepositorioEstadio
{
    void Agregar(Estadio estadio);
    Estadio? Obtener(string nombre);
    IEnumerable<Estadio> ObtenerTodos();
    bool Existe(string nombre);
    void Eliminar(string nombre);
}
