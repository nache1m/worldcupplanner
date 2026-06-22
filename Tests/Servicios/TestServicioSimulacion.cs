using Dominio;
using Dtos;
using Repositorio;
using Repositorio.DataAccess;
using Servicio;
using Servicio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Tests.Servicios;

[TestClass]
public class TestServicioSimulacion
{
    private RepositorioPartido _repoPartido = null!;
    private RepositorioEquipo _repoEquipo = null!;
    private RepositorioLogs _repoLogs = null!;
    private RepositorioNotificacion _repoNotificacion = null!;
    private IServicioLogs _servicioLogs = null!;
    private RepositorioUsuario _repoUsuario = null!;
    private RepositorioParametrosFixture _repoParametros = null!;
    private List<IMotorSimulacion> _motores = null!;
    private SqlContext _context = null!;
    private ServicioUsuario _servicioUsuario = null!;
    private ServicioSimulacion _servicio = null!;

    private Estadio Estadio = null!;
    private Equipo EquipoAlto = null!;
    private Equipo EquipoBajo = null!;
    private Equipo EquipoMedio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
        _repoPartido = new RepositorioPartido(_context);
        _repoEquipo = new RepositorioEquipo(_context);
        _repoLogs = new RepositorioLogs(_context);
        _repoNotificacion = new RepositorioNotificacion(_context);
        _servicioLogs = new ServicioLogs(_repoLogs);
        _repoUsuario = new RepositorioUsuario(_context);
        _servicioUsuario = new ServicioUsuario(_repoUsuario);
        _repoParametros = new RepositorioParametrosFixture(_context);
        _motores = new List<IMotorSimulacion> { new MotorProbabilistico(), new MotorAleatorio() };

        Estadio = new Estadio("Estadio", "Ciudad", 30000);
        EquipoAlto = new Equipo("AltoRanking", Confederacion.UEFA, 2500);
        EquipoBajo = new Equipo("BajoRanking", Confederacion.CONMEBOL, 300);
        EquipoMedio = new Equipo("MedioRanking", Confederacion.CAF, 1400);

        _repoEquipo.Agregar(EquipoAlto);
        _repoEquipo.Agregar(EquipoBajo);
        _repoEquipo.Agregar(EquipoMedio);

