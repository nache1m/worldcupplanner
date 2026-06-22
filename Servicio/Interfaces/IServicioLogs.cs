using Dominio;

namespace Servicio.Interfaces;

public interface IServicioLogs
{
    void RegistrarAccion(string accion, string detalles, Usuario? usuario);
    IEnumerable<Log> ObtenerLogs();
}
