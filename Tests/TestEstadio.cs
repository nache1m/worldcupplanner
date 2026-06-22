using Dominio;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests;

[TestClass]
public class TestEstadio
{
    private Estadio estadioBase = new Estadio("Estadio Centenario", "Montevideo", 60000);

    [TestMethod]
    public void Estadio_SeCreaConNombreCiudadYCapacidad()
    {
        var estadio = new Estadio("Estadio Centenario", "Montevideo", 60000);

        Assert.AreEqual("Estadio Centenario", estadio.Nombre);
        Assert.AreEqual("Montevideo", estadio.Ciudad);
        Assert.AreEqual(60000, estadio.Capacidad);
        Assert.IsNull(estadio.Descripcion); 
    }

    [TestMethod]
    public void Estadio_SeCreaConDescripcionOpcional()
    {
        var estadio = new Estadio("Estadio Centenario", "Montevideo", 60000, "Monumento Histórico del Fútbol");

        Assert.AreEqual("Monumento Histórico del Fútbol", estadio.Descripcion);
    }

    [TestMethod]
    public void Estadio_NoPermiteCapacidadMenorA20000()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new Estadio("Estadio Chico", "Canelones", 19999));
    }

    [TestMethod]
    public void Estadio_NoPermiteNombreVacio()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new Estadio("", "Montevideo", 25000));
    }

    [TestMethod]
    public void Estadio_NoPermiteNombreNulo()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new Estadio(null, "Montevideo", 25000));
    }

    [TestMethod]
    public void Estadio_NoPermiteNombreMayorA80Caracteres()
    {
        string nombreInvalido = new string('A', 81); 

        Assert.ThrowsException<ArgumentException>(() =>
            new Estadio(nombreInvalido, "Montevideo", 25000));
    }

    [TestMethod]
    public void Estadio_NoPermiteCiudadVacia()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new Estadio("Gran Parque Central", "", 34000));
    }

    [TestMethod]
    public void Estadio_NoPermiteCiudadNula()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new Estadio("Gran Parque Central", null, 34000));
    }

    [TestMethod]
    public void Estadio_NoPermiteCiudadMayorA60Caracteres()
    {
        string ciudadInvalida = new string('B', 61); 

        Assert.ThrowsException<ArgumentException>(() =>
            new Estadio("Campeón del Siglo", ciudadInvalida, 40000));
    }

    [TestMethod]
    public void Estadio_NoPermiteDescripcionMayorA400Caracteres()
    {
        string descripcionInvalida = new string('C', 401);

        Assert.ThrowsException<ArgumentException>(() =>
            new Estadio("Estadio Centenario", "Montevideo", 60000, descripcionInvalida));
    }

    [TestMethod]
    public void NombreNormalizado_PasaAMinusculas()
    {
        var estadio = new Estadio("ESTADIO CENTENARIO", "Montevideo", 60000);

        Assert.AreEqual("estadio centenario", estadio.NombreNormalizado);
    }

    [TestMethod]
    public void NombreNormalizado_QuitaAcentos()
    {
        var estadio = new Estadio("Estadio Más Único", "Buenos Aires", 50000);

        Assert.AreEqual("estadio mas unico", estadio.NombreNormalizado);
    }

    [TestMethod]
    public void NombreNormalizado_ReemplazaCaracteresNoAlfanumericosPorEspacios()
    {
        var estadio = new Estadio("River-Plate / Monumental!", "Buenos Aires", 70000);

        Assert.AreEqual("river plate monumental", estadio.NombreNormalizado);
    }

    [TestMethod]
    public void NombreNormalizado_NoTieneEspaciosAlInicioOAlFinal()
    {
        var estadio = new Estadio("- Estadio -", "Ciudad", 30000);

        Assert.AreEqual("estadio", estadio.NombreNormalizado);
    }

    [TestMethod]
    public void NombreNormalizado_OrdenaCorrectamenteSinTildes()
    {
        var estadioA = new Estadio("Álvarez", "Ciudad", 30000);
        var estadioB = new Estadio("Buenos Aires", "Ciudad", 30000);

        var ordenados = new[] { estadioB, estadioA }
            .OrderBy(e => e.NombreNormalizado)
            .Select(e => e.Nombre)
            .ToList();

        CollectionAssert.AreEqual(new[] { "Álvarez", "Buenos Aires" }, ordenados);
    }
}