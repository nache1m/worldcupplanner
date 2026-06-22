using Dominio;

namespace Repositorio.Interfaces;

public interface IRepositorioPartido
{
    void Agregar(Partido partido);
    Partido? Obtener(int id);
    IEnumerable<Partido> ObtenerPorGrupo(Grupos grupo);
    IEnumerable<Partido> ObtenerTodos();
    IEnumerable<Partido> ObtenerPorRangoFecha(DateTime desde, DateTime hasta);
    bool Existe(int id);
    void Eliminar(int id);
    void ActualizarPartido(Partido partido);
    void EliminarTodos();
}