using Dominio;
using Dtos;
using InterfazUsuario.Data;
using Servicio.Interfaces;

namespace InterfazUsuario.Controladores;

public class ControladorNotificacion
{
    private readonly IServicioNotificacion _servicioNotificacion;
    private readonly LogicaSesion _sesion;

    public ControladorNotificacion(IServicioNotificacion servicioNotificacion, LogicaSesion sesion)
    {
        _servicioNotificacion = servicioNotificacion;
        _sesion = sesion;
    }

    public void NotificarResultadoCargado(Partido partido)
    {
        _servicioNotificacion.NotificarResultadoCargado(partido);
    }

    public IEnumerable<NotificacionDto> ObtenerNotificacionesUsuarioActual()
    {
        var usuario =_sesion.ObtenerUsuarioActual();
        return _servicioNotificacion.ObtenerNotificaciones(usuario.Email);
    }

    public void MarcarComoLeida(int id)
    {
        var usuario = _sesion.ObtenerUsuarioActual();
        _servicioNotificacion.MarcarComoLeida(id, usuario.Email);
    }

    public void MarcarTodasComoLeidas()
    {
        var usuario = _sesion.ObtenerUsuarioActual();
        _servicioNotificacion.MarcarTodasComoLeidas(usuario.Email);
    }
    
    
}
