using Dominio;
using InterfazUsuario;
using InterfazUsuario.Data;
using Microsoft.EntityFrameworkCore;
using Repositorio.DataAccess;

namespace Tests.InterfazUsuario;

[TestClass]
public class TestDatosDemo
{
    [TestMethod]
    public void BaseDemo_EmpiezaListaParaSortearYConTodasLasBanderas()
    {
        using var visita = new BaseDemo();
        using var context = Abrir(visita);

        Assert.AreEqual(48, context.equipos.Count());
        Assert.AreEqual(16, context.estadios.Count());
        Assert.AreEqual(12, context.grupos.Count());
        Assert.AreEqual(3, context.usuarios.Count());
        Assert.AreEqual(0, context.partidos.Count());
        Assert.AreEqual(48, context.equipos.ToList().Select(Banderas.De).OfType<string>().Distinct().Count());
    }

    [TestMethod]
    public void BaseDemo_CadaVisitaTieneLaSuyaYSeBorraAlTerminar()
    {
        var una = new BaseDemo();
        using var otra = new BaseDemo();
        using (var context = Abrir(una))
        {
            context.equipos.RemoveRange(context.equipos);
            context.SaveChanges();
        }

        using (var context = Abrir(otra)) Assert.AreEqual(48, context.equipos.Count());
        una.Dispose();
        using (var context = Abrir(una)) Assert.AreEqual(0, context.usuarios.Count());
    }

    [TestMethod]
    public void Bandera_LaSubidaAManoTienePrioridad()
    {
        Assert.AreEqual("data:propia", Banderas.De(new Equipo("Uruguay", Confederacion.CONMEBOL, 1650, "data:propia")));
        Assert.AreEqual("banderas/uy.svg", Banderas.De(new Equipo("Uruguay", Confederacion.CONMEBOL, 1650)));
        Assert.IsNull(Banderas.De(new Equipo("UEFA_01", Confederacion.UEFA, 1650)));
    }

    private static SqlContext Abrir(BaseDemo visita)
    {
        var opciones = new DbContextOptionsBuilder<SqlContext>();
        visita.Configurar(opciones);
        return new SqlContext(opciones.Options);
    }
}
