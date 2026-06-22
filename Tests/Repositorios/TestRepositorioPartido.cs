using Dominio;
using Repositorio;
using Repositorio.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace Tests.Repositorios;

[TestClass]
public class TestRepositorioPartido
{
    private RepositorioPartido _repositorio = null!;
    private SqlContext _context = null!;
    private Equipo equipoLocal = new Equipo("Argentina", Confederacion.CONMEBOL, 1500);
    private Equipo equipoVisitante = new Equipo("Brasil", Confederacion.CONMEBOL, 1400);
    private Estadio estadio = new Estadio("Estadio Centenario", "Montevideo", 60000);
    private DateTime fecha = new DateTime(2026, 6, 15, 18, 0, 0);

    [TestInitialize]
    public void Inicializar()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
        _repositorio = new RepositorioPartido(_context);
    }

    [TestCleanup]
    public void Limpiar()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public void Agregar_Partido_SeGuardaCorrectamente()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);

        _repositorio.Agregar(partido);

        var id = partido.Id;
        Assert.IsTrue(_repositorio.Existe(id));
        var partidoObtenido = _repositorio.Obtener(id);

        Assert.IsNotNull(partidoObtenido);
        Assert.AreEqual(id, partidoObtenido.Id);
        Assert.AreEqual(equipoLocal, partidoObtenido.EquipoLocal);
    }

    [TestMethod]
    public void Obtener_CuandoNoExiste_RetornaNull()
    {
        var resultado = _repositorio.Obtener(99);

        Assert.IsNull(resultado);
    }

    [TestMethod]
    public void ObtenerPorGrupo_RetornaPartidosDelGrupo()
    {
        var p1 = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);
        var p2 = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.B);

        _repositorio.Agregar(p1);
        _repositorio.Agregar(p2);

        var resultado = _repositorio.ObtenerPorGrupo(Grupos.A).ToList();

        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual(p1.Id, resultado[0].Id);
    }

    [TestMethod]
    public void ObtenerTodos_RetornaTodos()
    {
        var p1 = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);
        var p2 = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.B);

        _repositorio.Agregar(p1);
        _repositorio.Agregar(p2);

        var partidos = _repositorio.ObtenerTodos().ToList();

        Assert.AreEqual(2, partidos.Count);
    }

    [TestMethod]
    public void Eliminar_PartidoExistente_LoRemueve()
    {
        var p1 = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);
        _repositorio.Agregar(p1);

        _repositorio.Eliminar(p1.Id);

        Assert.IsFalse(_repositorio.Existe(p1.Id));
        Assert.IsNull(_repositorio.Obtener(p1.Id));
    }

    [TestMethod]
    public void Eliminar_PartidoInexistente_LanzaExcepcion()
    {
        Assert.ThrowsException<InvalidOperationException>(() => _repositorio.Eliminar(99));
    }

    [TestMethod]
    public void Agregar_PartidoNull_LanzaArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _repositorio.Agregar(null!));
    }

    [TestMethod]
    public void Existe_PartidoNoExiste_RetornaFalse()
    {
        Assert.IsFalse(_repositorio.Existe(99));
    }

    [TestMethod]
    public void ActualizarPartido_ActualizaCamposCorrectamente()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);
        _repositorio.Agregar(partido);

        var nuevoEstadio = new Estadio("Otro Estadio", "Otra Ciudad", 25000);
        var dto = new Partido(fecha.AddDays(1), nuevoEstadio, equipoLocal, equipoVisitante, Grupos.A, 2, 1)
        {
            Id = partido.Id
        };
        _repositorio.ActualizarPartido(dto);

        var resultado = _repositorio.Obtener(partido.Id);
        Assert.AreEqual(2, resultado!.GolesLocal);
        Assert.AreEqual(1, resultado.GolesVisitante);
        Assert.AreEqual("Otro Estadio", resultado.Estadio.Nombre);
    }

    [TestMethod]
    public void ActualizarPartido_Null_LanzaArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _repositorio.ActualizarPartido(null!));
    }

    [TestMethod]
    public void ActualizarPartido_PartidoInexistente_LanzaExcepcion()
    {
        var dto = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A) { Id = 99 };
        Assert.ThrowsException<InvalidOperationException>(() => _repositorio.ActualizarPartido(dto));
    }

    [TestMethod]
    public void EliminarTodos_VaciaElRepositorio()
    {
        _repositorio.Agregar(new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A));
        _repositorio.Agregar(new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.B));

        _repositorio.EliminarTodos();

        Assert.AreEqual(0, _repositorio.ObtenerTodos().Count());
    }
    [TestMethod]
    public void ObtenerPorRangoFecha_FiltraYOrdenaCorrectamente()
    {
        // Partido 1: En rango y YA JUGADO (Debe retornar)
        var p1 = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A, 2, 1);
    
        // Partido 2: En rango pero NO JUGADO (Goles en null) -> No debe retornar
        var p2 = new Partido(fecha.AddHours(2), estadio, equipoLocal, equipoVisitante, Grupos.A); 

        // Partido 3: Fuera de rango (posterior) pero jugado -> No debe retornar
        var p3 = new Partido(fecha.AddDays(10), estadio, equipoLocal, equipoVisitante, Grupos.A, 1, 1);

        // Partido 4: En rango, jugado, pero con fecha anterior a p1 (para verificar el OrderBy)
        var p4 = new Partido(fecha.AddDays(-1), estadio, equipoLocal, equipoVisitante, Grupos.A, 0, 0);

        _repositorio.Agregar(p1);
        _repositorio.Agregar(p2);
        _repositorio.Agregar(p3);
        _repositorio.Agregar(p4);

        DateTime desde = fecha.AddDays(-2);
        DateTime hasta = fecha.AddDays(2);

        var resultado = _repositorio.ObtenerPorRangoFecha(desde, hasta).ToList();

        Assert.AreEqual(2, resultado.Count, "Debería retornar exactamente 2 partidos.");
        Assert.AreEqual(p4.Id, resultado[0].Id, "El primer partido debe ser el de fecha más antigua (p4).");
        Assert.AreEqual(p1.Id, resultado[1].Id, "El segundo partido debe ser p1.");
    }
}
