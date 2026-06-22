using Dominio;
using Microsoft.EntityFrameworkCore;
using Repositorio.DataAccess;
using Repositorio.Interfaces;

namespace Repositorio;

public class RepositorioPartido : IRepositorioPartido
{
    private readonly SqlContext _context;

    public RepositorioPartido(SqlContext context)
    {
        _context = context;
    }
    
    public void Agregar(Partido partido)
    {
        if (partido is null)
            throw new ArgumentNullException(nameof(partido));

        AdjuntarRelaciones(partido);
        _context.partidos.Add(partido);
        _context.SaveChanges();
    }

    public Partido? Obtener(int id)
    {
        return ConsultaConRelaciones().FirstOrDefault(p => p.Id == id);
    }

    public IEnumerable<Partido> ObtenerPorGrupo(Grupos grupo)
    {
        return ConsultaConRelaciones()
            .Where(p => p.Grupo == grupo)
            .ToList();
    }

    public IEnumerable<Partido> ObtenerTodos()
    {
        return ConsultaConRelaciones().ToList();
    }

    public IEnumerable<Partido> ObtenerPorRangoFecha(DateTime desde, DateTime hasta)
    {
        // Devuelve partidos cuya Fecha está en el rango (inclusive) y que ya fueron jugados (resultado disponible)
        return ConsultaConRelaciones()
            .Where(p => p.Fecha >= desde && p.Fecha <= hasta && p.GolesLocal != null && p.GolesVisitante != null)
            .OrderBy(p => p.Fecha)
            .ToList();
    }

    public bool Existe(int id)
    {
        return _context.partidos.Any(p => p.Id == id);
    }
    
    public void ActualizarPartido(Partido partidoActualizado)
    {
        if (partidoActualizado is null)
            throw new ArgumentNullException(nameof(partidoActualizado));

        var partido = Obtener(partidoActualizado.Id);

        if (partido is null)
            throw new InvalidOperationException($"No existe un partido con el id {partidoActualizado.Id}.");
        
        partido.Fecha = partidoActualizado.Fecha;
        partido.Estadio = ObtenerEntidadAdministrada(partidoActualizado.Estadio);
        partido.EquipoLocal = ObtenerEntidadAdministrada(partidoActualizado.EquipoLocal);
        partido.EquipoVisitante = ObtenerEntidadAdministrada(partidoActualizado.EquipoVisitante);
        partido.Grupo = partidoActualizado.Grupo;
        partido.Fase = partidoActualizado.Fase;
        partido.Etiqueta = partidoActualizado.Etiqueta;
        partido.GolesLocal = partidoActualizado.GolesLocal;
        partido.GolesVisitante = partidoActualizado.GolesVisitante;
        partido.DefinicionPenales = partidoActualizado.DefinicionPenales;
        partido.Vencedor = partidoActualizado.Vencedor is null
            ? null
            : ObtenerEntidadAdministrada(partidoActualizado.Vencedor);
        partido.RegistrarTarjetas(
            partidoActualizado.AmarillasLocal,
            partidoActualizado.RojasLocal,
            partidoActualizado.AmarillasVisitante,
            partidoActualizado.RojasVisitante);

        _context.SaveChanges();
    }

    public void Eliminar(int id)
    {
        var partido = Obtener(id);
        if (partido is null)
            throw new InvalidOperationException($"No existe un partido con el id {id}.");

        _context.partidos.Remove(partido);
        _context.SaveChanges();
    }

    public void EliminarTodos()
    {
        _context.partidos.RemoveRange(_context.partidos);
        _context.SaveChanges();
    }

    private IQueryable<Partido> ConsultaConRelaciones()
    {
        return _context.partidos
            .Include(p => p.Estadio)
            .Include(p => p.EquipoLocal)
            .Include(p => p.EquipoVisitante)
            .Include(p => p.Vencedor);
    }

    private void AdjuntarRelaciones(Partido partido)
    {
        partido.Estadio = ObtenerEntidadAdministrada(partido.Estadio);
        partido.EquipoLocal = ObtenerEntidadAdministrada(partido.EquipoLocal);
        partido.EquipoVisitante = ObtenerEntidadAdministrada(partido.EquipoVisitante);

        if (partido.Vencedor is not null)
            partido.Vencedor = ObtenerEntidadAdministrada(partido.Vencedor);
    }

    private T ObtenerEntidadAdministrada<T>(T entidad) where T : class
    {
        var entry = _context.Entry(entidad);
        if (entry.State != EntityState.Detached)
            return entidad;

        var key = _context.Model.FindEntityType(typeof(T))?.FindPrimaryKey();
        if (key is null || key.Properties.Count != 1)
            throw new InvalidOperationException($"No se pudo obtener la clave primaria de {typeof(T).Name}.");

        var keyProperty = key.Properties[0].PropertyInfo
            ?? throw new InvalidOperationException($"No se pudo obtener la propiedad clave de {typeof(T).Name}.");

        var id = keyProperty.GetValue(entidad);
        if (id is null || id.Equals(0))
            return entidad;

        var administrada = _context.Find<T>(id);
        if (administrada is not null)
            return administrada;

        _context.Attach(entidad);
        return entidad;
    }
}
