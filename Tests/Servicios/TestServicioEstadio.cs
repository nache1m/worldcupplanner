using Microsoft.EntityFrameworkCore;
using Repositorio.DataAccess;

namespace Tests.Servicios;

using Dominio;
using Dtos;
using Repositorio;
using Servicio;


[TestClass]
public class TestServicioEstadio
{
    private RepositorioEstadio _repositorio = null!;
    private ServicioEstadio _servicio = null!;
    private SqlContext _context = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
        
        _repositorio = new RepositorioEstadio(_context);
        _servicio = new ServicioEstadio(_repositorio);
    }

    [TestMethod]
    public void RegistrarEstadio_AgregaEstadioCorrectamente()
    {
        var estadioDto = new EstadioDto("Estadio Nacional", "Montevideo", 60000);

        _servicio.RegistrarEstadio(estadioDto);

        var estadioObtenido = _servicio.ObtenerEstadioPorNombre("Estadio Nacional");

        Assert.IsNotNull(estadioObtenido);
        Assert.AreEqual("Estadio Nacional", estadioObtenido.Nombre);
        Assert.AreEqual("Montevideo", estadioObtenido.Ciudad);
        Assert.AreEqual(60000, estadioObtenido.Capacidad);
    }

    [TestMethod]
    public void ObtenerEstadioPorNombre_CuandoExiste_RetornaEstadio()
    {
        var estadioDto = new EstadioDto("Monumental", "Buenos Aires", 84000);
        _servicio.RegistrarEstadio(estadioDto);

        var resultado = _servicio.ObtenerEstadioPorNombre("Monumental");

        Assert.IsNotNull(resultado);
        Assert.AreEqual("Monumental", resultado.Nombre);
        Assert.AreEqual("Buenos Aires", resultado.Ciudad);
        Assert.AreEqual(84000, resultado.Capacidad);
    }

    [TestMethod]
    public void ObtenerEstadioPorNombre_CuandoNoExiste_RetornaNull()
    {
        var resultado = _servicio.ObtenerEstadioPorNombre("Estadio Inexistente");

        Assert.IsNull(resultado);
    }

    [TestMethod]
    public void ObtenerEstadioPorNombre_IgnoraMayusculasYMinusculas()
    {
        var estadioDto = new EstadioDto("Camp Nou", "Barcelona", 99000);
        _servicio.RegistrarEstadio(estadioDto);

        var resultado = _servicio.ObtenerEstadioPorNombre("camp nou");

        Assert.IsNotNull(resultado);
        Assert.AreEqual("Camp Nou", resultado.Nombre);
    }

    [TestMethod]
    public void ObtenerEstadios_RetornaTodosLosEstadiosRegistrados()
    {
        _servicio.RegistrarEstadio(new EstadioDto("Wembley", "Londres", 90000));
        _servicio.RegistrarEstadio(new EstadioDto("Maracaná", "Rio de Janeiro", 78000));

        var estadios = _servicio.ObtenerEstadios().ToList();

        Assert.AreEqual(2, estadios.Count);
        Assert.IsTrue(estadios.Any(e => e.Nombre == "Wembley"));
        Assert.IsTrue(estadios.Any(e => e.Nombre == "Maracaná"));
    }

    [TestMethod]
    public void EliminarEstadio_CuandoExiste_RemueveEstadio()
    {
        _servicio.RegistrarEstadio(new EstadioDto("Lusail", "Lusail", 88000));

        _servicio.EliminarEstadio("Lusail");

        var resultado = _servicio.ObtenerEstadioPorNombre("Lusail");

        Assert.IsNull(resultado);
    }

    [TestMethod]
    public void RegistrarEstadio_CuandoEstadioEsNull_LanzaExcepcion()
    {
        Assert.ThrowsException<ArgumentNullException>(() =>
            _servicio.RegistrarEstadio(null!));
    }

    [TestMethod]
    public void RegistrarEstadio_CuandoNombreYaExiste_LanzaExcepcion()
    {
        _servicio.RegistrarEstadio(new EstadioDto("Azteca", "Ciudad de México", 87000));

        Assert.ThrowsException<InvalidOperationException>(() =>
            _servicio.RegistrarEstadio(new EstadioDto("Azteca", "Ciudad de México", 87000)));
    }

    [TestMethod]
    public void EliminarEstadio_CuandoNoExiste_LanzaExcepcion()
    {
        Assert.ThrowsException<InvalidOperationException>(() =>
            _servicio.EliminarEstadio("Estadio Fantasma"));
    }

    [TestMethod]
    public void ObtenerEstadioPorNombre_CuandoNombreEsVacio_LanzaExcepcion()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            _servicio.ObtenerEstadioPorNombre(""));
    }
}