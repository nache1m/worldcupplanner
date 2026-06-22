namespace Dominio;

public class ParametrosFixture
{
    public int Id { get; set; }
    public int SemillaFixture { get; set; }
    public DateOnly FechaInicioTorneo { get; set; }
    public int MaxPartidosPorDia { get; set; }
    public int SeparacionEntreFechas { get; set; }
    public string MotorSimulacion { get; set; }

    private ParametrosFixture() { }

    public ParametrosFixture(int semillaFixture, DateOnly fechaInicioTorneo, int maxPartidosPorDia,
        int separacionEntreFechas, string motorSimulacion)
    {
        SemillaFixture = semillaFixture;
        FechaInicioTorneo = fechaInicioTorneo;
        MaxPartidosPorDia = maxPartidosPorDia;
        SeparacionEntreFechas = separacionEntreFechas;
        MotorSimulacion = motorSimulacion;
    }
}
