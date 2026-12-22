using Dominio;
using Repositorio.DataAccess;
using Repositorio.Interfaces;

namespace Repositorio;

public class RepositorioNotificacion : IRepositorioNotificacion
{
    private readonly SqlContext _context;
    
    public RepositorioNotificacion(SqlContext context)
    {
        _context = context;
    }

    public void Agregar(Notificacion notificacion)
    {
        if (notificacion is null)
            throw new ArgumentNullException(nameof(notificacion));

        _context.notificaciones.Add(notificacion);
        _context.SaveChanges();
    }

    public Notificacion? Obtener(int id)
    {
        return _context.notificaciones.FirstOrDefault(n => n.Id == id);
    }

    public IEnumerable<Notificacion> ObtenerTodas()
    {
        return _context.notificaciones
            .AsEnumerable() // En SQL, ordenar textos sin límite de largo puede esperar memoria hasta 25 segundos.
            .OrderByDescending(n => n.FechaCreacion)
            .ToList();
    }

    public void Actualizar(Notificacion notificacion)
    {
        if (notificacion is null)
            throw new ArgumentNullException(nameof(notificacion));

        var existente = Obtener(notificacion.Id);
        if (existente is null)
            throw new InvalidOperationException($"No existe una notificacion con el id {notificacion.Id}.");

        existente.Leida = notificacion.Leida;
        existente.Mensaje = notificacion.Mensaje;
        existente.PartidoId = notificacion.PartidoId;
        existente.FechaCreacion = notificacion.FechaCreacion;

        _context.SaveChanges();
    }
}
