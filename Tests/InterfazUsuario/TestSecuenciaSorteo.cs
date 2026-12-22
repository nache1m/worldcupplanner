using Dominio;
using InterfazUsuario;

namespace Tests.InterfazUsuario;

[TestClass]
public class TestSecuenciaSorteo
{
    private int _id;

    private Equipo Equipo(string nombre, Confederacion confederacion, int ranking) =>
        new(nombre, confederacion, ranking) { Id = ++_id };

    private static Grupo Grupo(Grupos nombre, params Equipo[] equipos)
    {
        var grupo = new Grupo(nombre);
        grupo.Equipos.AddRange(equipos);
        return grupo;
    }

    // Misma localía que ServicioFixture: gana la posición más baja.
    private static IEnumerable<Partido> Partidos(Grupo grupo)
    {
        var estadio = new Estadio("Centenario", "Montevideo", 60000);
        for (var local = 0; local < 4; local++)
        for (var visitante = local + 1; visitante < 4; visitante++)
            yield return new Partido(new DateTime(2026, 6, 11), estadio, grupo.Equipos[local],
                grupo.Equipos[visitante], grupo.Nombre);
    }

    [TestMethod]
    public void OrdenaPorBomboYExplicaLosGruposDescartados()
    {
        var a = Grupo(Grupos.A, Equipo("España", Confederacion.UEFA, 1900), Equipo("Suiza", Confederacion.UEFA, 1700),
            Equipo("Paraguay", Confederacion.CONMEBOL, 1500), Equipo("Ghana", Confederacion.CAF, 1300));
        var b = Grupo(Grupos.B, Equipo("Brasil", Confederacion.CONMEBOL, 1850), Equipo("Japón", Confederacion.AFC, 1650),
            Equipo("Escocia", Confederacion.UEFA, 1450), Equipo("Haití", Confederacion.CONCACAF, 1250));
        var partidos = Partidos(a).Concat(Partidos(b)).ToList();
        a.Equipos.Reverse(); // la base no garantiza el orden

        var pasos = SecuenciaSorteo.Construir([a, b], partidos);

        CollectionAssert.AreEqual(
            new[] { "España", "Brasil", "Suiza", "Japón", "Paraguay", "Escocia", "Ghana", "Haití" },
            pasos.Select(p => p.Equipo).ToArray());
        CollectionAssert.AreEqual(new[] { 0, 0, 1, 1, 2, 2, 3, 3 }, pasos.Select(p => p.Bombo).ToArray());
        Assert.AreEqual("No puede ir al B: ya tiene uno de CONMEBOL.", pasos[4].Explicacion);
        Assert.AreEqual("", pasos[5].Explicacion);
    }
}
