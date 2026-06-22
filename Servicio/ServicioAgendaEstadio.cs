using Dominio;

namespace Servicio;

public class ServicioAgendaEstadio
{
    private const int HoraInicioBase = 14;
    private const int SeparacionHorasPartidos = 4;

    private readonly Dictionary<(DateOnly, string), int> _cuposOcupados = new();
    private readonly List<Estadio> _estadios;
    private readonly int _cupoMaximoPorDia;

    public ServicioAgendaEstadio(List<Estadio> estadios, int cupoMaximoPorDia)
    {
        _estadios = estadios;
        _cupoMaximoPorDia = cupoMaximoPorDia;
    }

    public (Estadio estadio, DateTime fechaHora) ReservarFecha(DateOnly desde)
    {
        var fecha = desde;
        while (true)
        {
            foreach (var estadio in _estadios)
            {
                var cuposOcupados = _cuposOcupados.GetValueOrDefault((fecha, estadio.Nombre));
                if (cuposOcupados < _cupoMaximoPorDia)
                {
                    _cuposOcupados[(fecha, estadio.Nombre)] = cuposOcupados + 1;
                    var hora = HoraInicioBase + cuposOcupados * SeparacionHorasPartidos;
                    return (estadio, fecha.ToDateTime(new TimeOnly(hora, 0)));
                }
            }

            fecha = fecha.AddDays(1);
        }
    }

    public (Estadio estadio1, Estadio estadio2, DateTime fechaHora) ReservarFechasSimultaneas(DateOnly desde)
    {
        var fecha = desde;
        while (true)
        {
            for (int cuposOcupados = 0; cuposOcupados < _cupoMaximoPorDia; cuposOcupados++)
            {
                var estadiosLibres = _estadios
                    .Where(e => _cuposOcupados.GetValueOrDefault((fecha, e.Nombre)) <= cuposOcupados)
                    .Take(2)
                    .ToList();

                if (estadiosLibres.Count == 2)
                {
                    _cuposOcupados[(fecha, estadiosLibres[0].Nombre)] = cuposOcupados + 1;
                    _cuposOcupados[(fecha, estadiosLibres[1].Nombre)] = cuposOcupados + 1;
                    var hora = HoraInicioBase + cuposOcupados * SeparacionHorasPartidos;
                    return (estadiosLibres[0], estadiosLibres[1], fecha.ToDateTime(new TimeOnly(hora, 0)));
                }
            }

            fecha = fecha.AddDays(1);
        }
    }
}