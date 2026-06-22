using Dominio;
using Dtos;
using Repositorio;
using Repositorio.DataAccess;
using Servicio;
using Servicio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Tests.Servicios;

[TestClass]
public class TestServicioCruces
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
    private ServicioEstadisticas _servicioEstadisticas = null!;
    private ServicioSimulacion _servicioSimulacion = null!;
    private ServicioFixture _servicioFixture = null!;
    private ServicioCruces _servicio = null!;

    private const int Semilla = 42;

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
        _servicioEstadisticas = new ServicioEstadisticas(_repoPartido);
        _servicioSimulacion = new ServicioSimulacion(_repoPartido, _repoEquipo, new ServicioRanking(), _motores, _repoParametros);
        _servicioFixture = new ServicioFixture(_repoEquipo, _repoEstadio, _repoPartido, _repoGrupo, _repoParametros,
            _motores, _servicioLogs, _servicioUsuario);
        _servicio = new ServicioCruces(_repoGrupo, _repoPartido, _repoEstadio, _servicioEstadisticas, _servicioLogs,
            _servicioUsuario, _servicioSimulacion);
    }

    [TestCleanup]
    public void Limpiar()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    private void PrepararFixtureJugado()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();
        _servicioFixture.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 });
        _servicioSimulacion.SimularResultados(Semilla);
    }

    private void Generar4Estadios()
    {
        _repoEstadio.Agregar(new Estadio("Estadio 1", "Ciudad 1", 30000));
        _repoEstadio.Agregar(new Estadio("Estadio 2", "Ciudad 2", 30000));
        _repoEstadio.Agregar(new Estadio("Estadio 3", "Ciudad 3", 30000));
        _repoEstadio.Agregar(new Estadio("Estadio 4", "Ciudad 4", 30000));
    }

    private void GenerarBracketCompleto()
    {
        PrepararFixtureJugado();
        _servicio.GenerarCruces(Semilla);
        _servicioSimulacion.SimularResultados(Semilla);
        _servicio.GenerarCruces(Semilla);
        _servicioSimulacion.SimularResultados(Semilla);
        _servicio.GenerarCruces(Semilla);
        _servicioSimulacion.SimularResultados(Semilla);
        _servicio.GenerarCruces(Semilla);
        _servicioSimulacion.SimularResultados(Semilla);
        _servicio.GenerarCruces(Semilla);
    }

    [TestMethod]
    public void GenerarCruces_ConFaseDeGruposIncompleta_LanzaExcepcion()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();
        _servicioFixture.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 });

        Assert.ThrowsException<InvalidOperationException>(() => _servicio.GenerarCruces(Semilla));
    }

    [TestMethod]
    public void GenerarCruces_LlamadaSinFaseDeGruposCompleta_NoPersisteCruces()
    {
        var servicioEquipo = new ServicioEquipo(_repoEquipo);
        servicioEquipo.GenerarEquiposAutomaticamente();
        Generar4Estadios();
        _servicioFixture.GenerarFixture(new ParametrosFixtureDto { SemillaFixture = 1 });

        try { _servicio.GenerarCruces(Semilla); } catch (InvalidOperationException) { }

        Assert.IsFalse(_servicio.HayCrucesGenerados());
    }

    [TestMethod]
    public void GenerarCruces_GeneraDieciseisavos_Con16Partidos()
    {
        PrepararFixtureJugado();

        _servicio.GenerarCruces(Semilla);

        var dieciseisavos = _servicio.ObtenerCrucesPorFase(Fase.Dieciseisavos).ToList();
        Assert.AreEqual(16, dieciseisavos.Count);
    }

    [TestMethod]
    public void GenerarCruces_GeneraDieciseisavos_ConEtiquetasA1AA8YB1AB8()
    {
        PrepararFixtureJugado();

        _servicio.GenerarCruces(Semilla);

        var etiquetas = _servicio.ObtenerCrucesPorFase(Fase.Dieciseisavos).Select(p => p.Etiqueta).ToList();
        for (int i = 1; i <= 8; i++)
        {
            Assert.IsTrue(etiquetas.Contains($"A{i}"));
            Assert.IsTrue(etiquetas.Contains($"B{i}"));
        }
    }

    [TestMethod]
    public void GenerarCruces_DieciseisavosNoEnfrentanEquiposDelMismoGrupo()
    {
        PrepararFixtureJugado();

        _servicio.GenerarCruces(Semilla);

        var grupos = _repoGrupo.ObtenerTodos().ToList();
        foreach (var partido in _servicio.ObtenerCrucesPorFase(Fase.Dieciseisavos))
        {
            var grupoLocal = grupos.FirstOrDefault(g => g.Equipos.Contains(partido.EquipoLocal))?.Nombre;
            var grupoVisitante = grupos.FirstOrDefault(g => g.Equipos.Contains(partido.EquipoVisitante))?.Nombre;
            Assert.AreNotEqual(grupoLocal, grupoVisitante,
                $"Partido {partido.Etiqueta}: {partido.EquipoLocal.Nombre} vs {partido.EquipoVisitante.Nombre} - mismo grupo");
        }
    }

    [TestMethod]
    public void GenerarCruces_MismaSemilla_ProduceIgualEmparejamiento()
    {
        PrepararFixtureJugado();
        _servicio.GenerarCruces(Semilla);
        var emparejamientos1 = _servicio.ObtenerCrucesPorFase(Fase.Dieciseisavos)
            .OrderBy(p => p.Etiqueta)
            .Select(p => $"{p.EquipoLocal.Nombre}-{p.EquipoVisitante.Nombre}")
            .ToList();

        Inicializar();
        PrepararFixtureJugado();
        _servicio.GenerarCruces(Semilla);
        var emparejamientos2 = _servicio.ObtenerCrucesPorFase(Fase.Dieciseisavos)
            .OrderBy(p => p.Etiqueta)
            .Select(p => $"{p.EquipoLocal.Nombre}-{p.EquipoVisitante.Nombre}")
            .ToList();

        CollectionAssert.AreEqual(emparejamientos1, emparejamientos2);
    }

    [TestMethod]
    public void GenerarCruces_DistintaSemilla_ProduceDistintoEmparejamiento()
    {
        PrepararFixtureJugado();
        _servicio.GenerarCruces(1);
        var emparejamientos1 = _servicio.ObtenerCrucesPorFase(Fase.Dieciseisavos)
            .OrderBy(p => p.Etiqueta)
            .Select(p => $"{p.EquipoLocal.Nombre}-{p.EquipoVisitante.Nombre}")
            .ToList();

        Inicializar();
        PrepararFixtureJugado();
        _servicio.GenerarCruces(7);
        var emparejamientos2 = _servicio.ObtenerCrucesPorFase(Fase.Dieciseisavos)
            .OrderBy(p => p.Etiqueta)
            .Select(p => $"{p.EquipoLocal.Nombre}-{p.EquipoVisitante.Nombre}")
            .ToList();

        Assert.IsFalse(emparejamientos1.SequenceEqual(emparejamientos2));
    }

    [TestMethod]
    public void GenerarCruces_DieciseisavosJugados_GeneraOctavos()
    {
        PrepararFixtureJugado();
        _servicio.GenerarCruces(Semilla);
        _servicioSimulacion.SimularResultados(Semilla);

        _servicio.GenerarCruces(Semilla);

        var octavos = _servicio.ObtenerCrucesPorFase(Fase.Octavos).ToList();
        Assert.AreEqual(8, octavos.Count);
        for (int i = 1; i <= 8; i++)
            Assert.IsTrue(octavos.Any(p => p.Etiqueta == $"C{i}"));
    }

    [TestMethod]
    public void GenerarCruces_OctavosJugados_GeneraCuartos()
    {
        PrepararFixtureJugado();
        _servicio.GenerarCruces(Semilla);
        _servicioSimulacion.SimularResultados(Semilla);
        _servicio.GenerarCruces(Semilla);
        _servicioSimulacion.SimularResultados(Semilla);

        _servicio.GenerarCruces(Semilla);

        var cuartos = _servicio.ObtenerCrucesPorFase(Fase.Cuartos).ToList();
        Assert.AreEqual(4, cuartos.Count);
        for (int i = 1; i <= 4; i++)
            Assert.IsTrue(cuartos.Any(p => p.Etiqueta == $"D{i}"));
    }

    [TestMethod]
    public void GenerarCruces_CuartosJugados_GeneraSemifinales()
    {
        PrepararFixtureJugado();
        for (int i = 0; i < 3; i++)
        {
            _servicio.GenerarCruces(Semilla);
            _servicioSimulacion.SimularResultados(Semilla);
        }

        _servicio.GenerarCruces(Semilla);

        var semis = _servicio.ObtenerCrucesPorFase(Fase.Semifinal).ToList();
        Assert.AreEqual(2, semis.Count);
        Assert.IsTrue(semis.Any(p => p.Etiqueta == "S1"));
        Assert.IsTrue(semis.Any(p => p.Etiqueta == "S2"));
    }

    [TestMethod]
    public void GenerarCruces_SemifinalesJugadas_GeneraFinalYTercerPuesto()
    {
        PrepararFixtureJugado();
        for (int i = 0; i < 4; i++)
        {
            _servicio.GenerarCruces(Semilla);
            _servicioSimulacion.SimularResultados(Semilla);
        }

        _servicio.GenerarCruces(Semilla);

        var final = _servicio.ObtenerCrucesPorFase(Fase.Final).ToList();
        var tercerPuesto = _servicio.ObtenerCrucesPorFase(Fase.TercerPuesto).ToList();
        Assert.AreEqual(1, final.Count);
        Assert.AreEqual(1, tercerPuesto.Count);
    }

    [TestMethod]
    public void GenerarCruces_OctavosUsanGanadoresDeDieciseisavos()
    {
        PrepararFixtureJugado();
        _servicio.GenerarCruces(Semilla);
        _servicioSimulacion.SimularResultados(Semilla);

        _servicio.GenerarCruces(Semilla);

        var dieciseisavos = _servicio.ObtenerCrucesPorFase(Fase.Dieciseisavos).ToList();
        var octavos = _servicio.ObtenerCrucesPorFase(Fase.Octavos).ToList();

        for (int i = 1; i <= 8; i++)
        {
            var a = dieciseisavos.First(p => p.Etiqueta == $"A{i}");
            var b = dieciseisavos.First(p => p.Etiqueta == $"B{i}");
            var c = octavos.First(p => p.Etiqueta == $"C{i}");
            Assert.AreEqual(a.Vencedor, c.EquipoLocal);
            Assert.AreEqual(b.Vencedor, c.EquipoVisitante);
        }
    }

    [TestMethod]
    public void GenerarCruces_FinalEsEntreGanadoresDeSemifinales()
    {
        GenerarBracketCompleto();

        var semis = _servicio.ObtenerCrucesPorFase(Fase.Semifinal).ToList();
        var final = _servicio.ObtenerCrucesPorFase(Fase.Final).Single();

        Assert.AreEqual(semis.First(p => p.Etiqueta == "S1").Vencedor, final.EquipoLocal);
        Assert.AreEqual(semis.First(p => p.Etiqueta == "S2").Vencedor, final.EquipoVisitante);
    }

    [TestMethod]
    public void GenerarCruces_TercerPuestoEsEntrePerdedoresDeSemifinales()
    {
        GenerarBracketCompleto();

        var semis = _servicio.ObtenerCrucesPorFase(Fase.Semifinal).ToList();
        var tercerPuesto = _servicio.ObtenerCrucesPorFase(Fase.TercerPuesto).Single();

        var perdedorS1 = semis.First(p => p.Etiqueta == "S1").Vencedor == semis.First(p => p.Etiqueta == "S1").EquipoLocal
            ? semis.First(p => p.Etiqueta == "S1").EquipoVisitante
            : semis.First(p => p.Etiqueta == "S1").EquipoLocal;
        var perdedorS2 = semis.First(p => p.Etiqueta == "S2").Vencedor == semis.First(p => p.Etiqueta == "S2").EquipoLocal
            ? semis.First(p => p.Etiqueta == "S2").EquipoVisitante
            : semis.First(p => p.Etiqueta == "S2").EquipoLocal;

        Assert.AreEqual(perdedorS1, tercerPuesto.EquipoLocal);
        Assert.AreEqual(perdedorS2, tercerPuesto.EquipoVisitante);
    }

    [TestMethod]
    public void GenerarCruces_FinalYTercerPuesto_SeJueganMismoDia()
    {
        GenerarBracketCompleto();

        var final = _servicio.ObtenerCrucesPorFase(Fase.Final).Single();
        var tercerPuesto = _servicio.ObtenerCrucesPorFase(Fase.TercerPuesto).Single();
        Assert.AreEqual(final.Fecha.Date, tercerPuesto.Fecha.Date);
    }

    [TestMethod]
    public void GenerarCruces_FinalSeJuegaDespuesDeTercerPuesto()
    {
        GenerarBracketCompleto();

        var final = _servicio.ObtenerCrucesPorFase(Fase.Final).Single();
        var tercerPuesto = _servicio.ObtenerCrucesPorFase(Fase.TercerPuesto).Single();
        Assert.IsTrue(final.Fecha > tercerPuesto.Fecha);
    }

    [TestMethod]
    public void GenerarCruces_DieciseisavosSinJugar_NoGeneraOctavos()
    {
        PrepararFixtureJugado();
        _servicio.GenerarCruces(Semilla);

        _servicio.GenerarCruces(Semilla);

        Assert.AreEqual(0, _servicio.ObtenerCrucesPorFase(Fase.Octavos).Count());
    }

    [TestMethod]
    public void GenerarCruces_FinalGenerada_NoVuelveAGenerar()
    {
        GenerarBracketCompleto();
        var partidosAntes = _repoPartido.ObtenerTodos().Count();

        _servicio.GenerarCruces(Semilla);

        Assert.AreEqual(partidosAntes, _repoPartido.ObtenerTodos().Count());
    }

    [TestMethod]
    public void GenerarCruces_RegistraLogPorCadaFaseGenerada()
    {
        PrepararFixtureJugado();

        _servicio.SimularTorneo(Semilla);

        var logs = _servicioLogs.ObtenerLogs().Select(l => l.Accion).ToList();
        Assert.IsTrue(logs.Contains($"Generar{Fase.Dieciseisavos}"));
        Assert.IsTrue(logs.Contains($"Generar{Fase.Octavos}"));
        Assert.IsTrue(logs.Contains($"Generar{Fase.Cuartos}"));
        Assert.IsTrue(logs.Contains($"Generar{Fase.Semifinal}"));
        Assert.IsTrue(logs.Contains($"Generar{Fase.Final}"));
    }

    [TestMethod]
    public void GenerarCruces_TodosLosLogsDeFasesIncluyenLaSemilla()
    {
        PrepararFixtureJugado();

        _servicio.SimularTorneo(Semilla);

        var acciones = new[] { Fase.Dieciseisavos, Fase.Octavos, Fase.Cuartos, Fase.Semifinal, Fase.Final }
            .Select(f => $"Generar{f}");
        foreach (var accion in acciones)
        {
            var log = _servicioLogs.ObtenerLogs().FirstOrDefault(l => l.Accion == accion);
            Assert.IsNotNull(log, $"Falta log para {accion}");
            StringAssert.Contains(log.Detalles, Semilla.ToString());
        }
    }

    [TestMethod]
    public void HayCrucesGenerados_RepositorioVacio_RetornaFalse()
    {
        Assert.IsFalse(_servicio.HayCrucesGenerados());
    }

    [TestMethod]
    public void HayCrucesGenerados_SinCruces_RetornaFalse()
    {
        PrepararFixtureJugado();

        Assert.IsFalse(_servicio.HayCrucesGenerados());
    }

    [TestMethod]
    public void HayCrucesGenerados_ConCruces_RetornaTrue()
    {
        PrepararFixtureJugado();
        _servicio.GenerarCruces(Semilla);

        Assert.IsTrue(_servicio.HayCrucesGenerados());
    }

    [TestMethod]
    public void HaySiguienteRondaPorGenerar_RepositorioVacio_RetornaFalse()
    {
        Assert.IsFalse(_servicio.HaySiguienteRondaPorGenerar());
    }

    [TestMethod]
    public void HaySiguienteRondaPorGenerar_FaseGruposJugada_RetornaTrue()
    {
        PrepararFixtureJugado();

        Assert.IsTrue(_servicio.HaySiguienteRondaPorGenerar());
    }

    [TestMethod]
    public void HaySiguienteRondaPorGenerar_DieciseisavosSinJugar_RetornaFalse()
    {
        PrepararFixtureJugado();
        _servicio.GenerarCruces(Semilla);

        Assert.IsFalse(_servicio.HaySiguienteRondaPorGenerar());
    }

    [TestMethod]
    public void HaySiguienteRondaPorGenerar_FinalGenerada_RetornaFalse()
    {
        GenerarBracketCompleto();

        Assert.IsFalse(_servicio.HaySiguienteRondaPorGenerar());
    }

    [TestMethod]
    public void ObtenerCrucesPorFase_FaseInexistente_RetornaVacio()
    {
        PrepararFixtureJugado();

        var resultado = _servicio.ObtenerCrucesPorFase(Fase.Octavos);

        Assert.AreEqual(0, resultado.Count());
    }

    [TestMethod]
    public void SimularTorneo_GeneraTodasLasFasesHastaLaFinal()
    {
        PrepararFixtureJugado();

        _servicio.SimularTorneo(Semilla);

        Assert.AreEqual(16, _servicio.ObtenerCrucesPorFase(Fase.Dieciseisavos).Count());
        Assert.AreEqual(8, _servicio.ObtenerCrucesPorFase(Fase.Octavos).Count());
        Assert.AreEqual(4, _servicio.ObtenerCrucesPorFase(Fase.Cuartos).Count());
        Assert.AreEqual(2, _servicio.ObtenerCrucesPorFase(Fase.Semifinal).Count());
        Assert.AreEqual(1, _servicio.ObtenerCrucesPorFase(Fase.Final).Count());
        Assert.AreEqual(1, _servicio.ObtenerCrucesPorFase(Fase.TercerPuesto).Count());
    }

    [TestMethod]
    public void SimularTorneo_TodosLosPartidosQuedanJugados()
    {
        PrepararFixtureJugado();

        _servicio.SimularTorneo(Semilla);

        var partidosCruces = _repoPartido.ObtenerTodos().Where(p => p.Fase != null);
        Assert.IsTrue(partidosCruces.All(p => p.Jugado));
    }

    [TestMethod]
    public void SimularTorneo_FinalTieneUnicoVencedor()
    {
        PrepararFixtureJugado();

        _servicio.SimularTorneo(Semilla);

        var final = _servicio.ObtenerCrucesPorFase(Fase.Final).Single();
        Assert.IsNotNull(final.Vencedor);
    }

    [TestMethod]
    public void PuedeEditarse_PartidoDeGrupos_SinCruces_RetornaTrue()
    {
        PrepararFixtureJugado();

        var partidoGrupos = _repoPartido.ObtenerTodos().First(p => p.Fase == null);
        Assert.IsTrue(_servicio.PuedeEditarse(partidoGrupos));
    }

    [TestMethod]
    public void PuedeEditarse_PartidoDeGrupos_ConCrucesGenerados_RetornaFalse()
    {
        PrepararFixtureJugado();
        _servicio.GenerarCruces(Semilla);

        var partidoGrupos = _repoPartido.ObtenerTodos().First(p => p.Fase == null);
        Assert.IsFalse(_servicio.PuedeEditarse(partidoGrupos));
    }

    [TestMethod]
    public void PuedeEditarse_Dieciseisavos_SinOctavos_RetornaTrue()
    {
        PrepararFixtureJugado();
        _servicio.GenerarCruces(Semilla);

        var partido = _servicio.ObtenerCrucesPorFase(Fase.Dieciseisavos).First();
        Assert.IsTrue(_servicio.PuedeEditarse(partido));
    }

    [TestMethod]
    public void PuedeEditarse_Dieciseisavos_ConOctavosGenerados_RetornaFalse()
    {
        PrepararFixtureJugado();
        _servicio.GenerarCruces(Semilla);
        _servicioSimulacion.SimularResultados(Semilla);
        _servicio.GenerarCruces(Semilla);

        var partido = _servicio.ObtenerCrucesPorFase(Fase.Dieciseisavos).First();
        Assert.IsFalse(_servicio.PuedeEditarse(partido));
    }

    [TestMethod]
    public void PuedeEditarse_Semifinal_ConFinalGenerada_RetornaFalse()
    {
        GenerarBracketCompleto();

        var semi = _servicio.ObtenerCrucesPorFase(Fase.Semifinal).First();
        Assert.IsFalse(_servicio.PuedeEditarse(semi));
    }

    [TestMethod]
    public void PuedeEditarse_Final_RetornaTrue()
    {
        GenerarBracketCompleto();

        var final = _servicio.ObtenerCrucesPorFase(Fase.Final).Single();
        Assert.IsTrue(_servicio.PuedeEditarse(final));
    }

    [TestMethod]
    public void PuedeEditarse_TercerPuesto_RetornaTrue()
    {
        GenerarBracketCompleto();

        var tercerPuesto = _servicio.ObtenerCrucesPorFase(Fase.TercerPuesto).Single();
        Assert.IsTrue(_servicio.PuedeEditarse(tercerPuesto));
    }
}
