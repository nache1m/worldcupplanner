using Dominio;
using Dtos;
using Repositorio;
using Repositorio.DataAccess;
using Servicio;
using Servicio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Tests.Servicios;

[TestClass]
public class TestServicioEquipo
{
    private RepositorioEquipo _repositorio = null!;
    private RepositorioLogs _repoLogs = null!;
    private IServicioLogs _servicioLogs = null!;
    private RepositorioUsuario _repoUsuario = null!;
    private SqlContext _context = null!;
    private ServicioUsuario _servicioUsuario = null!;
    private ServicioEquipo _servicio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
        _repositorio = new RepositorioEquipo(_context);
        _repoLogs = new RepositorioLogs(_context);
        _servicioLogs = new ServicioLogs(_repoLogs);
        _repoUsuario = new RepositorioUsuario(_context);
        _servicioUsuario = new ServicioUsuario(_repoUsuario);
        _servicio = new ServicioEquipo(_repositorio, _servicioLogs, _servicioUsuario);
    }

    [TestCleanup]
    public void Limpiar()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public void AgregarEquipo_LoPersisteYRegistraLog()
    {
        var equipoDto = new EquipoDto("Argentina", Confederacion.CONMEBOL, 1500);

        _servicio.AgregarEquipo(equipoDto);

        Assert.IsNotNull(_servicio.ObtenerEquipoPorNombre("Argentina"));
        Assert.IsTrue(_servicioLogs.ObtenerLogs().Any(l => l.Accion == "AgregarEquipo"));
    }

    [TestMethod]
    public void AgregarEquipo_CuandoConfederacionAlcanzoCupo_LanzaExcepcion()
    {
        for (int i = 1; i <= 8; i++)
        {
            _servicio.AgregarEquipo(new EquipoDto($"AFC_{i:00}", Confederacion.AFC, 1000 + i));
        }

        Assert.ThrowsException<InvalidOperationException>(() =>
            _servicio.AgregarEquipo(new EquipoDto("AFC_09", Confederacion.AFC, 1009)));
    }

    [TestMethod]
    public void GenerarEquiposAutomaticamente_ConservaEquiposExistentesYCompletaHasta48()
    {
        _servicio.AgregarEquipo(new EquipoDto("Argentina", Confederacion.CONMEBOL, 1500));
        _servicio.AgregarEquipo(new EquipoDto("Francia", Confederacion.UEFA, 1600));

        _servicio.GenerarEquiposAutomaticamente(123);

        var equipos = _servicio.ObtenerEquipos().ToList();

        Assert.AreEqual(48, equipos.Count);

        Assert.IsTrue(equipos.Any(e => e.Nombre == "Argentina"));
        Assert.IsTrue(equipos.Any(e => e.Nombre == "Francia"));

        Assert.AreEqual(16, equipos.Count(e => e.Confederacion == Confederacion.UEFA));
        Assert.AreEqual(7, equipos.Count(e => e.Confederacion == Confederacion.CONMEBOL));
        Assert.AreEqual(7, equipos.Count(e => e.Confederacion == Confederacion.CONCACAF));
        Assert.AreEqual(9, equipos.Count(e => e.Confederacion == Confederacion.CAF));
        Assert.AreEqual(8, equipos.Count(e => e.Confederacion == Confederacion.AFC));
        Assert.AreEqual(1, equipos.Count(e => e.Confederacion == Confederacion.OFC));
    }

    [TestMethod]
    public void GenerarEquiposAutomaticamente_ConMismaSemilla_GeneraMismosEquipos()
    {
        var servicio1 = new ServicioEquipo(new RepositorioEquipo(_context));
        var servicio2 = new ServicioEquipo(new RepositorioEquipo(_context));

        servicio1.GenerarEquiposAutomaticamente(99);
        servicio2.GenerarEquiposAutomaticamente(99);

        var equipos1 = servicio1.ObtenerEquipos().OrderBy(e => e.Nombre).ToList();
        var equipos2 = servicio2.ObtenerEquipos().OrderBy(e => e.Nombre).ToList();

        Assert.AreEqual(equipos1.Count, equipos2.Count);

        for (int i = 0; i < equipos1.Count; i++)
        {
            Assert.AreEqual(equipos1[i].Nombre, equipos2[i].Nombre);
            Assert.AreEqual(equipos1[i].Confederacion, equipos2[i].Confederacion);
            Assert.AreEqual(equipos1[i].RankingFifa, equipos2[i].RankingFifa);
        }
    }

    [TestMethod]
    public void GenerarEquiposAutomaticamente_CuandoYaSuperaCupo_LanzaExcepcion()
    {
        for (int i = 1; i <= 16; i++)
            _repositorio.Agregar(new Equipo($"UEFA_{i:00}", Confederacion.UEFA, 1000 + i));
        _repositorio.Agregar(new Equipo("UEFA_17", Confederacion.UEFA, 2000));

        Assert.ThrowsException<InvalidOperationException>(() => _servicio.GenerarEquiposAutomaticamente(1));
    }

    [TestMethod]
    public void ObtenerEquipoPorNombre_CuandoNoExiste_RetornaNull()
    {
        Assert.IsNull(_servicio.ObtenerEquipoPorNombre("Inexistente"));
    }

    [TestMethod]
    public void ObtenerEquiposPorConfederacion_FiltraCorrectamente()
    {
        _servicio.AgregarEquipo(new EquipoDto("Argentina", Confederacion.CONMEBOL, 1500));
        _servicio.AgregarEquipo(new EquipoDto("Brasil", Confederacion.CONMEBOL, 1400));
        _servicio.AgregarEquipo(new EquipoDto("Francia", Confederacion.UEFA, 1600));

        var conmebol = _servicio.ObtenerEquiposPorConfederacion(Confederacion.CONMEBOL).ToList();

        Assert.AreEqual(2, conmebol.Count);
        Assert.IsTrue(conmebol.All(e => e.Confederacion == Confederacion.CONMEBOL));
    }

    [TestMethod]
    public void ActualizarEquipo_MismoEquipoMismaConfederacion_NoLanzaExcepcion()
    {
        _servicio.AgregarEquipo(new EquipoDto("Argentina", Confederacion.CONMEBOL, 1500));

        _servicio.ActualizarEquipo("Argentina", new EquipoDto("Argentina", Confederacion.CONMEBOL, 1800));

        Assert.AreEqual(1800, _servicio.ObtenerEquipoPorNombre("Argentina")!.RankingFifa);
    }

    [TestMethod]
    public void ActualizarEquipo_SinCambiarElRanking_ConservaElInicial()
    {
        _servicio.AgregarEquipo(new EquipoDto("Argentina", Confederacion.CONMEBOL, 1500));
        _servicio.ObtenerEquipoPorNombre("Argentina")!.ActualizarRanking(1530);
        _context.SaveChanges();

        _servicio.ActualizarEquipo("Argentina", new EquipoDto("Argentina", Confederacion.CONMEBOL, 1530, "bandera"));

        var equipo = _servicio.ObtenerEquipoPorNombre("Argentina")!;
        Assert.AreEqual(1530, equipo.RankingFifa);
        Assert.AreEqual(1500, equipo.RankingFifaInicial);
        Assert.AreEqual("bandera", equipo.Bandera);
    }

    [TestMethod]
    public void ActualizarEquipo_CuandoNoExiste_LanzaExcepcion()
    {
        Assert.ThrowsException<InvalidOperationException>(() =>
            _servicio.ActualizarEquipo("Inexistente", new EquipoDto("Inexistente", Confederacion.UEFA, 1500)));
    }

    [TestMethod]
    public void ActualizarEquipo_CuandoConfederacionDestinoAlcanzoCupo_LanzaExcepcion()
    {
        _servicio.AgregarEquipo(new EquipoDto("Nueva Zelanda", Confederacion.OFC, 1000));
        _servicio.AgregarEquipo(new EquipoDto("Argentina", Confederacion.CONMEBOL, 1500));

        Assert.ThrowsException<InvalidOperationException>(() =>
            _servicio.ActualizarEquipo("Argentina", new EquipoDto("Argentina", Confederacion.OFC, 1500)));
    }

    [TestMethod]
    public void EliminarEquipo_QuitaElEquipoYRegistraLog()
    {
        _servicio.AgregarEquipo(new EquipoDto("Argentina", Confederacion.CONMEBOL, 1500));

        _servicio.EliminarEquipo("Argentina");

        Assert.IsNull(_servicio.ObtenerEquipoPorNombre("Argentina"));
        Assert.IsTrue(_servicioLogs.ObtenerLogs().Any(l => l.Accion == "EliminarEquipo"));
    }

    [TestMethod]
    public void EliminarTodosLosEquipos_RemueveTodosLosEquipos()
    {
        _servicio.AgregarEquipo(new EquipoDto("Argentina", Confederacion.CONMEBOL, 1500));
        _servicio.AgregarEquipo(new EquipoDto("Francia", Confederacion.UEFA, 1600));

        _servicio.EliminarTodosLosEquipos();

        Assert.AreEqual(0, _servicio.ObtenerEquipos().Count());
    }

    [TestMethod]
    public void ImportarEquipos_ConCsvValido_AgregaLosEquipos()
    {
        var csv = new[]
        {
            "Nombre,Confederacion,RankingFIFA",
            "Argentina,CONMEBOL,1500",
            "Francia,UEFA,1700"
        };

        _servicio.ImportarEquiposExtensibilidad(csv);

        Assert.IsNotNull(_servicio.ObtenerEquipoPorNombre("Argentina"));
        Assert.IsNotNull(_servicio.ObtenerEquipoPorNombre("Francia"));
    }

    [TestMethod]
    public void ImportarEquipos_LineasVaciasSeIgnoran()
    {
        var csv = new[]
        {
            "Nombre,Confederacion,RankingFIFA",
            "",
            "Argentina,CONMEBOL,1500",
            "   "
        };

        _servicio.ImportarEquiposExtensibilidad(csv);

        Assert.IsNotNull(_servicio.ObtenerEquipoPorNombre("Argentina"));
    }

    [TestMethod]
    public void ImportarEquipos_ConNull_LanzaArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() =>
            _servicio.ImportarEquiposExtensibilidad(null!));
    }

    [TestMethod]
    public void ImportarEquipos_ConSoloEncabezado_LanzaExcepcion()
    {
        var csv = new[] { "Nombre,Confederacion,RankingFIFA" };

        Assert.ThrowsException<InvalidOperationException>(() =>
            _servicio.ImportarEquiposExtensibilidad(csv));
    }

    [TestMethod]
    public void ImportarEquipos_SinColumnaObligatoria_LanzaExcepcion()
    {
        var csv = new[]
        {
            "Nombre,Confederacion",
            "Argentina,CONMEBOL"
        };

        Assert.ThrowsException<InvalidOperationException>(() =>
            _servicio.ImportarEquiposExtensibilidad(csv));
    }

    [TestMethod]
    public void ImportarEquipos_LineaConConfederacionInvalida_RegistraErrorYContinua()
    {
        var csv = new[]
        {
            "Nombre,Confederacion,RankingFIFA",
            "Argentina,XYZ,1500",
            "Francia,UEFA,1700"
        };

        _servicio.ImportarEquiposExtensibilidad(csv);

        Assert.IsNull(_servicio.ObtenerEquipoPorNombre("Argentina"));
        Assert.IsNotNull(_servicio.ObtenerEquipoPorNombre("Francia"));
        Assert.IsTrue(_servicioLogs.ObtenerLogs().Any(l => l.Accion == "ImportarEquipoError"));
    }

    [TestMethod]
    public void ImportarEquipos_LineaConRankingNoNumerico_RegistraError()
    {
        var csv = new[]
        {
            "Nombre,Confederacion,RankingFIFA",
            "Argentina,CONMEBOL,abc"
        };

        _servicio.ImportarEquiposExtensibilidad(csv);

        Assert.IsNull(_servicio.ObtenerEquipoPorNombre("Argentina"));
        Assert.IsTrue(_servicioLogs.ObtenerLogs().Any(l => l.Accion == "ImportarEquipoError"));
    }
}
