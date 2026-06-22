using Dominio;

namespace Repositorio.Interfaces;

public interface IRepositorioEquipo
{
    void Agregar(Equipo equipo);
    Equipo? Obtener(string nombre);
    IEnumerable<Equipo> ObtenerPorConfederacion(Confederacion confederacion);
    IEnumerable<Equipo> ObtenerTodos();
    bool Existe(string nombre);
    void Actualizar(string nombreActual, Equipo equipoActualizado);
    void Eliminar(string nombre);
}
