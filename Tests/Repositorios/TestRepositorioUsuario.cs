using Dominio;
using Repositorio;
using Repositorio.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace Tests.Repositorios;

[TestClass]
public class TestRepositorioUsuario
{
    private RepositorioUsuario _repositorio = null!;
    private SqlContext _context = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
        _repositorio = new RepositorioUsuario(_context);
    }

    [TestCleanup]
    public void Limpiar()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public void Agregar_Usuario_SeGuardaCorrectamente()
    {
        var usuario = new Usuario("Juan", "Pérez", "juan.perez@mail.com", new DateOnly(1990, 5, 20), "Abcdef1@2");

        _repositorio.Agregar(usuario);

        Assert.IsTrue(_repositorio.Existe("juan.perez@mail.com"));
        var usuarioObtenido = _repositorio.ObtenerPorEmail("juan.perez@mail.com");

        Assert.IsNotNull(usuarioObtenido);
        Assert.AreEqual("Juan", usuarioObtenido.Nombre);
        Assert.AreEqual("Pérez", usuarioObtenido.Apellido);
        Assert.AreEqual("juan.perez@mail.com", usuarioObtenido.Email);
    }

    [TestMethod]
    public void ObtenerPorEmail_CuandoExiste_RetornaElUsuario()
    {
        var usuario = new Usuario("Juan", "Pérez", "juan.perez@mail.com", new DateOnly(1990, 5, 20), "Abcdef1@2");
        _repositorio.Agregar(usuario);

        var resultado = _repositorio.ObtenerPorEmail("juan.perez@mail.com");

        Assert.IsNotNull(resultado);
        Assert.AreEqual("Juan", resultado.Nombre);
    }

    [TestMethod]
    public void ObtenerPorEmail_CuandoNoExiste_RetornaNull()
    {
        var resultado = _repositorio.ObtenerPorEmail("noexiste@mail.com");

        Assert.IsNull(resultado);
    }

    [TestMethod]
    public void ObtenerPorNombreDeUsuario_CuandoExiste_RetornaElUsuario()
    {
        var usuario = new Usuario("Juan", "Pérez", "juan.perez@mail.com", new DateOnly(1990, 5, 20), "Abcdef1@2");
        _repositorio.Agregar(usuario);

        var resultado = _repositorio.ObtenerPorNombreDeUsuario("Juan");

        Assert.IsNotNull(resultado);
        Assert.AreEqual("juan.perez@mail.com", resultado.Email);
    }

    [TestMethod]
    public void ObtenerPorNombreDeUsuario_CuandoNoExiste_RetornaNull()
    {
        var resultado = _repositorio.ObtenerPorNombreDeUsuario("No existe");

        Assert.IsNull(resultado);
    }

    [TestMethod]
    public void Existe_CuandoUsuarioEstaEnRepositorio_RetornaTrue()
    {
        var usuario = new Usuario("Juan", "Pérez", "juan.perez@mail.com", new DateOnly(1990, 5, 20), "Abcdef1@2");
        _repositorio.Agregar(usuario);

        var existe = _repositorio.Existe("juan.perez@mail.com");

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public void Existe_CuandoUsuarioNoEstaEnRepositorio_RetornaFalse()
    {
        var existe = _repositorio.Existe("noexiste@mail.com");

        Assert.IsFalse(existe);
    }

    [TestMethod]
    public void ObtenerTodos_CuandoHayUsuarios_RetornaTodos()
    {
        var usuario1 = new Usuario("Juan", "Pérez", "juan.perez@mail.com", new DateOnly(1990, 5, 20), "Abcdef1@2");
        var usuario2 = new Usuario("Ana", "Gómez", "ana.gomez@mail.com", new DateOnly(1992, 3, 15), "Abcdef1@2");

        _repositorio.Agregar(usuario1);
        _repositorio.Agregar(usuario2);

        var usuarios = _repositorio.ObtenerTodos().ToList();

        Assert.AreEqual(2, usuarios.Count);
        Assert.IsTrue(usuarios.Any(u => u.Email == "juan.perez@mail.com"));
        Assert.IsTrue(usuarios.Any(u => u.Email == "ana.gomez@mail.com"));
    }

    [TestMethod]
    public void Eliminar_UsuarioExistente_LoRemueveDelRepositorio()
    {
        var usuario = new Usuario("Juan", "Pérez", "juan.perez@mail.com", new DateOnly(1990, 5, 20), "Abcdef1@2");
        _repositorio.Agregar(usuario);

        _repositorio.Eliminar("juan.perez@mail.com");

        Assert.IsFalse(_repositorio.Existe("juan.perez@mail.com"));
        Assert.IsNull(_repositorio.ObtenerPorEmail("juan.perez@mail.com"));
    }

    [TestMethod]
    public void Agregar_UsuarioConEmailDuplicado_LanzaExcepcion()
    {
        var usuario1 = new Usuario("Juan", "Pérez", "juan.perez@mail.com", new DateOnly(1990, 5, 20), "Abcdef1@2");
        var usuario2 = new Usuario("Juan", "Gómez", "juan.perez@mail.com", new DateOnly(1991, 6, 10), "Abcdef1@2");

        _repositorio.Agregar(usuario1);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _repositorio.Agregar(usuario2));
    }

    [TestMethod]
    public void Eliminar_UsuarioInexistente_LanzaExcepcion()
    {
        Assert.ThrowsException<InvalidOperationException>(() =>
            _repositorio.Eliminar("noexiste@mail.com"));
    }

    [TestMethod]
    public void ObtenerPorEmail_IgnoraMayusculas()
    {
        var usuario = new Usuario("Juan", "Pérez", "juan.perez@mail.com", new DateOnly(1990, 5, 20), "Abcdef1@2");
        _repositorio.Agregar(usuario);

        var resultado = _repositorio.ObtenerPorEmail("JUAN.PEREZ@MAIL.COM");

        Assert.IsNotNull(resultado);
        Assert.AreEqual("juan.perez@mail.com", resultado.Email);
    }

    [TestMethod]
    public void ObtenerPorNombreDeUsuario_IgnoraMayusculas()
    {
        var usuario = new Usuario("Juan", "Pérez", "juan.perez@mail.com", new DateOnly(1990, 5, 20), "Abcdef1@2");
        _repositorio.Agregar(usuario);

        var resultado = _repositorio.ObtenerPorNombreDeUsuario("JUAN");

        Assert.IsNotNull(resultado);
        Assert.AreEqual("Juan", resultado.Nombre);
    }

    [TestMethod]
    public void Agregar_UsuarioNull_LanzaArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _repositorio.Agregar(null!));
    }

    [TestMethod]
    public void ObtenerPorEmail_EmailVacio_LanzaArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() => _repositorio.ObtenerPorEmail(""));
    }

    [TestMethod]
    public void ObtenerPorNombreDeUsuario_NombreVacio_LanzaArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() => _repositorio.ObtenerPorNombreDeUsuario("   "));
    }

    [TestMethod]
    public void Actualizar_UsuarioExistente_ReemplazaSusDatos()
    {
        var usuario = new Usuario("Juan", "Pérez", "juan.perez@mail.com", new DateOnly(2000, 1, 1), "Abcdef1@2");
        _repositorio.Agregar(usuario);

        var actualizado = new Usuario("Juan Carlos", "Pérez", "juan.perez@mail.com", new DateOnly(2000, 1, 1), "Abcdef1@2");
        _repositorio.Actualizar("juan.perez@mail.com", actualizado);

        Assert.AreEqual("Juan Carlos", _repositorio.ObtenerPorEmail("juan.perez@mail.com")!.Nombre);
    }

    [TestMethod]
    public void Actualizar_PermiteCambiarEmail()
    {
        var usuario = new Usuario("Juan", "Pérez", "juan.perez@mail.com", new DateOnly(2000, 1, 1), "Abcdef1@2");
        _repositorio.Agregar(usuario);

        var actualizado = new Usuario("Juan", "Pérez", "nuevo@mail.com", new DateOnly(2000, 1, 1), "Abcdef1@2");
        _repositorio.Actualizar("juan.perez@mail.com", actualizado);

        Assert.IsFalse(_repositorio.Existe("juan.perez@mail.com"));
        Assert.IsTrue(_repositorio.Existe("nuevo@mail.com"));
    }

    [TestMethod]
    public void Actualizar_EmailActualVacio_LanzaArgumentException()
    {
        var actualizado = new Usuario("Juan", "Pérez", "juan@mail.com", new DateOnly(2000, 1, 1), "Abcdef1@2");
        Assert.ThrowsException<ArgumentException>(() => _repositorio.Actualizar("", actualizado));
    }

    [TestMethod]
    public void Actualizar_UsuarioNull_LanzaArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() =>
            _repositorio.Actualizar("juan.perez@mail.com", null!));
    }

    [TestMethod]
    public void Actualizar_UsuarioInexistente_LanzaExcepcion()
    {
        var actualizado = new Usuario("Juan", "Pérez", "juan.perez@mail.com", new DateOnly(2000, 1, 1), "Abcdef1@2");
        Assert.ThrowsException<InvalidOperationException>(() =>
            _repositorio.Actualizar("noexiste@mail.com", actualizado));
    }

    [TestMethod]
    public void Actualizar_CambioDeEmailAUnoExistente_LanzaExcepcion()
    {
        _repositorio.Agregar(new Usuario("Juan", "Pérez", "juan@mail.com", new DateOnly(2000, 1, 1), "Abcdef1@2"));
        _repositorio.Agregar(new Usuario("Ana", "Gómez", "ana@mail.com", new DateOnly(2001, 1, 1), "Abcdef1@2"));

        var actualizado = new Usuario("Juan", "Pérez", "ana@mail.com", new DateOnly(2000, 1, 1), "Abcdef1@2");
        Assert.ThrowsException<InvalidOperationException>(() =>
            _repositorio.Actualizar("juan@mail.com", actualizado));
    }
}
