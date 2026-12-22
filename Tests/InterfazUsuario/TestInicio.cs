using Dominio;
using InterfazUsuario;
using InterfazUsuario.Components.Pages;

namespace Tests.InterfazUsuario;

[TestClass]
public class TestInicio
{
    [TestMethod]
    [DataRow(47, 9, false, true, -1, Home.Etapa.Equipos)]
    [DataRow(49, 9, false, true, -1, Home.Etapa.Equipos)]
    [DataRow(48, 3, false, true, -1, Home.Etapa.Estadios)]
    [DataRow(48, 4, false, true, -1, Home.Etapa.Sorteo)]
    [DataRow(48, 4, true, false, -1, Home.Etapa.Grupos)]
    [DataRow(48, 4, true, true, -1, Home.Etapa.Llaves)]
    [DataRow(48, 4, true, true, 4, Home.Etapa.Llaves)]
    [DataRow(48, 4, true, true, 5, Home.Etapa.Campeon)]
    public void CadaEstadoTieneSuEtapa(int equipos, int estadios, bool sorteado, bool jugados, int ultima, Home.Etapa esperada)
    {
        Assert.AreEqual(esperada, Home.EtapaActual(equipos, estadios, sorteado, jugados, ultima));
    }

    [TestMethod]
    public void ElEmbudoTieneTodosLosLugaresYDejaAfueraElTercerPuesto()
    {
        var estadio = new Estadio("Centenario", "Montevideo", 60000);
        Equipo a = new("Uruguay", Confederacion.CONMEBOL, 1000) { Id = 1 }, b = new("Japón", Confederacion.AFC, 1000) { Id = 2 },
            c = new("Ghana", Confederacion.CAF, 1000) { Id = 3 }, d = new("Suiza", Confederacion.UEFA, 1000) { Id = 4 };
        var rondas = RondasLlaves.Armar([
            new Partido(new DateTime(2026, 7, 19), estadio, a, b, Fase.Final, "Final"),
            new Partido(new DateTime(2026, 7, 18), estadio, c, d, Fase.TercerPuesto, "3ro")]);

        var embudo = RondasLlaves.Embudo([a, b, c, d], rondas);

        CollectionAssert.AreEqual(new[] { 48, 32, 16, 8, 4, 2 }, embudo.Select(r => r.Length).ToArray());
        CollectionAssert.AreEqual(new[] { a, b }, embudo[5]);
        Assert.AreEqual(4, embudo[0].Count(e => e != null));
        Assert.IsTrue(embudo[1].All(e => e == null));
    }
}
