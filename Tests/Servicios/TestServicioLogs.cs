using Dominio;
using Microsoft.EntityFrameworkCore;
using Repositorio;
using Repositorio.DataAccess;
using Servicio;
using Servicio.Interfaces;

namespace Tests.Servicios;

[TestClass]
public class TestServicioLogs
{
    private RepositorioLogs _repositorio = null!;
    private IServicioLogs _servicio = null!;

    private SqlContext _context = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var options = new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
        _repositorio = new RepositorioLogs(_context);
        _servicio = new ServicioLogs(_repositorio);
    }

    [TestMethod]
    public void RegistrarAccion_CuandoUsuarioEsNulo_UsaSystemComoUsuario()
    {
        _servicio.RegistrarAccion("Accion1", "Detalles1", null);

        var logs = _servicio.ObtenerLogs().ToList();
        Assert.AreEqual(1, logs.Count);
        Assert.AreEqual("system", logs[0].Usuario);
        Assert.AreEqual("Accion1", logs[0].Accion);
        Assert.AreEqual("Detalles1", logs[0].Detalles);
    }

    [TestMethod]
    public void RegistrarAccion_CuandoUsuarioNoEsNulo_UsaEmailDelUsuario()
    {
        var usuario = new Usuario("Juan", "Perez", "juan.perez@example.com", DateOnly.MaxValue, "Password1!", Roles.Editor);

        _servicio.RegistrarAccion("Accion2", "Detalles2", usuario);

        var logs = _servicio.ObtenerLogs().ToList();
        Assert.AreEqual(1, logs.Count);
        Assert.AreEqual("juan.perez@example.com", logs[0].Usuario);
    }

    [TestMethod]
    public void ObtenerLogs_RetornaTodosLosLogsRegistrados()
    {
        _servicio.RegistrarAccion("A1", "D1", null);
        _servicio.RegistrarAccion("A2", "D2", new Usuario("Ana", "G", "ana@g.com", DateOnly.MaxValue, "Password1!", Roles.Editor));

        var todos = _servicio.ObtenerLogs().ToList();
        Assert.AreEqual(2, todos.Count);
        Assert.AreEqual("A1", todos[0].Accion);
        Assert.AreEqual("A2", todos[1].Accion);
    }

    [TestMethod]
    public void RegistrarAccion_GuardaAccionYDetallesCorrectamente()
    {
        _servicio.RegistrarAccion("Prueba", "Detalle prueba", null);

        var l = _servicio.ObtenerLogs().First();
        Assert.AreEqual("Prueba", l.Accion);
        Assert.AreEqual("Detalle prueba", l.Detalles);
    }
}
