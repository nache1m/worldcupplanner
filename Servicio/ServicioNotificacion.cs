using System.Linq;
using Dominio;
using Dtos;
using Repositorio.Interfaces;
using Servicio.Interfaces;

namespace Servicio;

public class ServicioNotificacion: IServicioNotificacion
{
    private readonly IRepositorioNotificacion _repositorioNotificacion;
    private readonly IRepositorioUsuario _repositorioUsuario;
    private readonly IServicioLogs? _servicioLogs;

    public ServicioNotificacion(IRepositorioNotificacion repositorioNotificacion, IRepositorioUsuario repositorioUsuario, IServicioLogs? servicioLogs = null)
    {
        _repositorioNotificacion = repositorioNotificacion;
        _repositorioUsuario = repositorioUsuario;
        _servicioLogs = servicioLogs;
    }

    public void NotificarResultadoCargado(Partido partido)
    {
        if (partido is null)
            throw new ArgumentNullException(nameof(partido));

        if (!partido.Jugado)
            return;

        _repositorioNotificacion.Agregar(new Notificacion(partido.Id, CrearMensajeResultado(partido)));
    }

    public IEnumerable<NotificacionDto> ObtenerNotificaciones(string usuarioEmail)
    {
        var usuario = _repositorioUsuario.ObtenerPorEmail(usuarioEmail);
        if (usuario is null || !usuario.Roles.HasFlag(Roles.Periodista))
            return Enumerable.Empty<NotificacionDto>();

        var notifs = _repositorioNotificacion.ObtenerTodas().ToList();
        _servicioLogs?.RegistrarAccion("Notificaciones:Obtener", $"Usuario: {usuario.Email}, Count: {notifs.Count}", usuario);

        return notifs.Select(NotificacionDto.DesdeEntidad);
    }

    public void MarcarComoLeida(int id, string usuarioEmail)
    {
        var notificacion = _repositorioNotificacion.Obtener(id);
        if (notificacion is null)
            throw new InvalidOperationException($"No existe una notificacion con el id {id}.");

        var usuario = ObtenerPeriodista(usuarioEmail);

        notificacion.Leida = true;
        _repositorioNotificacion.Actualizar(notificacion);

        _servicioLogs?.RegistrarAccion("Notificaciones:Leer", $"NotificacionId: {id}, PartidoId: {notificacion.PartidoId}", usuario);
    }

    public void MarcarTodasComoLeidas(string usuarioEmail)
    {
        var usuario = ObtenerPeriodista(usuarioEmail);
        var pendientes = _repositorioNotificacion.ObtenerTodas().Where(n => !n.Leida).ToList();
        foreach (var notificacion in pendientes)
        {
            notificacion.Leida = true;
            _repositorioNotificacion.Actualizar(notificacion);
        }

        if (pendientes.Any())
        {
            var ids = string.Join(',', pendientes.Select(p => p.Id));
            _servicioLogs?.RegistrarAccion("Notificaciones:MarcarTodasComoLeidas", $"Usuario: {usuario.Email}, NotificacionIds: {ids}", usuario);
        }
    }

    private Usuario ObtenerPeriodista(string usuarioEmail)
    {
        var usuario = _repositorioUsuario.ObtenerPorEmail(usuarioEmail);
        if (usuario is null || !usuario.Roles.HasFlag(Roles.Periodista))
            throw new UnauthorizedAccessException("Solo un usuario con rol Periodista puede modificar notificaciones.");

        return usuario;
    }

    private static string CrearMensajeResultado(Partido partido)
    {
        var resultado = $"{partido.EquipoLocal.Nombre} {partido.GolesLocal} - {partido.GolesVisitante} {partido.EquipoVisitante.Nombre}";
        if (partido.DefinicionPenales && partido.Vencedor is not null)
            return $"Se cargo el resultado de {resultado}. Ganador por penales: {partido.Vencedor.Nombre}.";

        return $"Se cargo el resultado de {resultado}.";
    }
}
