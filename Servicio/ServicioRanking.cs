using Dominio;
using Repositorio.Interfaces;
using System.Linq;
using Servicio.Interfaces;

namespace Servicio;

public class ServicioRanking : IServicioRanking
{
    private const int K = 30;
    private const int RankingMinimo = 300;
    private const int RankingMaximo = 2500;

    private readonly IServicioLogs? _servicioLogs;
    private readonly IServicioUsuario? _servicioUsuario;

    public ServicioRanking(IServicioLogs? servicioLogs = null, IServicioUsuario? servicioUsuario = null)
    {
        _servicioLogs = servicioLogs;
        _servicioUsuario = servicioUsuario;
    }

    public void RecalcularRanking(Partido partido)
    {
        if (!partido.Jugado) return;

        double multiplicador = EsEliminatoria(partido) ? 1.5 : 1.0;

        double resultadoLocal = ObtenerResultado(partido, partido.EquipoLocal);
        double resultadoVisitante = ObtenerResultado(partido, partido.EquipoVisitante);

        double deltaLocal = CalcularDelta(
            partido.EquipoLocal.RankingFifa,
            partido.EquipoVisitante.RankingFifa,
            resultadoLocal,
            multiplicador);

        double deltaVisitante = CalcularDelta(
            partido.EquipoVisitante.RankingFifa,
            partido.EquipoLocal.RankingFifa,
            resultadoVisitante,
            multiplicador);

        {
            var previoLocal = partido.EquipoLocal.RankingFifa;
            var calculadoLocal = Redondear(previoLocal + deltaLocal);
            var nuevoLocal = Math.Clamp(calculadoLocal, RankingMinimo, RankingMaximo);
            partido.EquipoLocal.ActualizarRanking(nuevoLocal);
            _servicioLogs?.RegistrarAccion("CalculoCambioRanking",
                $"{partido.EquipoLocal.Nombre}: anterior={previoLocal}, nuevo={nuevoLocal}, delta={deltaLocal:0.##}",
                _servicioUsuario?.ObtenerUsuarioLogeado());
        }

        {
            var previoVisitante = partido.EquipoVisitante.RankingFifa;
            var calculadoVisitante = Redondear(previoVisitante + deltaVisitante);
            var nuevoVisitante = Math.Clamp(calculadoVisitante, RankingMinimo, RankingMaximo);
            partido.EquipoVisitante.ActualizarRanking(nuevoVisitante);
            _servicioLogs?.RegistrarAccion("CalculoCambioRanking",
                $"{partido.EquipoVisitante.Nombre}: anterior={previoVisitante}, nuevo={nuevoVisitante}, delta={deltaVisitante:0.##}",
                _servicioUsuario?.ObtenerUsuarioLogeado());
        }
    }

    public void RecalcularTodos(IEnumerable<Equipo> equipos, IEnumerable<Partido> partidosJugados)
    {
        foreach (var equipo in equipos)
            equipo.ActualizarRanking(equipo.RankingFifaInicial);

        foreach (var partido in partidosJugados.OrderBy(p => p.Fecha).ThenBy(p => p.Id))
            RecalcularRanking(partido);
    }

    public void RecalcularYPersistir(IRepositorioEquipo repositorioEquipo, IRepositorioPartido repositorioPartido)
    {
        var equipos = repositorioEquipo.ObtenerTodos().ToList();
        var rankingsAntes = equipos.ToDictionary(e => e.Nombre, e => e.RankingFifa);

        var partidosJugados = repositorioPartido.ObtenerTodos().Where(p => p.Jugado);
        RecalcularTodos(equipos, partidosJugados);

        foreach (var equipo in equipos)
        {
            repositorioEquipo.Actualizar(equipo.Nombre, equipo);

            if (equipo.RankingFifa != rankingsAntes[equipo.Nombre])
                _servicioLogs?.RegistrarAccion("CambioRanking",
                    $"{equipo.Nombre}: {rankingsAntes[equipo.Nombre]} -> {equipo.RankingFifa}",
                    _servicioUsuario?.ObtenerUsuarioLogeado());
        }
    }

    public double CalcularDelta(int rankingActual, int rankingOponente, double resultado, double multiplicador)
    {
        double probabilidad = CalcularProbabilidad(rankingActual, rankingOponente);
        return K * (resultado - probabilidad) * multiplicador;
    }

    public int Redondear(double valor) =>
        (int)Math.Floor(valor + 0.5);

    private double CalcularProbabilidad(int rankingActual, int rankingOponente) =>
        1.0 / (1.0 + Math.Pow(10.0, (rankingOponente - rankingActual) / 1000.0));

    private double ObtenerResultado(Partido partido, Equipo equipo)
    {
        if (partido.Vencedor == null) return 0.5;
        return partido.Vencedor == equipo ? 1.0 : 0.0;
    }

    private bool EsEliminatoria(Partido partido) => partido.Fase.HasValue;
}
