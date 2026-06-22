using Dominio;

namespace Dtos;

public class NotificacionDto
{
    public int Id { get; set; }
    public int PartidoId { get; set; }
    public string Mensaje { get; set; }
    public DateTime FechaCreacion { get; set; }
    public bool Leida { get; set; }

    public NotificacionDto(int id, int partidoId, string mensaje, DateTime fechaCreacion, bool leida)
    {
        Id = id;
        PartidoId = partidoId;
        Mensaje = mensaje;
        FechaCreacion = fechaCreacion;
        Leida = leida;
    }

    public static NotificacionDto DesdeEntidad(Notificacion notificacion)
    {
        return new NotificacionDto(
            notificacion.Id,
            notificacion.PartidoId,
            notificacion.Mensaje,
            notificacion.FechaCreacion,
            notificacion.Leida);
    }
}
