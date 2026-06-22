using Dominio;
using Microsoft.EntityFrameworkCore;
using Repositorio;
using Repositorio.DataAccess;

namespace Tests.Repositorios;

[TestClass]
public class TestRepositorioParametrosFixture
{
    private SqlContext _context = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
    }

    [TestCleanup]
    public void Limpiar()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public void Constructor_SinParametrosPrevios_EstableceValoresPorDefecto()
    {
        var repositorio = new RepositorioParametrosFixture(_context);

        var parametros = repositorio.Obtener();
        Assert.AreEqual("Probabilístico", parametros.MotorSimulacion);
        Assert.AreEqual(new DateOnly(2026, 6, 1), parametros.FechaInicioTorneo);
        Assert.AreEqual(3, parametros.MaxPartidosPorDia);
        Assert.AreEqual(3, parametros.SeparacionEntreFechas);
    }

    [TestMethod]
    public void Guardar_ActualizaLosParametros()
    {
        var repositorio = new RepositorioParametrosFixture(_context);

        repositorio.Guardar(new ParametrosFixture(7, new DateOnly(2030, 1, 10), 5, 2, "Aleatorio Puro"));

        var parametros = repositorio.Obtener();
        Assert.AreEqual("Aleatorio Puro", parametros.MotorSimulacion);
        Assert.AreEqual(7, parametros.SemillaFixture);
        Assert.AreEqual(new DateOnly(2030, 1, 10), parametros.FechaInicioTorneo);
        Assert.AreEqual(5, parametros.MaxPartidosPorDia);
        Assert.AreEqual(2, parametros.SeparacionEntreFechas);
    }

    [TestMethod]
    public void Guardar_PersisteEntreInstancias()
    {
        var repositorio = new RepositorioParametrosFixture(_context);
        repositorio.Guardar(new ParametrosFixture(7, new DateOnly(2030, 1, 10), 5, 2, "Aleatorio Puro"));

        var otroRepositorio = new RepositorioParametrosFixture(_context);

        Assert.AreEqual("Aleatorio Puro", otroRepositorio.Obtener().MotorSimulacion);
        Assert.AreEqual(7, otroRepositorio.Obtener().SemillaFixture);
    }

    [TestMethod]
    public void Guardar_ConMotorVacio_LanzaExcepcion()
    {
        var repositorio = new RepositorioParametrosFixture(_context);

        Assert.ThrowsException<ArgumentException>(() =>
            repositorio.Guardar(new ParametrosFixture(0, new DateOnly(2026, 6, 1), 3, 3, "")));
    }

    [TestMethod]
    public void RestablecerDefaults_VuelveALosValoresPorDefecto()
    {
        var repositorio = new RepositorioParametrosFixture(_context);
        repositorio.Guardar(new ParametrosFixture(7, new DateOnly(2030, 1, 10), 5, 2, "Aleatorio Puro"));

        repositorio.RestablecerDefaults();

        var parametros = repositorio.Obtener();
        Assert.AreEqual("Probabilístico", parametros.MotorSimulacion);
        Assert.AreEqual(0, parametros.SemillaFixture);
        Assert.AreEqual(new DateOnly(2026, 6, 1), parametros.FechaInicioTorneo);
    }
}
