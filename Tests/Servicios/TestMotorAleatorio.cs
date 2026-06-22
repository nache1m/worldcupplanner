using Dominio;
using Servicio;

namespace Tests.Servicios;

[TestClass]
public class TestMotorAleatorio
{
    private MotorAleatorio _motor = null!;
    private Equipo _equipoAlto = null!;
    private Equipo _equipoBajo = null!;

    [TestInitialize]
    public void Inicializar()
    {
        _motor = new MotorAleatorio();
        _equipoAlto = new Equipo("AltoRanking", Confederacion.UEFA, 2500);
        _equipoBajo = new Equipo("BajoRanking", Confederacion.CONMEBOL, 300);
    }

    [TestMethod]
    public void Nombre_EsAleatorioPuro()
    {
        Assert.AreEqual("Aleatorio Puro", _motor.Nombre);
    }

    [TestMethod]
    public void SimularGoles_MismaSemilla_ProduceIgualResultado()
    {
        var (golesLocal1, golesVisitante1) = _motor.SimularGoles(_equipoAlto, _equipoBajo, new Random(10));
        var (golesLocal2, golesVisitante2) = _motor.SimularGoles(_equipoAlto, _equipoBajo, new Random(10));

        Assert.AreEqual(golesLocal1, golesLocal2);
        Assert.AreEqual(golesVisitante1, golesVisitante2);
    }

    [TestMethod]
    public void SimularGoles_NuncaProduceGolesNegativos()
    {
        var numeroAleatorio = new Random(1);
        for (int i = 0; i < 200; i++)
        {
            var (golesLocal, golesVisitante) = _motor.SimularGoles(_equipoAlto, _equipoBajo, numeroAleatorio);
            Assert.IsTrue(golesLocal >= 0);
            Assert.IsTrue(golesVisitante >= 0);
        }
    }

    [TestMethod]
    public void SimularGoles_PromedioDeGolesEsIndependienteDelRanking()
    {
        var numeroAleatorioAlto = new Random(123);
        var numeroAleatorioBajo = new Random(123);
        long totalEquipoAlto = 0;
        long totalEquipoBajo = 0;
        const int simulaciones = 2000;

        for (int i = 0; i < simulaciones; i++)
        {
            var (golesLocal, _) = _motor.SimularGoles(_equipoAlto, _equipoBajo, numeroAleatorioAlto);
            totalEquipoAlto += golesLocal;
        }

        for (int i = 0; i < simulaciones; i++)
        {
            var (golesLocal, _) = _motor.SimularGoles(_equipoBajo, _equipoAlto, numeroAleatorioBajo);
            totalEquipoBajo += golesLocal;
        }

        Assert.AreEqual(totalEquipoAlto, totalEquipoBajo);
    }

    [TestMethod]
    public void SimularGanadorPenales_EsAproximadamenteEquitativoEntreEquipos()
    {
        var numeroAleatorio = new Random(456);
        int victoriasAlto = 0;
        const int simulaciones = 2000;

        for (int i = 0; i < simulaciones; i++)
        {
            var ganador = _motor.SimularGanadorPenales(_equipoAlto, _equipoBajo, numeroAleatorio);
            if (ganador == _equipoAlto)
                victoriasAlto++;
        }

        var proporcion = (double)victoriasAlto / simulaciones;
        Assert.IsTrue(proporcion > 0.4 && proporcion < 0.6);
    }
}
