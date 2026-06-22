using Dominio;
namespace Tests;

[TestClass]
public class TestLog
{
    [TestMethod]
    public void Log_CreaConAccionDetallesUsuario_Y_TimestampValido()
    {
        var accion = "CrearPartido";
        var detalles = "Partido entre A y B";
        var usuario = "admin@mail.com";

        var log = new Log(accion, detalles, usuario);

        Assert.AreEqual(accion, log.Accion);
        Assert.AreEqual(detalles, log.Detalles);
        Assert.AreEqual(usuario, log.Usuario);
        Assert.IsFalse(string.IsNullOrEmpty(log.Timestamp));

        var parsed = DateTime.Parse(log.Timestamp);
        Assert.IsTrue(Math.Abs((DateTime.UtcNow - parsed.ToUniversalTime()).TotalSeconds) < 5);
    }

    [TestMethod]
    public void Log_AceptaValoresNulosOVacios()
    {
        var logEmpty = new Log("", "", "");
        Assert.AreEqual("", logEmpty.Accion);
        Assert.AreEqual("", logEmpty.Detalles);
        Assert.AreEqual("", logEmpty.Usuario);
        Assert.IsFalse(string.IsNullOrEmpty(logEmpty.Timestamp));

        var parsedEmpty = DateTime.Parse(logEmpty.Timestamp);
        Assert.IsTrue(Math.Abs((DateTime.UtcNow - parsedEmpty.ToUniversalTime()).TotalSeconds) < 5);

        var logNull = new Log(null, null, null);
        Assert.IsNull(logNull.Accion);
        Assert.IsNull(logNull.Detalles);
        Assert.IsNull(logNull.Usuario);
        Assert.IsFalse(string.IsNullOrEmpty(logNull.Timestamp));

        var parsedNull = DateTime.Parse(logNull.Timestamp);
        Assert.IsTrue(Math.Abs((DateTime.UtcNow - parsedNull.ToUniversalTime()).TotalSeconds) < 5);
    }

    [TestMethod]
    public void DisplayTimestamp_RetornaTimestampFormateadoEnHoraLocal()
    {
        var log = new Log("a", "b", "c");

        var esperado = DateTime.Parse(log.Timestamp).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
        Assert.AreEqual(esperado, log.DisplayTimestamp);
    }
}
