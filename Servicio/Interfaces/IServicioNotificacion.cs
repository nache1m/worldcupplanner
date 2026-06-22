using Dominio;
using Dtos;

namespace Servicio.Interfaces;

public interface IServicioNotificacion
{
    public void NotificarResultadoCargado(Partido partido);

    public IEnumerable<NotificacionDto> ObtenerNotificaciones(string usuarioEmail);

    public void MarcarComoLeida(int id, string usuarioEmail);

    public void MarcarTodasComoLeidas(string usuarioEmail);
}