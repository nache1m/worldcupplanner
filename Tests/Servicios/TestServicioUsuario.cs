using Dominio;
using Dtos;
using Repositorio;
using Repositorio.DataAccess;
using Servicio;
using Servicio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Tests.Servicios;

[TestClass]
public class TestServicioUsuario
{
    private const string Email = "juan.perez@example.com";
    private const string Password = "Password1!";

    private static UsuarioDto JuanPerez() =>
        new("Juan", "Perez", Email, new DateOnly(2000, 1, 1), Password, Roles.Editor);

    private RepositorioUsuario _repositorio = null!;
    private SqlContext _context = null!;
    private RepositorioLogs _repoLogs = null!;
    private IServicioLogs _servicioLogs = null!;
    private ServicioUsuario _servicio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
        _repositorio = new RepositorioUsuario(_context);
        _repoLogs = new RepositorioLogs(_context);
        _servicioLogs = new ServicioLogs(_repoLogs);
        _servicio = new ServicioUsuario(_repositorio, _servicioLogs);
    }

    [TestCleanup]
    public void Limpiar()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public void RegistrarUsuario_AgregaUsuarioCorrectamente()
    {
        _servicio.RegistrarUsuario(JuanPerez());

        var encontrado = _servicio.ObtenerUsuarioPorEmail(Email);
        Assert.IsNotNull(encontrado);
        Assert.AreEqual("Juan", encontrado!.Nombre);
    }

    [TestMethod]
    public void RegistrarUsuario_RegistraLog()
    {
        _servicio.RegistrarUsuario(JuanPerez());

        Assert.IsTrue(_servicioLogs.ObtenerLogs().Any(l => l.Accion == "RegistrarUsuario"));
    }

    [TestMethod]
    public void RegistrarUsuario_CuandoEmailRepetido_LanzaExcepcion()
    {
        _servicio.RegistrarUsuario(JuanPerez());

        Assert.ThrowsException<InvalidOperationException>(() => _servicio.RegistrarUsuario(JuanPerez()));
    }

    [TestMethod]
    public void IniciarSesion_CredencialesCorrectas_RetornaUsuarioYGuardaSesion()
    {
        _servicio.RegistrarUsuario(JuanPerez());

        var usuario = _servicio.IniciarSesion(Email, Password);

        Assert.IsNotNull(usuario);
        Assert.AreEqual(Email, usuario.Email);

        var logeado = _servicio.ObtenerUsuarioLogeado();
        Assert.IsNotNull(logeado);
        Assert.AreEqual(usuario.Email, logeado!.Email);
    }

    [TestMethod]
    public void IniciarSesion_EmailInexistente_LanzaInvalidOperationException()
    {
        Assert.ThrowsException<InvalidOperationException>(() =>
            _servicio.IniciarSesion("noexiste@example.com", Password));
    }

    [TestMethod]
    public void IniciarSesion_ContrasenaIncorrecta_LanzaInvalidOperationException()
    {
        _servicio.RegistrarUsuario(JuanPerez());

        Assert.ThrowsException<InvalidOperationException>(() => _servicio.IniciarSesion(Email, "WrongPass1!"));
    }

    [TestMethod]
    public void CerrarSesion_LimpiaUsuarioLogeado()
    {
        _servicio.RegistrarUsuario(JuanPerez());
        _servicio.IniciarSesion(Email, Password);

        _servicio.CerrarSesion();
        Assert.IsNull(_servicio.ObtenerUsuarioLogeado());
    }

    [TestMethod]
    public void ObtenerUsuarios_DevuelveTodos()
    {
        _servicio.RegistrarUsuario(JuanPerez());

        var usuarios = _servicio.ObtenerUsuarios().ToList();
        Assert.AreEqual(1, usuarios.Count);
        Assert.IsTrue(usuarios.Any(u => u.Email == Email));
    }

    [TestMethod]
    public void ObtenerUsuarioPorEmail_CuandoNoExiste_RetornaNull()
    {
        Assert.IsNull(_servicio.ObtenerUsuarioPorEmail("noexiste@example.com"));
    }

    [TestMethod]
    public void ActualizarUsuario_ActualizaCamposYRegistraLog()
    {
        _servicio.RegistrarUsuario(JuanPerez());

        var actualizado =
            new UsuarioDto("Juan Carlos", "Perez", Email, new DateOnly(2001, 1, 1), Password, Roles.Editor);
        _servicio.ActualizarUsuario(Email, actualizado);

        Assert.AreEqual("Juan Carlos", _servicio.ObtenerUsuarioPorEmail(Email)!.Nombre);
        Assert.IsTrue(_servicioLogs.ObtenerLogs().Any(l => l.Accion == "ActualizarUsuario"));
    }

    [TestMethod]
    public void ActualizarUsuario_SinContrasena_ConservaLaActual()
    {
        _servicio.RegistrarUsuario(JuanPerez());

        _servicio.ActualizarUsuario(Email, new UsuarioDto("Juan Carlos", "Perez", Email, new DateOnly(2001, 1, 1), "", Roles.Periodista));

        var usuario = _servicio.IniciarSesion(Email, Password);
        Assert.AreEqual("Juan Carlos", usuario.Nombre);
        Assert.AreEqual(Roles.Periodista, usuario.Roles);
    }

    [TestMethod]
    public void ActualizarUsuario_ConContrasenaNueva_LaCambia()
    {
        _servicio.RegistrarUsuario(JuanPerez());

        _servicio.ActualizarUsuario(Email, new UsuarioDto("Juan", "Perez", Email, new DateOnly(2000, 1, 1), "NuevoPass1!", Roles.Editor));

        Assert.IsNotNull(_servicio.IniciarSesion(Email, "NuevoPass1!"));
        Assert.ThrowsException<InvalidOperationException>(() => _servicio.IniciarSesion(Email, Password));
    }

    [TestMethod]
    public void ActualizarUsuario_ConDtoNull_LanzaArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() =>
            _servicio.ActualizarUsuario(Email, null!));
    }

    [TestMethod]
    public void ActualizarContrasenaUsuario_CambiaLaContrasenaYRegistraLog()
    {
        _servicio.RegistrarUsuario(JuanPerez());

        _servicio.ActualizarContrasenaUsuario(Email, "NuevoPass1!");

        var usuario = _servicio.IniciarSesion(Email, "NuevoPass1!");
        Assert.IsNotNull(usuario);
        Assert.IsTrue(_servicioLogs.ObtenerLogs().Any(l => l.Accion == "ActualizarContrasenaUsuario"));
    }

    [TestMethod]
    public void ActualizarContrasenaUsuario_CuandoNoExiste_LanzaExcepcion()
    {
        Assert.ThrowsException<InvalidOperationException>(() =>
            _servicio.ActualizarContrasenaUsuario("noexiste@example.com", "NuevoPass1!"));
    }

    [TestMethod]
    public void EliminarUsuario_RemueveUsuario_YSiNoExiste_LanzaExcepcion()
    {
        _servicio.RegistrarUsuario(JuanPerez());

        _servicio.EliminarUsuario(Email);
        Assert.IsNull(_servicio.ObtenerUsuarioPorEmail(Email));

        Assert.ThrowsException<InvalidOperationException>(() => _servicio.EliminarUsuario("noexiste@example.com"));
    }

    [TestMethod]
    public void EliminarUsuario_RegistraLog()
    {
        _servicio.RegistrarUsuario(JuanPerez());

        _servicio.EliminarUsuario(Email);

        Assert.IsTrue(_servicioLogs.ObtenerLogs().Any(l => l.Accion == "EliminarUsuario"));
    }
}
