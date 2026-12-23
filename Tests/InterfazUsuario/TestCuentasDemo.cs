using Dominio;
using InterfazUsuario.Data;
using Microsoft.EntityFrameworkCore;
using Repositorio.DataAccess;

namespace Tests.InterfazUsuario;

[TestClass]
public class TestCuentasDemo
{
    [TestMethod]
    public void AgregaSoloLasQueFaltanYNoPisaLasExistentes()
    {
        using var context = new SqlContext(new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        context.usuarios.Add(new Usuario("Ana", "Pérez", "Editor1@demo.com", new DateOnly(2000, 1, 1), "OtraClave1!", Roles.Editor));
        context.SaveChanges();

        CuentasDemo.Crear(context);
        CuentasDemo.Crear(context);

        Assert.AreEqual(3, context.usuarios.Count());
        Assert.AreEqual("Ana", context.usuarios.Single(u => u.Roles == Roles.Editor).Nombre);
        var periodista = CuentasDemo.Todas.Single(c => c.Rol == Roles.Periodista);
        Assert.AreEqual(Usuario.HashContrasena(periodista.Contrasena), context.usuarios.Single(u => u.Email == periodista.Email).Contrasena);
    }

    [TestMethod]
    public void Restaurar_DevuelveContrasenaRolYCuentasBorradas()
    {
        using var context = new SqlContext(new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        CuentasDemo.Crear(context);
        var admin = context.usuarios.Single(u => u.Roles == Roles.Administrador);
        admin.CambiarContrasena("OtraClave1!");
        admin.Roles = Roles.Editor;
        context.usuarios.Remove(context.usuarios.Single(u => u.Roles == Roles.Periodista));
        context.SaveChanges();

        CuentasDemo.Restaurar(context);

        foreach (var cuenta in CuentasDemo.Todas)
        {
            var usuario = context.usuarios.Single(u => u.Email == cuenta.Email);
            Assert.AreEqual(cuenta.Rol, usuario.Roles);
            Assert.AreEqual(Usuario.HashContrasena(cuenta.Contrasena), usuario.Contrasena);
        }
    }
}
