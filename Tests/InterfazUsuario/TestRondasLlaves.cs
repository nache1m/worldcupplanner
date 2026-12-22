using Dominio;
using InterfazUsuario;

namespace Tests.InterfazUsuario;

[TestClass]
public class TestRondasLlaves
{
    private int _id;

    private Partido Cruce(Fase fase, string etiqueta)
    {
        var estadio = new Estadio("Centenario", "Montevideo", 60000);
        return new Partido(new DateTime(2026, 6, 28), estadio,
            new Equipo($"Local {++_id}", Confederacion.UEFA, 1000) { Id = _id },
            new Equipo($"Visita {++_id}", Confederacion.CAF, 1000) { Id = _id }, fase, etiqueta);
    }

    [TestMethod]
    public void SinCrucesNoHayRondas()
    {
        Assert.AreEqual(-1, RondasLlaves.Ultima(RondasLlaves.Armar([])));
    }

    [TestMethod]
    public void CadaParDeCrucesQuedaFrenteASuPartidoSiguiente()
    {
        // ServicioCruces: C1 = A1 y B1, C2 = A2 y B2; D1 = C1 y C2.
        var partidos = Enumerable.Range(1, 8).Select(i => Cruce(Fase.Dieciseisavos, $"A{i}"))
            .Concat(Enumerable.Range(1, 8).Select(i => Cruce(Fase.Dieciseisavos, $"B{i}")))
            .Concat(Enumerable.Range(1, 8).Select(i => Cruce(Fase.Octavos, $"C{i}")));

        var rondas = RondasLlaves.Armar(partidos);

        for (var i = 0; i < 16; i++)
            Assert.AreEqual(rondas[1][i / 2]!.Etiqueta![1], rondas[0][i]!.Etiqueta![1]);
        Assert.AreEqual("A1", rondas[0][0]!.Etiqueta);
        Assert.AreEqual("B1", rondas[0][1]!.Etiqueta);
        Assert.IsNull(rondas[2][0]);
        Assert.AreEqual(1, RondasLlaves.Ultima(rondas));
    }

    [TestMethod]
    public void HayCampeonSoloConLaFinalJugada()
    {
        var final = Cruce(Fase.Final, "Final");
        var rondas = RondasLlaves.Armar([final, Cruce(Fase.TercerPuesto, "3ro")]);
        Assert.AreEqual(RondasLlaves.Final, RondasLlaves.Ultima(rondas));

        final.RegistrarResultado(1, 0);
        Assert.AreEqual(RondasLlaves.Campeon, RondasLlaves.Ultima(rondas));
    }
}
