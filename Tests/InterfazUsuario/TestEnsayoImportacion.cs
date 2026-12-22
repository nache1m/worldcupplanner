using Dominio;
using InterfazUsuario;

namespace Tests.InterfazUsuario;

[TestClass]
public class TestEnsayoImportacion
{
    [TestMethod]
    public void SeparaLosEquiposValidosDeLasLineasRechazadas()
    {
        var ensayo = EnsayoImportacion.Probar(
        [
            "Nombre,Confederacion,RankingFIFA\r",
            "Uruguay,CONMEBOL,1700\r",
            "uruguay,CONMEBOL,1600\r",
            "Fiyi,OFC,20\r",
            "Nueva Zelanda,OFC,1200\r",
            "Tahití,OFC,1000\r"
        ]);

        CollectionAssert.AreEqual(new[] { "Uruguay", "Nueva Zelanda" }, ensayo.Equipos.Select(e => e.Nombre).ToArray());
        Assert.AreEqual(Confederacion.CONMEBOL, ensayo.Equipos[0].Confederacion);
        Assert.AreEqual(3, ensayo.Rechazos.Count, "repetido, ranking fuera de rango y cupo lleno");
        StringAssert.Contains(ensayo.Rechazos[2], "Tahití");
    }

    [TestMethod]
    public void SinLasColumnasObligatoriasAvisaAntesDeImportar() =>
        Assert.ThrowsException<InvalidOperationException>(() => EnsayoImportacion.Probar(["Nombre;Confederacion;RankingFIFA", "Uruguay;CONMEBOL;1700"]));
}
