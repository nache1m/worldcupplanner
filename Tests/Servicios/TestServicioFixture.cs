using Dominio;
using Dtos;
using Repositorio;
using Repositorio.DataAccess;
using Servicio;
using Servicio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Tests.Servicios;

[TestClass]
public class TestServicioFixture
{
    private RepositorioEquipo _repoEquipo = null!;
    private RepositorioEstadio _repoEstadio = null!;
    private RepositorioPartido _repoPartido = null!;
    private RepositorioGrupo _repoGrupo = null!;
    private RepositorioLogs _repoLogs = null!;
    private IServicioLogs _servicioLogs = null!;
    private RepositorioUsuario _repoUsuario = null!;
    private RepositorioParametrosFixture _repoParametros = null!;
    private List<IMotorSimulacion> _motores = null!;
    private SqlContext _context = null!;
    private ServicioUsuario _servicioUsuario = null!;
    private ServicioFixture _servicio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();
        _repoEquipo = new RepositorioEquipo(_context);
        _repoEstadio = new RepositorioEstadio(_context);
        _repoPartido = new RepositorioPartido(_context);
        _repoGrupo = new RepositorioGrupo(_context);
        _repoLogs = new RepositorioLogs(_context);
        _servicioLogs = new ServicioLogs(_repoLogs);
        _repoUsuario = new RepositorioUsuario(_context);
        _servicioUsuario = new ServicioUsuario(_repoUsuario);
        _repoParametros = new RepositorioParametrosFixture(_context);
        _motores = new List<IMotorSimulacion> { new MotorProbabilistico(), new MotorAleatorio() };
        _servicio = new ServicioFixture(_repoEquipo, _repoEstadio, _repoPartido, _repoGrupo, _repoParametros,
            _motores, _servicioLogs, _servicioUsuario);
    }

    [TestCleanup]
    public void Limpiar()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public void GenerarFixture_ConMenosDe48Equipos_LanzaExcepcion()
    {
        _repoEquipo.Agregar(new Equipo("Argentina", Confederacion.CONMEBOL, 300));
        _repoEquipo.Agregar(new Equipo("Brasil", Confederacion.CONMEBOL, 301));
        Generar4Estadios();

        Assert.ThrowsException<InvalidOperationException>(() =>
            _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 }));
    }

    [TestMethod]
    public void GenerarFixture_ConMenosDe4Estadios_LanzaExcepcion()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        _repoEstadio.Agregar(new Estadio("Estadio 1", "Ciudad 1", 30000));
        _repoEstadio.Agregar(new Estadio("Estadio 2", "Ciudad 2", 30000));
        _repoEstadio.Agregar(new Estadio("Estadio 3", "Ciudad 3", 30000));

        Assert.ThrowsException<InvalidOperationException>(() =>
            _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 }));
    }

    [TestMethod]
    public void GenerarFixture_MismaSemilla_ProduceIgualDistribucionDeGrupos()
    {
        Generar48EquiposConMismoRanking();
        Generar4Estadios();

        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 42 });
        var distribucion1 = _repoGrupo.ObtenerTodos()
            .Select(g => g.Equipos.Select(e => e.Nombre).ToList())
            .ToList();

        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 42 });
        var distribucion2 = _repoGrupo.ObtenerTodos()
            .Select(g => g.Equipos.Select(e => e.Nombre).ToList())
            .ToList();

        for (int i = 0; i < distribucion1.Count; i++)
            CollectionAssert.AreEqual(distribucion1[i], distribucion2[i]);
    }

    [TestMethod]
    public void GenerarFixture_DistintaSemilla_ProduceDistribucionDeGruposDiferente()
    {
        Generar48EquiposConMismoRanking();
        Generar4Estadios();

        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 });
        var nombres1 = _repoGrupo.ObtenerTodos()
            .SelectMany(g => g.Equipos.Select(e => e.Nombre))
            .ToList();

        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 999 });
        var nombres2 = _repoGrupo.ObtenerTodos()
            .SelectMany(g => g.Equipos.Select(e => e.Nombre))
            .ToList();

        Assert.IsFalse(nombres1.SequenceEqual(nombres2));
    }

    [TestMethod]
    public void GenerarFixture_NingunGrupoTieneMasDe2EquiposUEFA()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();

        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 });

        var grupos = _repoGrupo.ObtenerTodos();
        foreach (var grupo in grupos)
            Assert.IsTrue(grupo.Equipos.Count(e => e.Confederacion == Confederacion.UEFA) <= 2);
    }

    [TestMethod]
    public void GenerarFixture_NingunGrupoTieneMasDeUnEquipoDeMismaConfederacionNoUEFA()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();

        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 });

        var confederacionesNoUEFA = Enum.GetValues<Confederacion>().Where(c => c != Confederacion.UEFA);
        var grupos = _repoGrupo.ObtenerTodos();
        foreach (var grupo in grupos)
        {
            foreach (var confederacion in confederacionesNoUEFA)
                Assert.IsTrue(grupo.Equipos.Count(e => e.Confederacion == confederacion) <= 1);
        }
    }

    [TestMethod]
    public void GenerarFixture_Genera72Partidos()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();

        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 });

        Assert.AreEqual(72, _repoPartido.ObtenerTodos().Count());
    }

    [TestMethod]
    public void GenerarFixture_NoProgramaMasDe3PartidosPorDiaEnElMismoEstadio()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();

        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1, MaxPartidosPorDia = 3 });

        var partidos = _repoPartido.ObtenerTodos();
        var partidosPorDiaYEstadio = partidos.GroupBy(p => new { p.Fecha.Date, p.Estadio.Nombre });
        foreach (var grupo in partidosPorDiaYEstadio)
        {
            Assert.IsTrue(grupo.Count() <= 3);
        }
    }

    [TestMethod]
    public void GenerarFixture_Jornada3DeGrupoSeJuegaMismoDiaYHora()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();

        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 });

        var partidos = _repoPartido.ObtenerTodos().ToList();
        var grupos = _repoGrupo.ObtenerTodos();
        foreach (var grupo in grupos)
        {
            var partidosGrupo = partidos.Where(p => p.Grupo == grupo.Nombre).OrderBy(p => p.Fecha).ToList();
            var partidosJornada3 = partidosGrupo.Skip(4).Take(2).ToList();

            Assert.AreEqual(6, partidosGrupo.Count);
            Assert.AreEqual(2, partidosJornada3.Count);
            Assert.AreEqual(partidosJornada3[0].Fecha, partidosJornada3[1].Fecha);
        }
    }

    [TestMethod]
    public void GenerarFixture_RegistraLogConSemillaYUsuario()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();

        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 42 });

        var logs = _servicioLogs.ObtenerLogs().ToList();
        Assert.AreEqual(1, logs.Count);
        Assert.AreEqual("GenerarFixture", logs[0].Accion);
        StringAssert.Contains(logs[0].Detalles, "42");
    }

    [TestMethod]
    public void GenerarFixture_MismoGrupoTieneAlMenos3DiasEntreJornadas()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();

        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1, SeparacionEntreFechas = 3 });

        var partidos = _repoPartido.ObtenerTodos().ToList();
        var grupos = _repoGrupo.ObtenerTodos();
        foreach (var grupo in grupos)
        {
            var fechasPorJornada = partidos
                .Where(p => p.Grupo == grupo.Nombre)
                .OrderBy(p => p.Fecha)
                .Select(p => p.Fecha.Date)
                .Chunk(2)
                .ToList();

            for (int i = 0; i < fechasPorJornada.Count - 1; i++)
            {
                var ultimaFechaJornada = fechasPorJornada[i].Max();
                var primeraFechaSiguienteJornada = fechasPorJornada[i + 1].Min();
                var diasDiferencia = (primeraFechaSiguienteJornada - ultimaFechaJornada).Days;
                Assert.IsTrue(diasDiferencia >= 3);
            }
        }
    }

    [TestMethod]
    public void GenerarFixture_LaFaseDeGruposDura7Dias()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();

        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 });

        var partidos = _repoPartido.ObtenerTodos();
        var primerDia = partidos.Min(p => p.Fecha.Date);
        var ultimoDia = partidos.Max(p => p.Fecha.Date);
        var duracion = (ultimoDia - primerDia).Days;

        Assert.AreEqual(7, duracion);
    }

    [TestMethod]
    public void GenerarFixture_ConMotorInvalido_LanzaExcepcion()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();

        Assert.ThrowsException<InvalidOperationException>(() =>
            _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1, MotorSimulacion = "Inexistente" }));
    }

    [TestMethod]
    public void GenerarFixture_PersisteElMotorDeSimulacionSeleccionado()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();

        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1, MotorSimulacion = "Aleatorio Puro" });

        Assert.AreEqual("Aleatorio Puro", _repoParametros.Obtener().MotorSimulacion);
    }

    [TestMethod]
    public void GenerarFixture_PersisteLosParametrosUsados()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();

        _servicio.GenerarFixture(new ParametrosFixtureDto
        {
            SemillaFixture = 7,
            FechaInicioTorneo = new DateOnly(2026, 7, 1),
            MotorSimulacion = "Aleatorio Puro"
        });

        var parametros = _servicio.ObtenerParametros();
        Assert.AreEqual(7, parametros.SemillaFixture);
        Assert.AreEqual(new DateOnly(2026, 7, 1), parametros.FechaInicioTorneo);
        Assert.AreEqual("Aleatorio Puro", parametros.MotorSimulacion);
    }

    [TestMethod]
    public void EliminarFixture_RestableceLosParametrosADefault()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();
        _servicio.GenerarFixture(new ParametrosFixtureDto
        {
            SemillaFixture = 7,
            FechaInicioTorneo = new DateOnly(2026, 7, 1),
            MotorSimulacion = "Aleatorio Puro"
        });

        _servicio.EliminarFixture();

        var parametros = _servicio.ObtenerParametros();
        Assert.AreEqual(0, parametros.SemillaFixture);
        Assert.AreEqual(new DateOnly(2026, 6, 1), parametros.FechaInicioTorneo);
        Assert.AreEqual("Probabilístico", parametros.MotorSimulacion);
    }

    [TestMethod]
    public void ObtenerMotoresDisponibles_IncluyeProbabilisticoYAleatorioPuro()
    {
        var motores = _servicio.ObtenerMotoresDisponibles().ToList();

        CollectionAssert.Contains(motores, "Probabilístico");
        CollectionAssert.Contains(motores, "Aleatorio Puro");
    }

    [TestMethod]
    public void EliminarFixture_EliminaTodosLosPartidos()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();
        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 });

        _servicio.EliminarFixture();

        Assert.AreEqual(0, _repoPartido.ObtenerTodos().Count());
    }

    [TestMethod]
    public void EliminarFixture_VaciaLosGrupos()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();
        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 });

        _servicio.EliminarFixture();

        foreach (var grupo in _repoGrupo.ObtenerTodos())
            Assert.AreEqual(0, grupo.Equipos.Count);
    }

    [TestMethod]
    public void EliminarFixture_SinFixturePrevio_NoLanzaExcepcion()
    {
        _servicio.EliminarFixture();

        Assert.AreEqual(0, _repoPartido.ObtenerTodos().Count());
    }

    [TestMethod]
    public void EliminarFixture_RegistraLog()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();
        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 });

        _servicio.EliminarFixture();

        var logs = _servicioLogs.ObtenerLogs().ToList();
        Assert.IsTrue(logs.Any(l => l.Accion == "EliminarFixture"));
    }

    [TestMethod]
    public void EliminarFixture_TrasSimular_RestableceElRankingOriginalDeLosEquipos()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();
        var rankingsIniciales = _repoEquipo.ObtenerTodos().ToDictionary(e => e.Nombre, e => e.RankingFifaInicial);

        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 });
        var servicioSimulacion = new ServicioSimulacion(_repoPartido, _repoEquipo, new ServicioRanking(), _motores, _repoParametros);
        servicioSimulacion.SimularResultados(1);

        _servicio.EliminarFixture();

        foreach (var equipo in _repoEquipo.ObtenerTodos())
            Assert.AreEqual(rankingsIniciales[equipo.Nombre], equipo.RankingFifa);
    }

    [TestMethod]
    public void GenerarFixture_TrasEliminarFixtureSimulado_ProduceLaMismaDistribucionConLaMismaSemilla()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();

        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 });
        var distribucion1 = _repoGrupo.ObtenerTodos()
            .Select(g => g.Equipos.Select(e => e.Nombre).ToList())
            .ToList();

        var servicioSimulacion = new ServicioSimulacion(_repoPartido, _repoEquipo, new ServicioRanking(), _motores, _repoParametros);
        servicioSimulacion.SimularResultados(1);

        _servicio.EliminarFixture();
        _servicio.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 });
        var distribucion2 = _repoGrupo.ObtenerTodos()
            .Select(g => g.Equipos.Select(e => e.Nombre).ToList())
            .ToList();

        for (int i = 0; i < distribucion1.Count; i++)
            CollectionAssert.AreEqual(distribucion1[i], distribucion2[i]);
    }

    private void Generar48EquiposConMismoRanking()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        foreach (var equipo in _repoEquipo.ObtenerTodos())
            _repoEquipo.Actualizar(equipo.Nombre, new Equipo(equipo.Nombre, equipo.Confederacion, 300));
    }

    private void Generar4Estadios()
    {
        _repoEstadio.Agregar(new Estadio("Estadio 1", "Ciudad 1", 30000));
        _repoEstadio.Agregar(new Estadio("Estadio 2", "Ciudad 2", 30000));
        _repoEstadio.Agregar(new Estadio("Estadio 3", "Ciudad 3", 30000));
        _repoEstadio.Agregar(new Estadio("Estadio 4", "Ciudad 4", 30000));
    }
}
