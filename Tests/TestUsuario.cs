using System.Security.Cryptography;
using System.Text;
using Dominio;
namespace Tests;

[TestClass]
public class TestUsuario
{
    private Usuario usuarioEditor = new Usuario("Juan", "Pérez", "juan.perez@mail.com", new DateOnly(1990, 5, 20), "Abcdef1@2");
    
    [TestMethod]
    public void Usuario_SeCreaConNombreApellidoEmailFechaNacimientoYContrasena()
    {
        var fechaNacimiento = new DateOnly(1990, 5, 20);
        var admin = new Usuario("Juan", "Pérez", "juan.perez@mail.com", fechaNacimiento, "Abcdef1@2");

        Assert.AreEqual("Juan", admin.Nombre);
        Assert.AreEqual("Pérez", admin.Apellido);
        Assert.AreEqual("juan.perez@mail.com", admin.Email);
        Assert.AreEqual(fechaNacimiento, admin.FechaNacimiento);
        Assert.AreEqual(Hash("Abcdef1@2"), admin.Contrasena);
        Assert.AreEqual(Roles.Editor, admin.Roles);
    }
    
    private static string Hash(string value)
    {
        return Convert.ToBase64String(
            SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    }
    
    [TestMethod]
    public void Usuario_NoPermiteEmailVacio()
    {
        var fechaNacimiento = new DateOnly(1990, 5, 20);

        Assert.ThrowsException<ArgumentException>(() =>
            new Usuario("Juan", "Pérez", "", fechaNacimiento, "Abcdef1@2"));
    }

    [TestMethod]
    public void Usuario_NoPermiteContrasenaVacia()
    {
        var fechaNacimiento = new DateOnly(1990, 5, 20);

        Assert.ThrowsException<ArgumentException>(() =>
            new Usuario("Juan", "Pérez", "juan.perez@mail.com", fechaNacimiento, ""));
    }

    [TestMethod]
    public void Usuario_NoPermiteNombreVacio()
    {
        var fechaNacimiento = new DateOnly(1990, 5, 20);

        Assert.ThrowsException<ArgumentException>(() =>
            new Usuario("", "Pérez", "juan.perez@mail.com", fechaNacimiento, "Abcdef1@2"));
    }

    [TestMethod]
    public void Usuario_NoPermiteApellidoVacio()
    {
        var fechaNacimiento = new DateOnly(1990, 5, 20);

        Assert.ThrowsException<ArgumentException>(() =>
            new Usuario("Juan", "", "juan.perez@mail.com", fechaNacimiento, "Abcdef1@2"));
    }
    [TestMethod]
    public void Usuario_NoPermiteContrasenaMenorA8Caracteres()
    {
        var fechaNacimiento = new DateOnly(1990, 5, 20);

        Assert.ThrowsException<ArgumentException>(() =>
            new Usuario("Juan", "Pérez", "juan.perez@mail.com", fechaNacimiento, "Ab1@"));
    }

    [TestMethod]
    public void Usuario_NoPermiteContrasenaSinMayuscula()
    {
        var fechaNacimiento = new DateOnly(1990, 5, 20);

        Assert.ThrowsException<ArgumentException>(() =>
            new Usuario("Juan", "Pérez", "juan.perez@mail.com", fechaNacimiento, "abcdef1@"));
    }

    [TestMethod]
    public void Usuario_NoPermiteContrasenaSinMinuscula()
    {
        var fechaNacimiento = new DateOnly(1990, 5, 20);

        Assert.ThrowsException<ArgumentException>(() =>
            new Usuario("Juan", "Pérez", "juan.perez@mail.com", fechaNacimiento, "ABCDEF1@"));
    }

    [TestMethod]
    public void Usuario_NoPermiteContrasenaSinNumero()
    {
        var fechaNacimiento = new DateOnly(1990, 5, 20);

        Assert.ThrowsException<ArgumentException>(() =>
            new Usuario("Juan", "Pérez", "juan.perez@mail.com", fechaNacimiento, "Abcdefg@"));
    }

    [TestMethod]
    public void Usuario_NoPermiteContrasenaSinCaracterEspecial()
    {
        var fechaNacimiento = new DateOnly(1990, 5, 20);

        Assert.ThrowsException<ArgumentException>(() =>
            new Usuario("Juan", "Pérez", "juan.perez@mail.com", fechaNacimiento, "Abcdef12"));
    }
    
        [TestMethod]
    public void Usuario_ConRolEditor_PuedeGenerarFixture()
    {
        Assert.IsTrue(usuarioEditor.PuedeGenerarFixture());
    }

    [TestMethod]
    public void Usuario_ConRolEditor_PuedeConsultarFixture()
    {
        Assert.IsTrue(usuarioEditor.PuedeConsultarFixture());
    }

    [TestMethod]
    public void Usuario_ConRolEditor_PuedeEditarPartido()
    {
        Assert.IsTrue(usuarioEditor.PuedeEditarPartido());
    }

    [TestMethod]
    public void Usuario_ConRolEditor_PuedeSimularResultados()
    {
        Assert.IsTrue(usuarioEditor.PuedeSimularResultados());
    }

    [TestMethod]
    public void Usuario_ConRolEditor_PuedeRealizarSorteosCruces()
    {
        Assert.IsTrue(usuarioEditor.PuedeRealizarSorteosCruces());
    }

    [TestMethod]
    public void Usuario_ConRolEditor_PuedeImportar()
    {
        Assert.IsTrue(usuarioEditor.PuedeImportar());
    }

    [TestMethod]
    public void Usuario_ConRolEditor_NoPuedeGestionarUsuarios()
    {
        Assert.IsFalse(usuarioEditor.PuedeGestionarUsuarios());
    }

    [TestMethod]
    public void Usuario_ConRolEditor_NoPuedeGestionarEquipos()
    {
        Assert.IsFalse(usuarioEditor.PuedeGestionarEquipos());
    }

    [TestMethod]
    public void Usuario_ConRolEditor_NoPuedeGestionarEstadios()
    {
        Assert.IsFalse(usuarioEditor.PuedeGestionarEstadios());
    }

    [TestMethod]
    public void Usuario_ConRolEditor_NoPuedeGestionarYGenerarEquipos()
    {
        Assert.IsFalse(usuarioEditor.PuedeGestionarYGenerarEquipos());
    }

    [TestMethod]
    public void Usuario_ConRolEditor_NoPuedeVerLogsSistema()
    {
        Assert.IsFalse(usuarioEditor.PuedeVerLogsSistema());
    }

}