namespace Tests;
using Dominio;

[TestClass]
public class TestUsuarioConAmbosRoles
{
    [TestMethod]
    public void Usuario_ConRolesAdministradorYEditor_TieneTodosLosPermisos()
    {
        var fechaNacimiento = new DateOnly(1990, 5, 20);
        var usuario = new Usuario(
            "Juan",
            "Pérez",
            "juan.perez@mail.com",
            fechaNacimiento,
            "Abcdef1@2",
            Roles.Administrador | Roles.Editor);

        Assert.IsTrue(usuario.PuedeGestionarUsuarios());
        Assert.IsTrue(usuario.PuedeGestionarEquipos());
        Assert.IsTrue(usuario.PuedeGestionarEstadios());
        Assert.IsTrue(usuario.PuedeGestionarYGenerarEquipos());
        Assert.IsTrue(usuario.PuedeVerLogsSistema());

        Assert.IsTrue(usuario.PuedeGenerarFixture());
        Assert.IsTrue(usuario.PuedeConsultarFixture());
        Assert.IsTrue(usuario.PuedeEditarPartido());
        Assert.IsTrue(usuario.PuedeSimularResultados());
        Assert.IsTrue(usuario.PuedeRealizarSorteosCruces());
        Assert.IsTrue(usuario.PuedeImportar());
    }
}