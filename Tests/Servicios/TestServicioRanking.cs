using Dominio;
using Repositorio;
using Servicio;
using System.Linq;

namespace Tests.Servicios;

[TestClass]
public class TestServicioRanking
{
    private static readonly Estadio Estadio = new("Estadio Test", "Ciudad", 30000);
    private readonly ServicioRanking _servicio = new();

    private static Equipo CrearEquipo(string nombre, int ranking) =>
        new(nombre, Confederacion.UEFA, ranking);

    private static Partido CrearPartidoGrupo(Equipo local, Equipo visitante) =>
        new(DateTime.Now, Estadio, local, visitante, Grupos.A);

    private static Partido CrearPartidoEliminatoria(Equipo local, Equipo visitante) =>
        new(DateTime.Now, Estadio, local, visitante, Fase.Octavos, "A1");

    [TestMethod]
    public void RecalcularRanking_VictoriaEquipoFuerte_AumentaPoco()
    {
        var fuerte = CrearEquipo("Fuerte", 1500);
        var debil = CrearEquipo("Debil", 1200);
        var partido = CrearPartidoGrupo(fuerte, debil);
        partido.RegistrarResultado(2, 0);

        var rankingFuerteAntes = fuerte.RankingFifa;
        var rankingDebilAntes = debil.RankingFifa;

        _servicio.RecalcularRanking(partido);

        Assert.IsTrue(fuerte.RankingFifa > rankingFuerteAntes, "El equipo fuerte que gana debe subir.");
        Assert.IsTrue(debil.RankingFifa < rankingDebilAntes, "El equipo debil que pierde debe bajar.");
    }

    [TestMethod]
    public void RecalcularRanking_VictoriaEquipoDebil_AumentaMucho()
    {
        var fuerte = CrearEquipo("Fuerte", 1500);
        var debil = CrearEquipo("Debil", 1200);
        var partido = CrearPartidoGrupo(fuerte, debil);
        partido.RegistrarResultado(0, 1);

        var deltaDebil = _servicio.CalcularDelta(debil.RankingFifa, fuerte.RankingFifa, 1.0, 1.0);
        var deltaFuerte = _servicio.CalcularDelta(fuerte.RankingFifa, debil.RankingFifa, 0.0, 1.0);

        Assert.IsTrue(deltaDebil > 0, "El equipo debil que gana debe subir.");
        Assert.IsTrue(deltaFuerte < 0, "El equipo fuerte que pierde debe bajar.");
        Assert.AreEqual(Math.Abs(deltaDebil), Math.Abs(deltaFuerte), 0.001,
            "Elo es simetrico: los puntos ganados por uno son los perdidos por el otro.");
    }

    [TestMethod]
    public void RecalcularRanking_EjemploDelEnunciado_EquipoBSube20Puntos()
    {
        var equipoA = CrearEquipo("EquipoA", 1500);
        var equipoB = CrearEquipo("EquipoB", 1200);
        var partido = CrearPartidoGrupo(equipoA, equipoB);
        partido.RegistrarResultado(0, 1);

        _servicio.RecalcularRanking(partido);

        Assert.AreEqual(1220, equipoB.RankingFifa,
            "Segun el enunciado: EquipoB (1200) gana a EquipoA (1500) en grupos -> nuevo ranking 1220.");
    }

    [TestMethod]
    public void RecalcularRanking_Empate_AmbosEquiposVarianPoco()
    {
        var equipo1 = CrearEquipo("Equipo1", 1400);
        var equipo2 = CrearEquipo("Equipo2", 1400);
        var partido = CrearPartidoGrupo(equipo1, equipo2);
        partido.RegistrarResultado(1, 1);

        var ranking1Antes = equipo1.RankingFifa;
        var ranking2Antes = equipo2.RankingFifa;

        _servicio.RecalcularRanking(partido);

        Assert.AreEqual(ranking1Antes, equipo1.RankingFifa,
            "Con igualdad de ranking y empate, el ranking no debe cambiar.");
        Assert.AreEqual(ranking2Antes, equipo2.RankingFifa,
            "Con igualdad de ranking y empate, el ranking no debe cambiar.");
    }

    [TestMethod]
    public void RecalcularRanking_FaseEliminatoria_CambioEsMayorQueEnGrupos()
    {
        var local = CrearEquipo("Local", 1400);
        var visitante = CrearEquipo("Visitante", 1200);

        var enGrupo = CrearPartidoGrupo(local, visitante);
        enGrupo.RegistrarResultado(1, 0);

        var enEliminatoria = new Partido(DateTime.Now, Estadio, local, visitante, Fase.Cuartos, "A1");
        enEliminatoria.RegistrarResultado(1, 0);

        var deltaGrupo = _servicio.CalcularDelta(local.RankingFifa, visitante.RankingFifa, 1.0, 1.0);
        var deltaElim = _servicio.CalcularDelta(local.RankingFifa, visitante.RankingFifa, 1.0, 1.5);

        Assert.AreEqual(deltaGrupo * 1.5, deltaElim, 0.001,
            "El multiplicador de fase eliminatoria debe ser 1.5x el de grupos.");
    }

