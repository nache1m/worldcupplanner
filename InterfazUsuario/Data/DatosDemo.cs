using Dominio;
using Dtos;
using Repositorio.DataAccess;
using Servicio;

namespace InterfazUsuario.Data;

/// <summary>Un Mundial ya jugado para la demo pública, que guarda los datos en memoria y arranca de cero cada vez.</summary>
public static class DatosDemo
{
    private const int Semilla = 2026;

    private static readonly (Confederacion Confederacion, (string Nombre, int Ranking)[] Equipos)[] Equipos =
    [
        (Confederacion.AFC, [("Arabia Saudita", 1400), ("Australia", 1600), ("Catar", 1450), ("Corea del Sur", 1600),
            ("Irán", 1600), ("Japón", 1650), ("Jordania", 1400), ("Uzbekistán", 1450)]),
        (Confederacion.CAF, [("Argelia", 1550), ("Cabo Verde", 1350), ("Costa de Marfil", 1550), ("Egipto", 1550),
            ("Ghana", 1350), ("Marruecos", 1750), ("Senegal", 1700), ("Sudáfrica", 1450), ("Túnez", 1500)]),
        (Confederacion.CONCACAF, [("Canadá", 1550), ("Curazao", 1300), ("Estados Unidos", 1650), ("Haití", 1300),
            ("Jamaica", 1350), ("México", 1700), ("Panamá", 1550)]),
        (Confederacion.CONMEBOL, [("Argentina", 1900), ("Bolivia", 1350), ("Brasil", 1750), ("Colombia", 1700),
            ("Ecuador", 1600), ("Paraguay", 1500), ("Uruguay", 1650)]),
        (Confederacion.OFC, [("Nueva Zelanda", 1300)]),
        (Confederacion.UEFA, [("Alemania", 1750), ("Austria", 1600), ("Bélgica", 1750), ("Bosnia y Herzegovina", 1400),
            ("Chequia", 1500), ("Croacia", 1700), ("Escocia", 1500), ("España", 1900), ("Francia", 1850),
            ("Inglaterra", 1850), ("Noruega", 1550), ("Países Bajos", 1750), ("Portugal", 1750), ("Suecia", 1500),
            ("Suiza", 1650), ("Turquía", 1600)])
    ];

    private static readonly (string Nombre, string Ciudad, int Capacidad)[] Estadios =
    [
        ("AT&T Stadium", "Dallas", 94000), ("Estadio Azteca", "Ciudad de México", 83000),
        ("MetLife Stadium", "Nueva York/Nueva Jersey", 82500), ("Mercedes-Benz Stadium", "Atlanta", 75000),
        ("Arrowhead Stadium", "Kansas City", 73000), ("NRG Stadium", "Houston", 72000),
        ("Levi's Stadium", "San Francisco", 71000), ("SoFi Stadium", "Los Ángeles", 70000),
        ("Lincoln Financial Field", "Filadelfia", 69000), ("Lumen Field", "Seattle", 69000),
        ("Gillette Stadium", "Boston", 65000), ("Hard Rock Stadium", "Miami", 65000),
        ("BC Place", "Vancouver", 54000), ("Estadio BBVA", "Monterrey", 53500),
        ("Estadio Akron", "Guadalajara", 48000), ("BMO Field", "Toronto", 45000)
    ];

    public static void Cargar(SqlContext context, ServicioFixture fixture, ServicioCruces cruces)
    {
        context.equipos.AddRange(Equipos.SelectMany(c => c.Equipos.Select(e => new Equipo(e.Nombre, c.Confederacion, e.Ranking))));
        context.estadios.AddRange(Estadios.Select(e => new Estadio(e.Nombre, e.Ciudad, e.Capacidad)));
        context.SaveChanges();

        fixture.GenerarFixture(new ParametrosFixtureDto
        {
            SemillaFixture = Semilla,
            FechaInicioTorneo = new DateOnly(2026, 6, 1),
            MaxPartidosPorDia = 3,
            SeparacionEntreFechas = 3,
            MotorSimulacion = "Probabilístico"
        });
        cruces.SimularTorneo(Semilla);
    }
}