        var servicioNotificacion = new ServicioNotificacion(_repoNotificacion, _repoUsuario);
        _servicio = new ServicioSimulacion(_repoPartido, _repoEquipo, new ServicioRanking(), _motores, _repoParametros,
            _servicioLogs, _servicioUsuario, servicioNotificacion);
    }

    [TestCleanup]
    public void Limpiar()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    private Partido AgregarPartido(Equipo local, Equipo visitante, Grupos grupo = Grupos.A)
    {
        var partido = new Partido(DateTime.Now, Estadio, local, visitante, grupo);
        _repoPartido.Agregar(partido);
        return partido;
    }

    [TestMethod]
    public void SimularTodosLosPartidos_MarcaTodosComoJugados()
    {
        AgregarPartido(EquipoAlto, EquipoMedio, Grupos.A);
        AgregarPartido(EquipoMedio, EquipoBajo, Grupos.B);
        AgregarPartido(EquipoAlto, EquipoBajo, Grupos.C);

        _servicio.SimularResultados(10);

        Assert.IsTrue(_repoPartido.ObtenerTodos().All(p => p.Jugado));
    }

    [TestMethod]
    public void SimularTodosLosPartidos_NoModificaPartidosYaJugados()
    {
        var jugado = new Partido(DateTime.Now, Estadio, EquipoAlto, EquipoMedio, Grupos.A, 3, 1);
        _repoPartido.Agregar(jugado);
        var pendiente = AgregarPartido(EquipoMedio, EquipoBajo, Grupos.B);

        _servicio.SimularResultados(7);

        Assert.AreEqual(3, jugado.GolesLocal);
        Assert.AreEqual(1, jugado.GolesVisitante);
        Assert.IsTrue(pendiente.Jugado);
    }

    [TestMethod]
    public void SimularResultados_CreaNotificacionPorCadaPartidoSimulado()
    {
        _repoPartido.Agregar(new Partido(DateTime.Now, Estadio, EquipoAlto, EquipoMedio, Grupos.A, 3, 1));
        AgregarPartido(EquipoMedio, EquipoBajo, Grupos.B);
        AgregarPartido(EquipoAlto, EquipoBajo, Grupos.C);

        _servicio.SimularResultados(7);

        var notificaciones = _repoNotificacion.ObtenerTodas().ToList();
        Assert.AreEqual(2, notificaciones.Count);
        Assert.IsTrue(notificaciones.All(n => n.Mensaje.Contains("Se cargo el resultado")));
    }

    [TestMethod]
    public void SimularTodosLosPartidos_MismaSemilla_ProduceIgualResultado()
    {
        AgregarPartido(EquipoAlto, EquipoMedio, Grupos.A);
        AgregarPartido(EquipoBajo, EquipoMedio, Grupos.B);

        _servicio.SimularResultados(99);

        var resultados1 = _repoPartido.ObtenerTodos()
            .Select(p => $"{p.GolesLocal}-{p.GolesVisitante}").ToList();

        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        using var context = new SqlContext(options);
        var repoPartido = new RepositorioPartido(context);
        var repoEquipo = new RepositorioEquipo(context);
        var equipoAlto = new Equipo("AltoRanking", Confederacion.UEFA, 2500);
        var equipoBajo = new Equipo("BajoRanking", Confederacion.CONMEBOL, 300);
        var equipoMedio = new Equipo("MedioRanking", Confederacion.CAF, 1400);
        var estadio = new Estadio("Estadio", "Ciudad", 30000);
        repoEquipo.Agregar(equipoAlto);
        repoEquipo.Agregar(equipoBajo);
        repoEquipo.Agregar(equipoMedio);
        repoPartido.Agregar(new Partido(DateTime.Now, estadio, equipoAlto, equipoMedio, Grupos.A));
        repoPartido.Agregar(new Partido(DateTime.Now, estadio, equipoBajo, equipoMedio, Grupos.B));

        var motores = new List<IMotorSimulacion> { new MotorProbabilistico(), new MotorAleatorio() };
        var repoParametros = new RepositorioParametrosFixture(context);
        var servicio = new ServicioSimulacion(repoPartido, repoEquipo, new ServicioRanking(), motores, repoParametros);
        servicio.SimularResultados(99);

        var resultados2 = repoPartido.ObtenerTodos()
            .Select(p => $"{p.GolesLocal}-{p.GolesVisitante}").ToList();

        CollectionAssert.AreEqual(resultados1, resultados2);
    }

    [TestMethod]
    public void SimularResultados_PartidoFaseGrupos_AsignaVencedorSiNoHayEmpate()
    {
        var p = AgregarPartido(EquipoAlto, EquipoBajo, Grupos.A);

        _servicio.SimularResultados(5);

        if (p.GolesLocal != p.GolesVisitante)
            Assert.IsNotNull(p.Vencedor);
        Assert.IsFalse(p.DefinicionPenales);
    }

    [TestMethod]
    public void SimularResultados_PartidoEliminatoria_NuncaDejaVencedorEnNull()
    {
        var partido = new Partido(DateTime.Now, Estadio, EquipoAlto, EquipoBajo, Fase.Octavos, "C1");
        _repoPartido.Agregar(partido);

        _servicio.SimularResultados(1);

        Assert.IsNotNull(partido.Vencedor);
    }

    [TestMethod]
    public void SimularResultados_PartidoEliminatoria_SiHayEmpateActivaDefinicionPenales()
    {
        for (int semilla = 0; semilla < 50; semilla++)
        {
            var options = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new SqlContext(options);
            var repoEquipo = new RepositorioEquipo(context);

            var alto = new Equipo("AltoRanking", Confederacion.UEFA, 2500);
            var medio = new Equipo("MedioRanking", Confederacion.CAF, 1400);
            repoEquipo.Agregar(alto);
            repoEquipo.Agregar(medio);

            _repoPartido = new RepositorioPartido(context);
            var motores = new List<IMotorSimulacion> { new MotorProbabilistico(), new MotorAleatorio() };
            var repoParametros = new RepositorioParametrosFixture(context);
            _servicio = new ServicioSimulacion(_repoPartido, repoEquipo, new ServicioRanking(), motores, repoParametros);
            var estadio = new Estadio("Estadio", "Ciudad", 30000);
            var partido = new Partido(DateTime.Now, estadio, alto, medio, Fase.Octavos, "C1");
            _repoPartido.Agregar(partido);

            _servicio.SimularResultados(semilla);

            Assert.IsNotNull(partido.Vencedor);
            if (partido.GolesLocal == partido.GolesVisitante)
            {
                Assert.IsTrue(partido.DefinicionPenales);
                Assert.AreEqual(alto, partido.Vencedor);
                return;
            }
        }

        Assert.Inconclusive("No se encontró ningún empate en eliminatoria con las semillas probadas.");
    }

    [TestMethod]
    public void ObtenerMotoresDisponibles_IncluyeProbabilisticoYAleatorioPuro()
    {
        var motores = _servicio.ObtenerMotoresDisponibles().ToList();

        CollectionAssert.Contains(motores, "Probabilístico");
        CollectionAssert.Contains(motores, "Aleatorio Puro");
    }

    [TestMethod]
    public void ObtenerMotorActivo_PorDefectoEsProbabilistico()
    {
        Assert.AreEqual("Probabilístico", _servicio.ObtenerMotorActivo());
    }

    [TestMethod]
    public void SimularResultados_UsaElMotorConfigurado()
    {
        AgregarPartido(EquipoAlto, EquipoMedio, Grupos.A);
        _repoParametros.Guardar(new ParametrosFixture(0, new DateOnly(2026, 6, 1), 3, 3, "Aleatorio Puro"));

        _servicio.SimularResultados(7);

        var log = _servicioLogs.ObtenerLogs().FirstOrDefault(l => l.Accion == "SimularResultados");
        Assert.IsNotNull(log);
        StringAssert.Contains(log.Detalles, "Aleatorio Puro");
    }

    [TestMethod]
    public void SimularResultados_RegistraLogConSemillaYCantidadDePartidos()
    {
        AgregarPartido(EquipoAlto, EquipoMedio, Grupos.A);
        AgregarPartido(EquipoMedio, EquipoBajo, Grupos.B);

        _servicio.SimularResultados(7);

        var log = _servicioLogs.ObtenerLogs().FirstOrDefault(l => l.Accion == "SimularResultados");
        Assert.IsNotNull(log);
        StringAssert.Contains(log.Detalles, "7");
        StringAssert.Contains(log.Detalles, "2");
    }

    [TestMethod]
    public void SimularResultados_TrasEditarRankingDeUnEquipo_RecalculaPartidosYaJugadosDesdeLaNuevaBase()
    {
        AgregarPartido(EquipoAlto, EquipoBajo, Grupos.A);
        _servicio.SimularResultados(7);
        var rankingAltoAntes = EquipoAlto.RankingFifa;

        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.ActualizarEquipo("AltoRanking",
            new EquipoDto("AltoRanking", EquipoAlto.Confederacion, 2000, EquipoAlto.Bandera));

        AgregarPartido(EquipoMedio, EquipoBajo, Grupos.B);
        _servicio.SimularResultados(7);

        Assert.AreEqual(2000, EquipoAlto.RankingFifaInicial);
        Assert.AreNotEqual(rankingAltoAntes, EquipoAlto.RankingFifa);
    }
}
