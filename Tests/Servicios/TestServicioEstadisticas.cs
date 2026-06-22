using Dominio;
using Repositorio;
using Repositorio.DataAccess;
using Servicio;
using Microsoft.EntityFrameworkCore;

namespace Tests.Servicios;

[TestClass]
public class TestServicioEstadisticas
{
    private RepositorioPartido _repositorioPartido = null!;
    private ServicioEstadisticas _servicio = null!;
    private SqlContext _context = null!;
    private Equipo _argentina = null!;
    private Equipo _brasil = null!;
    private Equipo _uruguay = null!;
    private Estadio _estadio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
        _repositorioPartido = new RepositorioPartido(_context);
        _servicio = new ServicioEstadisticas(_repositorioPartido);
        _argentina = new Equipo("Argentina", Confederacion.CONMEBOL, 1800);
        _brasil = new Equipo("Brasil", Confederacion.CONMEBOL, 1700);
        _uruguay = new Equipo("Uruguay", Confederacion.CONMEBOL, 1600);
        _estadio = new Estadio("Centenario", "Montevideo", 60000);
    }

    [TestCleanup]
    public void Limpiar()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public void ObtenerEstadisticas_SinPartidos_RetornaTodoEnCero()
    {
        var estadisticas = _servicio.ObtenerEstadisticas(_argentina, Grupos.A);

        Assert.AreEqual(0, estadisticas.PartidosJugados);
        Assert.AreEqual(0, estadisticas.PartidosGanados);
        Assert.AreEqual(0, estadisticas.PartidosEmpatados);
        Assert.AreEqual(0, estadisticas.PartidosPerdidos);
        Assert.AreEqual(0, estadisticas.GolesFavor);
        Assert.AreEqual(0, estadisticas.GolesContra);
        Assert.AreEqual(0, estadisticas.Puntos);
        Assert.AreEqual(0, estadisticas.DiferenciaGoles);
    }

    [TestMethod]
    public void ObtenerEstadisticas_PartidosNoJugados_NoLosCuenta()
    {
        _repositorioPartido.Agregar(new Partido(DateTime.Now, _estadio, _argentina, _brasil, Grupos.A));

        var estadisticas = _servicio.ObtenerEstadisticas(_argentina, Grupos.A);

        Assert.AreEqual(0, estadisticas.PartidosJugados);
    }

    [TestMethod]
    public void ObtenerEstadisticas_VictoriaComoLocal_SumaTresPuntos()
    {
        _repositorioPartido.Agregar(new Partido( DateTime.Now, _estadio, _argentina, _brasil, Grupos.A, 2, 1));

        var estadisticas = _servicio.ObtenerEstadisticas(_argentina, Grupos.A);

        Assert.AreEqual(1, estadisticas.PartidosJugados);
        Assert.AreEqual(1, estadisticas.PartidosGanados);
        Assert.AreEqual(0, estadisticas.PartidosEmpatados);
        Assert.AreEqual(0, estadisticas.PartidosPerdidos);
        Assert.AreEqual(2, estadisticas.GolesFavor);
        Assert.AreEqual(1, estadisticas.GolesContra);
        Assert.AreEqual(3, estadisticas.Puntos);
        Assert.AreEqual(1, estadisticas.DiferenciaGoles);
    }

    [TestMethod]
    public void ObtenerEstadisticas_VictoriaComoVisitante_SumaTresPuntos()
    {
        _repositorioPartido.Agregar(new Partido(DateTime.Now, _estadio, _brasil, _argentina, Grupos.A, 0, 3));

        var estadisticas = _servicio.ObtenerEstadisticas(_argentina, Grupos.A);

        Assert.AreEqual(1, estadisticas.PartidosGanados);
        Assert.AreEqual(3, estadisticas.GolesFavor);
        Assert.AreEqual(0, estadisticas.GolesContra);
        Assert.AreEqual(3, estadisticas.Puntos);
    }

    [TestMethod]
    public void ObtenerEstadisticas_Empate_SumaUnPunto()
    {
        _repositorioPartido.Agregar(new Partido( DateTime.Now, _estadio, _argentina, _brasil, Grupos.A, 1, 1));

        var estadisticas = _servicio.ObtenerEstadisticas(_argentina, Grupos.A);

        Assert.AreEqual(1, estadisticas.PartidosJugados);
        Assert.AreEqual(0, estadisticas.PartidosGanados);
        Assert.AreEqual(1, estadisticas.PartidosEmpatados);
        Assert.AreEqual(0, estadisticas.PartidosPerdidos);
        Assert.AreEqual(1, estadisticas.Puntos);
    }

    [TestMethod]
    public void ObtenerEstadisticas_Derrota_NoSumaPuntos()
    {
        _repositorioPartido.Agregar(new Partido(DateTime.Now, _estadio, _argentina, _brasil, Grupos.A, 0, 2));

        var estadisticas = _servicio.ObtenerEstadisticas(_argentina, Grupos.A);

        Assert.AreEqual(1, estadisticas.PartidosJugados);
        Assert.AreEqual(0, estadisticas.PartidosGanados);
        Assert.AreEqual(1, estadisticas.PartidosPerdidos);
        Assert.AreEqual(0, estadisticas.GolesFavor);
        Assert.AreEqual(2, estadisticas.GolesContra);
        Assert.AreEqual(0, estadisticas.Puntos);
        Assert.AreEqual(-2, estadisticas.DiferenciaGoles);
    }

    [TestMethod]
    public void ObtenerEstadisticas_VariosPartidosDelMismoGrupo_LosAcumula()
    {
        _repositorioPartido.Agregar(new Partido(DateTime.Now, _estadio, _argentina, _brasil, Grupos.A, 2, 0));
        _repositorioPartido.Agregar(new Partido(DateTime.Now, _estadio, _argentina, _uruguay, Grupos.A, 1, 1));
        _repositorioPartido.Agregar(new Partido(DateTime.Now, _estadio, _brasil, _argentina, Grupos.A, 3, 1));

        var estadisticas = _servicio.ObtenerEstadisticas(_argentina, Grupos.A);

        Assert.AreEqual(3, estadisticas.PartidosJugados);
        Assert.AreEqual(1, estadisticas.PartidosGanados);
        Assert.AreEqual(1, estadisticas.PartidosEmpatados);
        Assert.AreEqual(1, estadisticas.PartidosPerdidos);
        Assert.AreEqual(4, estadisticas.GolesFavor);
        Assert.AreEqual(4, estadisticas.GolesContra);
        Assert.AreEqual(4, estadisticas.Puntos);
        Assert.AreEqual(0, estadisticas.DiferenciaGoles);
    }

    [TestMethod]
    public void ObtenerEstadisticas_IgnoraPartidosDeOtrosGrupos()
    {
        _repositorioPartido.Agregar(new Partido(DateTime.Now, _estadio, _argentina, _brasil, Grupos.A, 2, 0));
        _repositorioPartido.Agregar(new Partido(DateTime.Now, _estadio, _argentina, _uruguay, Grupos.B, 5, 0));

        var estadisticas = _servicio.ObtenerEstadisticas(_argentina, Grupos.A);

        Assert.AreEqual(1, estadisticas.PartidosJugados);
        Assert.AreEqual(2, estadisticas.GolesFavor);
    }

    [TestMethod]
    public void ObtenerEstadisticas_IgnoraPartidosDeOtrosEquipos()
    {
        _repositorioPartido.Agregar(new Partido(DateTime.Now, _estadio, _brasil, _uruguay, Grupos.A, 1, 0));

        var estadisticas = _servicio.ObtenerEstadisticas(_argentina, Grupos.A);

        Assert.AreEqual(0, estadisticas.PartidosJugados);
    }
}
