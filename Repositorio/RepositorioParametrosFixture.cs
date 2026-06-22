using Dominio;
using Repositorio.DataAccess;
using Repositorio.Interfaces;

namespace Repositorio;

public class RepositorioParametrosFixture : IRepositorioParametrosFixture
{
    private readonly SqlContext _context;

    public RepositorioParametrosFixture(SqlContext context)
    {
        _context = context;

        if (!_context.parametrosFixture.Any())
        {
            _context.parametrosFixture.Add(CrearPorDefecto());
            _context.SaveChanges();
        }
    }

    public ParametrosFixture Obtener() => _context.parametrosFixture.Single();

    public void Guardar(ParametrosFixture parametros)
    {
        if (parametros is null)
            throw new ArgumentNullException(nameof(parametros));

        if (string.IsNullOrWhiteSpace(parametros.MotorSimulacion))
            throw new ArgumentException("El motor de simulación es obligatorio.", nameof(parametros));

        Copiar(parametros, Obtener());
        _context.SaveChanges();
    }

    public void RestablecerDefaults()
    {
        Copiar(CrearPorDefecto(), Obtener());
        _context.SaveChanges();
    }

    private static void Copiar(ParametrosFixture origen, ParametrosFixture destino)
    {
        destino.SemillaFixture = origen.SemillaFixture;
        destino.FechaInicioTorneo = origen.FechaInicioTorneo;
        destino.MaxPartidosPorDia = origen.MaxPartidosPorDia;
        destino.SeparacionEntreFechas = origen.SeparacionEntreFechas;
        destino.MotorSimulacion = origen.MotorSimulacion;
    }

    private static ParametrosFixture CrearPorDefecto() =>
        new ParametrosFixture(0, new DateOnly(2026, 6, 1), 3, 3, "Probabilístico");
}
