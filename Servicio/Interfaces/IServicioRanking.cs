using Dominio;
using Repositorio.Interfaces;

namespace Servicio.Interfaces;

public interface IServicioRanking
{
    void RecalcularRanking(Partido partido);
    void RecalcularTodos(IEnumerable<Equipo> equipos, IEnumerable<Partido> partidosJugados);
    void RecalcularYPersistir(IRepositorioEquipo repositorioEquipo, IRepositorioPartido repositorioPartido);
}
