namespace Servicio;

internal static class GeneradorPoisson
{
    public static int Generar(double lambda, Random numeroAleatorio)
    {
        double umbral = Math.Exp(-lambda);
        int goles = 0;
        double producto = 1.0;
        do
        {
            goles++;
            producto *= numeroAleatorio.NextDouble();
        } while (producto > umbral);

        return goles - 1;
    }
}
