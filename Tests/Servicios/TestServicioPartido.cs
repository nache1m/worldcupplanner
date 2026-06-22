using Dominio;
using Dtos;
using Microsoft.EntityFrameworkCore;
using Repositorio;
using Repositorio.DataAccess;
using Servicio;
using Servicio.Interfaces;

namespace Tests.Servicios;

[TestClass]
public class TestServicioPartido
{
    private RepositorioPartido _repositorio = null!;
    private RepositorioEstadio _repositorioEstadio = null!;
    private RepositorioEquipo _repositorioEquipo = null!;
    private RepositorioLogs _repoLogs = null!;
    private RepositorioUsuario _repositorioUsuario = null!;
    private IServicioLogs _servicioLogs = null!;
    private ServicioPartido _servicio = null!;
    private SqlContext _context = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
        _repositorio = new RepositorioPartido(_context);
        _repositorioEstadio = new RepositorioEstadio(_context);
        _repositorioEquipo = new RepositorioEquipo(_context);
        _repositorioUsuario = new RepositorioUsuario(_context);
        _repoLogs = new RepositorioLogs(_context);
        _servicioLogs = new ServicioLogs(_repoLogs);
        _servicio = new ServicioPartido(_repositorio, _repositorioEstadio, _repositorioEquipo, new ServicioRanking(),
            _servicioLogs);

