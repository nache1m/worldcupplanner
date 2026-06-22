using Dominio;
using Repositorio.DataAccess;
using Repositorio.Interfaces;

namespace Repositorio;

public class RepositorioEstadio : IRepositorioEstadio
{
    private readonly SqlContext _context;

    public RepositorioEstadio(SqlContext context)
    {
        _context = context;
    }
    
    public void Agregar(Estadio estadio)
    {
        if (estadio is null)
            throw new ArgumentNullException(nameof(estadio));

        if (Existe(estadio.Nombre))
            throw new InvalidOperationException($"Ya existe un estadio con el nombre {estadio.Nombre}.");

        _context.estadios.Add(estadio);
        _context.SaveChanges();
    }

    public Estadio? Obtener(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        return _context.estadios.FirstOrDefault(e =>
            e.Nombre.ToLower() == nombre.ToLower());
    }

    public IEnumerable<Estadio> ObtenerTodos()
    {
        return _context.estadios.ToList();
    }

    public bool Existe(string nombre)
    {
        return _context.estadios.Any(e =>
            e.Nombre.ToLower() == nombre.ToLower());
    }

    public void Eliminar(string nombre)
    {
        var estadio = Obtener(nombre);

        if (estadio is null)
            throw new InvalidOperationException($"No existe un estadio con el nombre {nombre}.");

        _context.estadios.Remove(estadio);
        _context.SaveChanges();
    }
}