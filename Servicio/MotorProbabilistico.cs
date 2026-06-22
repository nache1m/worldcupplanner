using Dominio;

namespace Servicio;

public class MotorProbabilistico : IMotorSimulacion
{
    private const double GolesPromedioTotalPorPartido = 2.8;

    public string Nombre => "Probabilístico";

    public (int golesLocal, int golesVisitante) SimularGoles(Equipo equipoLocal, Equipo equipoVisitante, Random numeroAleatorio)
    {
        var golesLocal = SimularGolesEquipo(equipoLocal.RankingFifa, equipoVisitante.RankingFifa, numeroAleatorio);
        var golesVisitante = SimularGolesEquipo(equipoVisitante.RankingFifa, equipoLocal.RankingFifa, numeroAleatorio);

        return (golesLocal, golesVisitante);
    }

    public Equipo SimularGanadorPenales(Equipo equipoLocal, Equipo equipoVisitante, Random numeroAleatorio)
    {
        double local = Math.Pow(equipoLocal.RankingFifa, 2);
        double visitante = Math.Pow(equipoVisitante.RankingFifa, 2);

        double probabilidadLocal = local / (local + visitante);
        return numeroAleatorio.NextDouble() < probabilidadLocal ? equipoLocal : equipoVisitante;
    }

    private static int SimularGolesEquipo(int rankingPropio, int rankingRival, Random numeroAleatorio)
    {
        double propio = Math.Pow(rankingPropio, 2);
        double rival = Math.Pow(rankingRival, 2);
        double proporcion = propio / (propio + rival);
        double lambda = proporcion * GolesPromedioTotalPorPartido;

        return GeneradorPoisson.Generar(lambda, numeroAleatorio);
    }
}