        _repositorioEstadio.Agregar(new Estadio("Est1", "Ciudad", 30000));
        _repositorioEquipo.Agregar(new Equipo("Local", Confederacion.UEFA, 1500));
        _repositorioEquipo.Agregar(new Equipo("Visitante", Confederacion.UEFA, 1400));
        _repositorioUsuario.Agregar(new Usuario("Per", "Iodista", "periodista@test.com",
            new DateOnly(1990, 1, 1), "Periodista123!", Roles.Periodista));
    }

    private PartidoDto CrearPartidoDto(Grupos grupo)
    {
        return new PartidoDto(DateTime.Now, "Est1", "Local", "Visitante", grupo);
    }

    [TestMethod]
    public void RegistrarPartido_AgregaPartidoCorrectamente()
    {
        var pDto = CrearPartidoDto(Grupos.A);

        _servicio.RegistrarPartido(pDto);

        var partidos = _servicio.ObtenerPartidos().ToList();
        var obtenido = partidos.FirstOrDefault();

        Assert.IsNotNull(obtenido);
        Assert.AreEqual(Grupos.A, obtenido!.Grupo);
    }

    [TestMethod]
    public void RegistrarPartido_CuandoPartidoEsNull_LanzaArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _servicio.RegistrarPartido(null!));
    }

    [TestMethod]
    public void RegistrarPartido_AsignaIdsAutogeneradosIncrementales()
    {
        var p1Dto = CrearPartidoDto(Grupos.B);
        var p2Dto = CrearPartidoDto(Grupos.C);

        _servicio.RegistrarPartido(p1Dto);
        _servicio.RegistrarPartido(p2Dto);

        var partidos = _servicio.ObtenerPartidos().OrderBy(p => p.Id).ToList();

        Assert.AreEqual(1, partidos[0].Id);
        Assert.AreEqual(2, partidos[1].Id);
        Assert.AreNotEqual(partidos[0].Id, partidos[1].Id);
    }

    [TestMethod]
    public void ObtenerPartidoPorId_CuandoNoExiste_RetornaNull()
    {
        var res = _servicio.ObtenerPartidoPorId(999);
        Assert.IsNull(res);
    }

    [TestMethod]
    public void ObtenerPartidosPorGrupo_RetornaSoloDelGrupo()
    {
        _servicio.RegistrarPartido(CrearPartidoDto(Grupos.A));
        _servicio.RegistrarPartido(CrearPartidoDto(Grupos.B));
        _servicio.RegistrarPartido(CrearPartidoDto(Grupos.A));

        var grupoA = _servicio.ObtenerPartidosPorGrupo(Grupos.A).ToList();

        Assert.AreEqual(2, grupoA.Count);
        Assert.IsTrue(grupoA.All(p => p.Grupo == Grupos.A));
    }

    [TestMethod]
    public void ObtenerPartidos_RetornaTodosLosPartidos()
    {
        _servicio.RegistrarPartido(CrearPartidoDto(Grupos.D));
        _servicio.RegistrarPartido(CrearPartidoDto(Grupos.E));

        var todos = _servicio.ObtenerPartidos().ToList();

        Assert.AreEqual(2, todos.Count);
        Assert.IsTrue(todos.Any(p => p.Grupo == Grupos.D));
        Assert.IsTrue(todos.Any(p => p.Grupo == Grupos.E));
    }

    [TestMethod]
    public void EliminarPartido_CuandoExiste_RemuevePartido()
    {
        _servicio.RegistrarPartido(CrearPartidoDto(Grupos.F));

        var partido = _servicio.ObtenerPartidos().First();
        _servicio.EliminarPartido(partido.Id);

        Assert.IsNull(_servicio.ObtenerPartidoPorId(partido.Id));
    }

    [TestMethod]
    public void EliminarPartido_CuandoNoExiste_LanzaInvalidOperationException()
    {
        Assert.ThrowsException<InvalidOperationException>(() => _servicio.EliminarPartido(404));
    }

    [TestMethod]
    public void RegistrarPartido_RegistraLog()
    {
        _servicio.RegistrarPartido(CrearPartidoDto(Grupos.A));

        Assert.IsTrue(_servicioLogs.ObtenerLogs().Any(l => l.Accion == "RegistrarPartido"));
    }

    [TestMethod]
    public void ActualizarPartido_AplicaCambios()
    {
        _servicio.RegistrarPartido(CrearPartidoDto(Grupos.A));
        var partido = _servicio.ObtenerPartidos().First();

        var dtoActualizado = new PartidoDto(DateTime.Now, "Est1", "Local", "Visitante", Grupos.A)
        {
            GolesLocal = 3,
            GolesVisitante = 1
        };
        _servicio.ActualizarPartido(dtoActualizado, partido.Id);

        var obtenido = _servicio.ObtenerPartidoPorId(partido.Id);
        Assert.AreEqual(3, obtenido!.GolesLocal);
        Assert.AreEqual(1, obtenido.GolesVisitante);
    }

    [TestMethod]
    public void ActualizarPartido_RegistraLog()
    {
        _servicio.RegistrarPartido(CrearPartidoDto(Grupos.A));
        var partido = _servicio.ObtenerPartidos().First();

        _servicio.ActualizarPartido(CrearPartidoDto(Grupos.A), partido.Id);

        Assert.IsTrue(_servicioLogs.ObtenerLogs().Any(l => l.Accion == "ActualizarPartido"));
    }

    [TestMethod]
    public void ActualizarPartido_CuandoNoExiste_LanzaInvalidOperationException()
    {
        Assert.ThrowsException<InvalidOperationException>(() =>
            _servicio.ActualizarPartido(CrearPartidoDto(Grupos.A), 999));
    }

    [TestMethod]
    public void ActualizarPartido_CuandoYaEstaJugado_PermiteCorregirYRecalculaRanking()
    {
        _servicio.RegistrarPartido(CrearPartidoDto(Grupos.A));
        var partido = _servicio.ObtenerPartidos().First();
        var local = _repositorioEquipo.Obtener("Local")!;
        var visitante = _repositorioEquipo.Obtener("Visitante")!;

        var dtoConResultado = new PartidoDto(DateTime.Now, "Est1", "Local", "Visitante", Grupos.A)
        {
            GolesLocal = 2,
            GolesVisitante = 1
        };
        _servicio.ActualizarPartido(dtoConResultado, partido.Id);

        var rankingLocalTrasVictoria = local.RankingFifa;
        var rankingVisitanteTrasVictoria = visitante.RankingFifa;

        var dtoCorreccion = new PartidoDto(DateTime.Now, "Est1", "Local", "Visitante", Grupos.A)
        {
            GolesLocal = 0,
            GolesVisitante = 3
        };
        _servicio.ActualizarPartido(dtoCorreccion, partido.Id);

        var obtenido = _servicio.ObtenerPartidoPorId(partido.Id);
        Assert.AreEqual(0, obtenido!.GolesLocal);
        Assert.AreEqual(3, obtenido.GolesVisitante);
        Assert.AreNotEqual(rankingLocalTrasVictoria, local.RankingFifa,
            "El ranking debe recalcularse a partir del resultado corregido, no acumularse sobre el anterior.");
        Assert.AreNotEqual(rankingVisitanteTrasVictoria, visitante.RankingFifa);
        Assert.IsTrue(local.RankingFifa < rankingLocalTrasVictoria,
            "Local pasó de ganar a perder, su ranking debe quedar por debajo del que tenía tras la victoria.");
    }

    [TestMethod]
    public void ActualizarPartido_PartidoPosteriorYaJugado_SeRecalculaEnCascada()
    {
        _repositorioEquipo.Agregar(new Equipo("Tercero", Confederacion.UEFA, 1400));

        _servicio.RegistrarPartido(CrearPartidoDto(Grupos.A));
        var partidoLocalVsVisitante = _servicio.ObtenerPartidos().First();

        var dtoPartido2 = new PartidoDto(DateTime.Now.AddDays(1), "Est1", "Local", "Tercero", Grupos.A);
        _servicio.RegistrarPartido(dtoPartido2);
        var partidoLocalVsTercero = _servicio.ObtenerPartidos().First(p => p.Id != partidoLocalVsVisitante.Id);

        _servicio.ActualizarPartido(new PartidoDto(DateTime.Now, "Est1", "Local", "Visitante", Grupos.A)
        {
            GolesLocal = 2,
            GolesVisitante = 0
        }, partidoLocalVsVisitante.Id);

        _servicio.ActualizarPartido(new PartidoDto(DateTime.Now.AddDays(1), "Est1", "Local", "Tercero", Grupos.A)
        {
            GolesLocal = 1,
            GolesVisitante = 0
        }, partidoLocalVsTercero.Id);

        var rankingLocalConVictoriaInicial = _repositorioEquipo.Obtener("Local")!.RankingFifa;

        _servicio.ActualizarPartido(new PartidoDto(DateTime.Now, "Est1", "Local", "Visitante", Grupos.A)
        {
            GolesLocal = 0,
            GolesVisitante = 2
        }, partidoLocalVsVisitante.Id);

        Assert.AreNotEqual(rankingLocalConVictoriaInicial, _repositorioEquipo.Obtener("Local")!.RankingFifa,
            "Cambiar el resultado del primer partido debe recalcular tambien el efecto del segundo partido sobre Local.");
    }

    [TestMethod]
    public void EliminarPartido_RegistraLog()
    {
        _servicio.RegistrarPartido(CrearPartidoDto(Grupos.A));
        var partido = _servicio.ObtenerPartidos().First();

        _servicio.EliminarPartido(partido.Id);

        Assert.IsTrue(_servicioLogs.ObtenerLogs().Any(l => l.Accion == "EliminarPartido"));
    }
}
