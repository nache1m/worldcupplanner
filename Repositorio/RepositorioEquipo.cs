using Dominio;
using Repositorio.DataAccess;
using Repositorio.Interfaces;

namespace Repositorio;

public class RepositorioEquipo: IRepositorioEquipo
{
    private readonly SqlContext _context;
    
    public RepositorioEquipo(SqlContext context)
    {
        _context = context;
    }

    public void Agregar(Equipo equipo)
    {
        if (equipo is null)
            throw new ArgumentNullException(nameof(equipo));

        if (Existe(equipo.Nombre))
            throw new InvalidOperationException($"Ya existe un equipo con el nombre {equipo.Nombre}.");

        _context.equipos.Add(equipo);
        _context.SaveChanges();
    }

    public Equipo? Obtener(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        return _context.equipos.FirstOrDefault(e =>
            e.Nombre.ToLower() == nombre.ToLower());
    }

    public IEnumerable<Equipo> ObtenerPorConfederacion(Confederacion confederacion)
    {
        return _context.equipos.Where(e => e.Confederacion == confederacion).ToList();
    }

    public IEnumerable<Equipo> ObtenerTodos()
    {
        return _context.equipos.ToList();
    }

    public bool Existe(string nombre)
    {
        return _context.equipos.Any(e =>
            e.Nombre.ToLower() == nombre.ToLower());
    }

    public void Actualizar(string nombreActual, Equipo equipoActualizado)
    {
        if (equipoActualizado is null)
            throw new ArgumentNullException(nameof(equipoActualizado));
        
        if (!nombreActual.Equals(equipoActualizado.Nombre, StringComparison.OrdinalIgnoreCase)
            && Existe(equipoActualizado.Nombre))
            throw new InvalidOperationException($"Ya existe un equipo con el nombre {equipoActualizado.Nombre}.");
        
        var equipoExistente = Obtener(nombreActual);

        if (equipoExistente is null)
            throw new InvalidOperationException($"No existe un equipo con el nombre {nombreActual}.");


        equipoExistente.Nombre = equipoActualizado.Nombre;
        equipoExistente.RankingFifa = equipoActualizado.RankingFifa;
        equipoExistente.RankingFifaInicial = equipoActualizado.RankingFifaInicial;
        equipoExistente.Confederacion = equipoActualizado.Confederacion;
        equipoExistente.Bandera = equipoActualizado.Bandera;
        _context.SaveChanges();
    }

    public void Eliminar(string nombre)
    {
        var equipo = Obtener(nombre);

        if (equipo is null)
            throw new InvalidOperationException($"No existe un equipo con el nombre {nombre}.");

        _context.equipos.Remove(equipo);
        _context.SaveChanges();
    }
}
