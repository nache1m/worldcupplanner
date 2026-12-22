using Dominio;
using Repositorio.Interfaces;
using Repositorio.DataAccess;
using System.Linq;

namespace Repositorio;

public class RepositorioLogs : IRepositorioLogs
{
    private readonly SqlContext _context;

    public RepositorioLogs(SqlContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void Registrar(Log entry)
    {
        if (entry is null) throw new ArgumentNullException(nameof(entry));
        
        if (string.IsNullOrWhiteSpace(entry.Accion))
        {
            throw new ArgumentException("Accion no puede ser vacia");
        }
        
        if (string.IsNullOrWhiteSpace(entry.Usuario))
        {
            throw new ArgumentException("Usuario no puede ser vacia");
        }

        if (string.IsNullOrWhiteSpace(entry.Detalles))
        {
            throw new ArgumentException("Detalles no puede ser vacia");
        }

        _context.logs.Add(entry);
        _context.SaveChanges();
    }

    public IEnumerable<Log> ObtenerTodos() => _context.logs.OrderBy(l => l.Id).ToList();

    public IEnumerable<Log> ObtenerPorRangoFecha(DateTime desde, DateTime hasta)
    {
        // Timestamp is stored as ISO-8601 string (UTC) so lexical comparison is safe.
        var desdeUtc = desde.ToUniversalTime().ToString("o");
        var hastaUtc = hasta.ToUniversalTime().ToString("o");
        return _context.logs
            .Where(l => string.Compare(l.Timestamp, desdeUtc) >= 0 && string.Compare(l.Timestamp, hastaUtc) <= 0)
            .AsEnumerable() // En SQL, ordenar textos sin límite de largo puede esperar memoria hasta 25 segundos.
            .OrderBy(l => l.Timestamp, StringComparer.Ordinal)
            .ToList();
    }
}
