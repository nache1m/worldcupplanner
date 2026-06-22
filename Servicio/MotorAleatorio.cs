using Dominio;

namespace Servicio;

public class MotorAleatorio : IMotorSimulacion
{
    private const double GolesPromedioPorEquipo = 1.4;

    public string Nombre => "Aleatorio Puro";

    public (int golesLocal, int golesVisitante) SimularGoles(Equipo equipoLocal, Equipo equipoVisitante, Random numeroAleatorio)
    {
        var golesLocal = GeneradorPoisson.Generar(GolesPromedioPorEquipo, numeroAleatorio);
        var golesVisitante = GeneradorPoisson.Generar(GolesPromedioPorEquipo, numeroAleatorio);

        return (golesLocal, golesVisitante);
    }

    public Equipo SimularGanadorPenales(Equipo equipoLocal, Equipo equipoVisitante, Random numeroAleatorio)
    {
        return numeroAleatorio.NextDouble() < 0.5 ? equipoLocal : equipoVisitante;
    }
}
