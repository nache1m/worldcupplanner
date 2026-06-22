namespace Tests;
using Dominio;  

[TestClass]
public class TestEquipo
{
    [TestMethod]
    public void Equipo_SeCreaCorrectamente()
    {
        var equipo = new Equipo("Argentina", Confederacion.CONMEBOL, 1000);

        Assert.AreEqual("Argentina", equipo.Nombre);
        Assert.AreEqual(Confederacion.CONMEBOL, equipo.Confederacion);
        Assert.AreEqual(1000, equipo.RankingFifa);
    }

    [TestMethod]
    public void Equipo_NoPermiteNombreVacio()
    {
        Assert.ThrowsException<ArgumentException>(() =>
                    new Equipo("", Confederacion.CONMEBOL, 1000));
    }
    
    [TestMethod]
    public void Equipo_ConfederacionInvalida_LanzaException()
    {
        var confederacionInvalida = (Confederacion)999;

       Assert.ThrowsException<ArgumentException>(() =>
            new Equipo("Argentina", confederacionInvalida, 1000));
    }

    [TestMethod]
    public void Equipo_RankingMenorALimite_LanzaException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new Equipo("Argentina", Confederacion.CONMEBOL, 299));

    }

    [TestMethod]
    public void Equipo_RankingMayorALimite_LanzaException()
    {
         Assert.ThrowsException<ArgumentException>(() =>
            new Equipo("Argentina", Confederacion.CONMEBOL, 2501));
    }

    [TestMethod]
    public void Equipo_NombreMayorA60Caracteres_LanzaException()
    {
        var nombreLargo = new string('A', 61);

        Assert.ThrowsException<ArgumentException>(() =>
            new Equipo(nombreLargo, Confederacion.CONMEBOL, 1000));
    }

    [TestMethod]
    public void Equipo_BanderaSeAsignaCorrectamente()
    {
        var banderaBase64 = "dGVzdA==";
        var equipo = new Equipo("Argentina", Confederacion.CONMEBOL, 1000, banderaBase64);
        Assert.AreEqual(banderaBase64, equipo.Bandera);
    }

    [TestMethod]
    public void Equipo_BanderaEsNulaSiNoSeProporciona()
    {
        var equipo = new Equipo("Argentina", Confederacion.CONMEBOL, 1000);
        Assert.IsNull(equipo.Bandera);
    }
}