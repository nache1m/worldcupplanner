using Dominio;
using Microsoft.EntityFrameworkCore;
using Repositorio;
using Repositorio.DataAccess;

namespace Tests.Repositorios;

[TestClass]
public class TestRepositorioLogs
{
    private RepositorioLogs _repositorio = null!;
    private SqlContext _context = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var options = new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
        _repositorio = new RepositorioLogs(_context);
    }

    [TestCleanup]
    public void Limpiar()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public void Registrar_Nulo_LanzaArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _repositorio.Registrar(null));
    }

    [TestMethod]
    public void Registrar_AgregaEntrada_Y_ObtenerTodosRetornaEntradas()
    {
        var log1 = new Log("Acc1", "Det1", "u1");
        var log2 = new Log("Acc2", "Det2", "u2");

        _repositorio.Registrar(log1);
        _repositorio.Registrar(log2);

        var todos = _repositorio.ObtenerTodos().ToList();
        Assert.AreEqual(2, todos.Count);
        Assert.AreEqual("Acc1", todos[0].Accion);
        Assert.AreEqual("Acc2", todos[1].Accion);
    }

    [TestMethod]
    public void ObtenerTodos_RetornaCopia_NoReferencia()
    {
        var log = new Log("A", "D", "U");
        _repositorio.Registrar(log);

        var lista = _repositorio.ObtenerTodos().ToList();
        lista.Clear();

        var lista2 = _repositorio.ObtenerTodos().ToList();
        Assert.AreEqual(1, lista2.Count);
    }

    [TestMethod]
    public void Registrar_ConAccionNull_LanzaExcepcion()
    {
        var log = new Log(null, "Det", "User");
        Assert.ThrowsException<ArgumentException>(() => _repositorio.Registrar(log), "Accion no puede ser nulo");
    }
    
    [TestMethod]
    public void Registrar_ConDetallesNull_LanzaExcepcion()
    {
        var log = new Log("Accion", null, "User");
        Assert.ThrowsException<ArgumentException>(() => _repositorio.Registrar(log), "Detalles no puede ser nulo");
    }
    
    [TestMethod]
    public void Registrar_ConUsuarioNull_LanzaExcepcion()
    {
        var log = new Log("Accion", "Detalles", null);
        Assert.ThrowsException<ArgumentException>(() => _repositorio.Registrar(log), "Usuario no puede ser nulo");
    }
    
    [TestMethod]
    public void Registrar_ConAccionVacia_LanzaExcepcion()
    {
        var log = new Log("", "Detalles", "User");
        Assert.ThrowsException<ArgumentException>(() => _repositorio.Registrar(log), "Accion no puede estar vacio");
    }
    
    [TestMethod]
    public void Registrar_ConUsuarioVacio_LanzaExcepcion()
    {
        var log = new Log("Accion", "Detalles", "");
        Assert.ThrowsException<ArgumentException>(() => _repositorio.Registrar(log), "Usuario no puede estar vacio");
    }
    
    [TestMethod]
    public void Registrar_ConDetallesVacia_LanzaExcepcion()
    {
        var log = new Log("Accion", "", "User");
        Assert.ThrowsException<ArgumentException>(() => _repositorio.Registrar(log), "Detalles no puede estar vacio");
    }
    
    [TestMethod]
        public void ObtenerPorRangoFecha_ConLogsDentroYFueraDelRango_RetornaSoloLosDelRango()
        {
            var fechaBase = new DateTime(2025, 10, 15, 12, 0, 0, DateTimeKind.Utc);
            
            var logAntes = new Log("A1", "D1", "U1") { Id = 1, Timestamp = fechaBase.AddDays(-5).ToString("o") };
            var logBordeInferior = new Log("A2", "D2", "U2") { Id = 2, Timestamp = fechaBase.ToString("o") };
            var logMedio = new Log("A3", "D3", "U3") { Id = 3, Timestamp = fechaBase.AddDays(2).ToString("o") };
            var logDespues = new Log("A4", "D4", "U4") { Id = 4, Timestamp = fechaBase.AddDays(10).ToString("o") };

            _context.logs.AddRange(logAntes, logBordeInferior, logMedio, logDespues);
            _context.SaveChanges();

            DateTime desde = fechaBase;
            DateTime hasta = fechaBase.AddDays(5);

            var resultado = _repositorio.ObtenerPorRangoFecha(desde, hasta).ToList();

            Assert.AreEqual(2, resultado.Count, "Debería retornar exactamente 2 logs.");
            Assert.IsTrue(resultado.Any(l => l.Id == 2), "Debería incluir el log del límite inferior.");
            Assert.IsTrue(resultado.Any(l => l.Id == 3), "Debería incluir el log dentro del rango.");
            Assert.IsFalse(resultado.Any(l => l.Id == 1), "No debería incluir logs anteriores al rango.");
            Assert.IsFalse(resultado.Any(l => l.Id == 4), "No debería incluir logs posteriores al rango.");
        }

        [TestMethod]
        public void ObtenerPorRangoFecha_SinLogsEnElRango_RetornaListaVacia()
        {
            var fechaBase = new DateTime(2025, 10, 15, 12, 0, 0, DateTimeKind.Utc);
            
            var logFueraRango = new Log("A1", "D1", "U1") { Id = 1, Timestamp = fechaBase.ToString("o") };
            
            _context.logs.Add(logFueraRango);
            _context.SaveChanges();

            DateTime desde = fechaBase.AddMonths(1);
            DateTime hasta = fechaBase.AddMonths(1).AddDays(5);

            var resultado = _repositorio.ObtenerPorRangoFecha(desde, hasta).ToList();

            Assert.IsNotNull(resultado);
            Assert.AreEqual(0, resultado.Count, "La lista debe estar vacía si no hay coincidencias.");
        }
}
