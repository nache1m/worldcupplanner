using Dominio;
using Microsoft.EntityFrameworkCore;
using Repositorio.DataAccess;
using Repositorio.Interfaces;

namespace Repositorio;

public class RepositorioGrupo : IRepositorioGrupo
{
    private readonly SqlContext _context;

    public RepositorioGrupo(SqlContext context)
    {
        _context = context;
    }
    
    public void Agregar(Grupo grupo)
    {
        if (grupo is null)
            throw new ArgumentNullException(nameof(grupo));

        if (Existe(grupo.Nombre))
            throw new InvalidOperationException($"Ya existe un grupo con el nombre {grupo.Nombre}.");

        _context.grupos.Add(grupo);
        _context.SaveChanges();
    }

    public Grupo? Obtener(Grupos nombre)
    {
        return ConsultaConEquipos().FirstOrDefault(g => g.Nombre == nombre);
    }

    public IEnumerable<Grupo> ObtenerTodos()
    {
        return ConsultaConEquipos()
            .OrderBy(g => g.Nombre)
            .ToList();
    }

    public bool Existe(Grupos nombre)
    {
        return _context.grupos.Any(g => g.Nombre == nombre);
    }

    public void Eliminar(Grupos nombre)
    {
        var grupo = Obtener(nombre);

        if (grupo is null)
            throw new InvalidOperationException($"No existe un grupo con el nombre {nombre}.");

        _context.grupos.Remove(grupo);
        _context.SaveChanges();
    }

    public void GuardarCambios()
    {
        _context.SaveChanges();
    }

    private IQueryable<Grupo> ConsultaConEquipos()
    {
        return _context.grupos.Include(g => g.Equipos);
    }
    
}