    [TestMethod]
    public void RecalcularRanking_NuevoRankingNuncaBajaDe300()
    {
        var debil = CrearEquipo("Debil", 300);
        var fuerte = CrearEquipo("Fuerte", 2500);
        var partido = CrearPartidoGrupo(fuerte, debil);
        partido.RegistrarResultado(5, 0);

        _servicio.RecalcularRanking(partido);

        Assert.AreEqual(300, debil.RankingFifa, "El ranking nunca puede bajar de 300.");
    }

    [TestMethod]
    public void RecalcularRanking_NuevoRankingNuncaSupera2500()
    {
        var fuerte = CrearEquipo("Fuerte", 2500);
        var debil = CrearEquipo("Debil", 300);
        var partido = CrearPartidoGrupo(debil, fuerte);
        partido.RegistrarResultado(0, 5);

        _servicio.RecalcularRanking(partido);

        Assert.AreEqual(2500, fuerte.RankingFifa, "El ranking nunca puede superar 2500.");
    }

    [TestMethod]
    public void RecalcularRanking_PartidoNoJugado_NoModificaRanking()
    {
        var local = CrearEquipo("Local", 1400);
        var visitante = CrearEquipo("Visitante", 1200);
        var partido = CrearPartidoGrupo(local, visitante);

        _servicio.RecalcularRanking(partido);

        Assert.AreEqual(1400, local.RankingFifa);
        Assert.AreEqual(1200, visitante.RankingFifa);
    }

    [TestMethod]
    public void RecalcularRanking_RedondeoMitad_RedondeaHaciaArriba()
    {
        var delta = _servicio.CalcularDelta(1000, 1000, 1.0, 1.0);
        Assert.AreEqual(15.0, delta, 0.001,
            "Con ranking iguales y victoria, delta debe ser K/2 = 15.");

        var redondeado = _servicio.Redondear(1000 + delta);
        Assert.AreEqual(1015, redondeado);
    }

    [TestMethod]
    public void RecalcularTodos_SinPartidosJugados_RestauraRankingInicial()
    {
        var equipo = CrearEquipo("Equipo", 1500);
        equipo.ActualizarRanking(1600);

        _servicio.RecalcularTodos(new[] { equipo }, Enumerable.Empty<Partido>());

        Assert.AreEqual(1500, equipo.RankingFifa);
    }

    [TestMethod]
    public void RecalcularTodos_IgnoraPartidosNoJugados()
    {
        var equipoA = CrearEquipo("EquipoA", 1500);
        var equipoB = CrearEquipo("EquipoB", 1200);
        var partidoNoJugado = CrearPartidoGrupo(equipoA, equipoB);

        _servicio.RecalcularTodos(new[] { equipoA, equipoB }, new[] { partidoNoJugado });

        Assert.AreEqual(1500, equipoA.RankingFifa);
        Assert.AreEqual(1200, equipoB.RankingFifa);
    }

    [TestMethod]
    public void RecalcularTodos_PartidoPosteriorUsaRankingActualizadoPorPartidoAnterior()
    {
        var equipoA = CrearEquipo("EquipoA", 1500);
        var equipoB = CrearEquipo("EquipoB", 1200);
        var equipoC = CrearEquipo("EquipoC", 1400);

        var partido1 = new Partido(new DateTime(2026, 1, 1), Estadio, equipoA, equipoB, Grupos.A, 2, 0);
        var partido2 = new Partido(new DateTime(2026, 1, 2), Estadio, equipoA, equipoC, Grupos.A, 1, 0);

        var equipos = new[] { equipoA, equipoB, equipoC };
        var partidos = new[] { partido2, partido1 };

        _servicio.RecalcularTodos(equipos, partidos);

        var rankingADespuesPartido1 = _servicio.Redondear(1500 + _servicio.CalcularDelta(1500, 1200, 1.0, 1.0));
        var deltaPartido2 = _servicio.CalcularDelta(rankingADespuesPartido1, 1400, 1.0, 1.0);
        var rankingAEsperado = _servicio.Redondear(rankingADespuesPartido1 + deltaPartido2);

        Assert.AreEqual(rankingAEsperado, equipoA.RankingFifa,
            "El ranking de A en el partido2 debe partir del ranking resultante del partido1, no del inicial.");
    }

    [TestMethod]
    public void RecalcularTodos_AlEditarResultadoAnterior_RecalculaEnCascada()
    {
        var equipoA = CrearEquipo("EquipoA", 1500);
        var equipoB = CrearEquipo("EquipoB", 1200);
        var equipoC = CrearEquipo("EquipoC", 1400);

        var partido1 = new Partido(new DateTime(2026, 1, 1), Estadio, equipoA, equipoB, Grupos.A, 2, 0);
        var partido2 = new Partido(new DateTime(2026, 1, 2), Estadio, equipoA, equipoC, Grupos.A, 1, 0);

        var equipos = new[] { equipoA, equipoB, equipoC };
        var partidos = new[] { partido1, partido2 };

        _servicio.RecalcularTodos(equipos, partidos);
        var rankingAOriginal = equipoA.RankingFifa;

        partido1.RegistrarResultado(0, 3);
        _servicio.RecalcularTodos(equipos, partidos);

        Assert.AreNotEqual(rankingAOriginal, equipoA.RankingFifa,
            "Editar el resultado del partido1 debe recalcular tambien el efecto del partido2 sobre A.");
    }
}
