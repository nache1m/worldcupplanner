using Dominio;
using Microsoft.EntityFrameworkCore;
using Repositorio;
using Repositorio.DataAccess;

namespace Tests.Repositorios;

[TestClass]
public class TestRepositorioEstadio
{
    private RepositorioEstadio _repositorio = null!;
    private SqlContext _context = null!;
    
    [TestInitialize]
    public void Inicializar()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        _context = new SqlContext(options);
        _repositorio = new RepositorioEstadio(_context);
    }

    [TestMethod]
    public void Agregar_Estadio_SeGuardaCorrectamente()
    {
        var estadio = new Estadio("Estadio Centenario", "Montevideo", 60000);

        _repositorio.Agregar(estadio);

        Assert.IsTrue(_repositorio.Existe("Estadio Centenario"));
        var estadioObtenido = _repositorio.Obtener("Estadio Centenario");

        Assert.IsNotNull(estadioObtenido);
        Assert.AreEqual("Estadio Centenario", estadioObtenido.Nombre);
        Assert.AreEqual("Montevideo", estadioObtenido.Ciudad);
        Assert.AreEqual(60000, estadioObtenido.Capacidad);
    }

    [TestMethod]
    public void ObtenerPorNombre_CuandoExiste_RetornaElEstadio()
    {
        var estadio = new Estadio("Gran Parque Central", "Montevideo", 34000);
        _repositorio.Agregar(estadio);

        var resultado = _repositorio.Obtener("Gran Parque Central");

        Assert.IsNotNull(resultado);
        Assert.AreEqual("Gran Parque Central", resultado.Nombre);
    }

    [TestMethod]
    public void ObtenerPorNombre_CuandoNoExiste_RetornaNull()
    {
        var resultado = _repositorio.Obtener("No existe");

        Assert.IsNull(resultado);
    }

    [TestMethod]
    public void Existe_CuandoEstadioEstaEnRepositorio_RetornaTrue()
    {
        var estadio = new Estadio("Campeon del Siglo", "Montevideo", 40000);
        _repositorio.Agregar(estadio);

        var existe = _repositorio.Existe("Campeon del Siglo");

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public void Existe_CuandoEstadioNoEstaEnRepositorio_RetornaFalse()
    {
        var existe = _repositorio.Existe("No existe");

        Assert.IsFalse(existe);
    }

    [TestMethod]
    public void ObtenerTodos_CuandoHayEstadios_RetornaTodos()
    {
        var estadio1 = new Estadio("Estadio Centenario", "Montevideo", 60000);
        var estadio2 = new Estadio("Gran Parque Central", "Montevideo", 34000);

        _repositorio.Agregar(estadio1);
        _repositorio.Agregar(estadio2);

        var estadios = _repositorio.ObtenerTodos().ToList();

        Assert.AreEqual(2, estadios.Count);
        Assert.IsTrue(estadios.Any(e => e.Nombre == "Estadio Centenario"));
        Assert.IsTrue(estadios.Any(e => e.Nombre == "Gran Parque Central"));
    }

    [TestMethod]
    public void Eliminar_EstadioExistente_LoRemueveDelRepositorio()
    {
        var estadio = new Estadio("Estadio Centenario", "Montevideo", 60000);
        _repositorio.Agregar(estadio);

        _repositorio.Eliminar("Estadio Centenario");

        Assert.IsFalse(_repositorio.Existe("Estadio Centenario"));
        Assert.IsNull(_repositorio.Obtener("Estadio Centenario"));
    }

    [TestMethod]
    public void Agregar_EstadioConNombreDuplicado_LanzaExcepcion()
    {
        var estadio1 = new Estadio("Estadio Centenario", "Montevideo", 60000);
        var estadio2 = new Estadio("Estadio Centenario", "Canelones", 25000);

        _repositorio.Agregar(estadio1);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _repositorio.Agregar(estadio2));
    }

    [TestMethod]
    public void Eliminar_EstadioInexistente_LanzaExcepcion()
    {
        Assert.ThrowsException<InvalidOperationException>(() =>
            _repositorio.Eliminar("No existe"));
    }

    [TestMethod]
    public void ObtenerPorNombre_IgnoraMayusculas()
    {
        var estadio = new Estadio("Estadio Centenario", "Montevideo", 60000);
        _repositorio.Agregar(estadio);

        var resultado = _repositorio.Obtener("ESTADIO CENTENARIO");

        Assert.IsNotNull(resultado);
        Assert.AreEqual("Estadio Centenario", resultado.Nombre);
    }
}
