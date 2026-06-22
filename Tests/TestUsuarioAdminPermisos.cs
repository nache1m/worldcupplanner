namespace Tests;
using Dominio;

[TestClass]
public class TestUsuarioAdminPermisos
{
    private Usuario usuarioAdmin = new Usuario("Juan","Pérez","juan.perez@mail.com", new DateOnly(1990, 5, 20), "Abcdef1@2", Roles.Administrador);
    
    [TestMethod]
    public void Usuario_ConRolAdministrador_PuedeGestionarUsuarios()
    {
        Assert.IsTrue(usuarioAdmin.PuedeGestionarUsuarios());
    }

    [TestMethod]
    public void Usuario_ConRolAdministrador_PuedeGestionarEquipos()
    {
        Assert.IsTrue(usuarioAdmin.PuedeGestionarEquipos());
    }

    [TestMethod]
    public void Usuario_ConRolAdministrador_PuedeGestionarEstadios()
    {
        Assert.IsTrue(usuarioAdmin.PuedeGestionarEstadios());
    }

    [TestMethod]
    public void Usuario_ConRolAdministrador_PuedeGestionarYGenerarEquipos()
    {
        Assert.IsTrue(usuarioAdmin.PuedeGestionarYGenerarEquipos());
    }

    [TestMethod]
    public void Usuario_ConRolAdministrador_PuedeVerLogsSistema()
    {
        Assert.IsTrue(usuarioAdmin.PuedeVerLogsSistema());
    }

    [TestMethod]
    public void Usuario_ConRolAdministrador_PuedeGenerarFixture()
    {
        Assert.IsTrue(usuarioAdmin.PuedeGenerarFixture());
    }

    [TestMethod]
    public void Usuario_ConRolAdministrador_PuedeConsultarFixture()
    {
        Assert.IsTrue(usuarioAdmin.PuedeConsultarFixture());
    }

    [TestMethod]
    public void Usuario_ConRolAdministrador_PuedeEditarPartido()
    {
        Assert.IsTrue(usuarioAdmin.PuedeEditarPartido());
    }

    [TestMethod]
    public void Usuario_ConRolAdministrador_PuedeSimularResultados()
    {
        Assert.IsTrue(usuarioAdmin.PuedeSimularResultados());
    }

    [TestMethod]
    public void Usuario_ConRolAdministrador_PuedeRealizarSorteosCruces()
    {
        Assert.IsTrue(usuarioAdmin.PuedeRealizarSorteosCruces());
    }

    [TestMethod]
    public void Usuario_ConRolAdministrador_PuedeImportar()
    {
        Assert.IsTrue(usuarioAdmin.PuedeImportar());
    }
}