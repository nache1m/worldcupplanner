using Dominio;
using Dtos;
using Repositorio.Interfaces;

namespace Servicio;

public class ServicioEstadisticas
{
    private readonly IRepositorioPartido _repositorioPartido;

    public ServicioEstadisticas(IRepositorioPartido repositorioPartido)
    {
        _repositorioPartido = repositorioPartido;
    }

    public EstadisticasDto ObtenerEstadisticas(Equipo equipo, Grupos grupo)
    {
        var estadisticas = new EstadisticasDto();
        var partidos = _repositorioPartido.ObtenerPorGrupo(grupo).Where(p => p.Jugado);

        foreach (var partido in partidos)
        {
            bool esLocal = partido.EquipoLocal.Nombre == equipo.Nombre;
            bool esVisitante = partido.EquipoVisitante.Nombre == equipo.Nombre;
            if (!esLocal && !esVisitante) continue;

            estadisticas.PartidosJugados++;
            int golesAFavor = esLocal ? partido.GolesLocal!.Value : partido.GolesVisitante!.Value;
            int golesEnContra = esLocal ? partido.GolesVisitante!.Value : partido.GolesLocal!.Value;
            estadisticas.GolesFavor += golesAFavor;
            estadisticas.GolesContra += golesEnContra;

            if (golesAFavor > golesEnContra) estadisticas.PartidosGanados++;
            else if (golesAFavor == golesEnContra) estadisticas.PartidosEmpatados++;
            else estadisticas.PartidosPerdidos++;
        }

        return estadisticas;
    }
}