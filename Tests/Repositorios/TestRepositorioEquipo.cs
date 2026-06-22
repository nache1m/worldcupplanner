using Dominio;
using Microsoft.EntityFrameworkCore;
using Repositorio;
using Repositorio.DataAccess;

namespace Tests.Repositorios;

[TestClass]
public class TestRepositorioEquipo
{
    private RepositorioEquipo _repositorio = null!;
    private SqlContext _context = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
        _repositorio = new RepositorioEquipo(_context);
    }

    [TestMethod]
    public void Agregar_Equipo_SeGuardaCorrectamente()
    {
        var equipo = new Equipo("Argentina", Confederacion.CONMEBOL, 1500);

        _repositorio.Agregar(equipo);

        Assert.IsTrue(_repositorio.Existe("Argentina"));
        var equipoObtenido = _repositorio.Obtener("Argentina");

        Assert.IsNotNull(equipoObtenido);
        Assert.AreEqual("Argentina", equipoObtenido.Nombre);
        Assert.AreEqual(Confederacion.CONMEBOL, equipoObtenido.Confederacion);
        Assert.AreEqual(1500, equipoObtenido.RankingFifa);
    }

    [TestMethod]
    public void Obtener_CuandoExiste_RetornaElEquipo()
    {
        var equipo = new Equipo("Brasil", Confederacion.CONMEBOL, 1400);
        _repositorio.Agregar(equipo);

        var resultado = _repositorio.Obtener("Brasil");

        Assert.IsNotNull(resultado);
        Assert.AreEqual("Brasil", resultado.Nombre);
    }

    [TestMethod]
    public void Obtener_CuandoNoExiste_RetornaNull()
    {
        var resultado = _repositorio.Obtener("No existe");

        Assert.IsNull(resultado);
    }

    [TestMethod]
    public void ObtenerPorConfederacion_CuandoHayEquipos_RetornaSoloLosDeEsaConfederacion()
    {
        var equipo1 = new Equipo("Argentina", Confederacion.CONMEBOL, 1500);
        var equipo2 = new Equipo("Brasil", Confederacion.CONMEBOL, 1400);
        var equipo3 = new Equipo("Francia", Confederacion.UEFA, 1600);

        _repositorio.Agregar(equipo1);
        _repositorio.Agregar(equipo2);
        _repositorio.Agregar(equipo3);

        var equipos = _repositorio.ObtenerPorConfederacion(Confederacion.CONMEBOL).ToList();

        Assert.AreEqual(2, equipos.Count);
        Assert.IsTrue(equipos.Any(e => e.Nombre == "Argentina"));
        Assert.IsTrue(equipos.Any(e => e.Nombre == "Brasil"));
        Assert.IsFalse(equipos.Any(e => e.Nombre == "Francia"));
    }

    [TestMethod]
    public void Existe_CuandoEquipoEstaEnRepositorio_RetornaTrue()
    {
        var equipo = new Equipo("Argentina", Confederacion.CONMEBOL, 1500);
        _repositorio.Agregar(equipo);

        var existe = _repositorio.Existe("Argentina");

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public void Existe_CuandoEquipoNoEstaEnRepositorio_RetornaFalse()
    {
        var existe = _repositorio.Existe("No existe");

        Assert.IsFalse(existe);
    }

    [TestMethod]
    public void ObtenerTodos_CuandoHayEquipos_RetornaTodos()
    {
        var equipo1 = new Equipo("Argentina", Confederacion.CONMEBOL, 1500);
        var equipo2 = new Equipo("Francia", Confederacion.UEFA, 1600);

        _repositorio.Agregar(equipo1);
        _repositorio.Agregar(equipo2);

        var equipos = _repositorio.ObtenerTodos().ToList();

        Assert.AreEqual(2, equipos.Count);
        Assert.IsTrue(equipos.Any(e => e.Nombre == "Argentina"));
        Assert.IsTrue(equipos.Any(e => e.Nombre == "Francia"));
    }

    [TestMethod]
    public void Eliminar_EquipoExistente_LoRemueveDelRepositorio()
    {
        var equipo = new Equipo("Argentina", Confederacion.CONMEBOL, 1500);
        _repositorio.Agregar(equipo);

        _repositorio.Eliminar("Argentina");

        Assert.IsFalse(_repositorio.Existe("Argentina"));
        Assert.IsNull(_repositorio.Obtener("Argentina"));
    }

    [TestMethod]
    public void Actualizar_EquipoExistente_ReemplazaSusDatos()
    {
        var equipo = new Equipo("Argentina", Confederacion.CONMEBOL, 1500);
        var equipoActualizado = new Equipo("Argentina", Confederacion.UEFA, 1600);
        _repositorio.Agregar(equipo);

        _repositorio.Actualizar("Argentina", equipoActualizado);

        var resultado = _repositorio.Obtener("Argentina");
        Assert.IsNotNull(resultado);
        Assert.AreEqual(Confederacion.UEFA, resultado.Confederacion);
        Assert.AreEqual(1600, resultado.RankingFifa);
    }

    [TestMethod]
    public void Actualizar_EquipoExistente_ActualizaElRankingInicial()
    {
        var equipo = new Equipo("Argentina", Confederacion.CONMEBOL, 1500);
        var equipoActualizado = new Equipo("Argentina", Confederacion.CONMEBOL, 1600);
        _repositorio.Agregar(equipo);

        _repositorio.Actualizar("Argentina", equipoActualizado);

        var resultado = _repositorio.Obtener("Argentina");
        Assert.IsNotNull(resultado);
        Assert.AreEqual(1600, resultado.RankingFifaInicial);
    }

    [TestMethod]
    public void Actualizar_EquipoExistente_PermiteCambiarNombre()
    {
        var equipo = new Equipo("Argentina", Confederacion.CONMEBOL, 1500);
        var equipoActualizado = new Equipo("Uruguay", Confederacion.CONMEBOL, 1450);
        _repositorio.Agregar(equipo);

        _repositorio.Actualizar("Argentina", equipoActualizado);

        Assert.IsFalse(_repositorio.Existe("Argentina"));
        Assert.IsTrue(_repositorio.Existe("Uruguay"));
    }

    [TestMethod]
    public void Actualizar_EquipoInexistente_LanzaExcepcion()
    {
        var equipoActualizado = new Equipo("Uruguay", Confederacion.CONMEBOL, 1450);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _repositorio.Actualizar("Argentina", equipoActualizado));
    }

    [TestMethod]
    public void Actualizar_EquipoConNombreDuplicado_LanzaExcepcion()
    {
        var equipo1 = new Equipo("Argentina", Confederacion.CONMEBOL, 1500);
        var equipo2 = new Equipo("Brasil", Confederacion.CONMEBOL, 1400);
        var equipoActualizado = new Equipo("Brasil", Confederacion.CONMEBOL, 1450);
        _repositorio.Agregar(equipo1);
        _repositorio.Agregar(equipo2);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _repositorio.Actualizar("Argentina", equipoActualizado));
    }

    [TestMethod]
    public void Agregar_EquipoConNombreDuplicado_LanzaExcepcion()
    {
        var equipo1 = new Equipo("Argentina", Confederacion.CONMEBOL, 1500);
        var equipo2 = new Equipo("Argentina", Confederacion.UEFA, 1600);

        _repositorio.Agregar(equipo1);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _repositorio.Agregar(equipo2));
    }

    [TestMethod]
    public void Eliminar_EquipoInexistente_LanzaExcepcion()
    {
        Assert.ThrowsException<InvalidOperationException>(() =>
            _repositorio.Eliminar("No existe"));
    }

    [TestMethod]
    public void Obtener_IgnoraMayusculas()
    {
        var equipo = new Equipo("Argentina", Confederacion.CONMEBOL, 1500);
        _repositorio.Agregar(equipo);

        var resultado = _repositorio.Obtener("ARGENTINA");

        Assert.IsNotNull(resultado);
        Assert.AreEqual("Argentina", resultado.Nombre);
    }

    [TestMethod]
    public void Agregar_EquipoNull_LanzaArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _repositorio.Agregar(null!));
    }

    [TestMethod]
    public void Obtener_NombreVacio_LanzaArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() => _repositorio.Obtener("   "));
    }

    [TestMethod]
    public void Actualizar_EquipoNull_LanzaArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _repositorio.Actualizar("Argentina", null!));
    }
}
