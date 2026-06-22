namespace Dtos;

public class ParametrosFixtureDto
{
    public int SemillaFixture { get; set; }
    public DateOnly FechaInicioTorneo { get; set; } = new DateOnly(2026, 6, 1);
    public int MaxPartidosPorDia { get; set; } = 3;
    public int SeparacionEntreFechas { get; set; } = 3;
    public string MotorSimulacion { get; set; } = "Probabilístico";
}
