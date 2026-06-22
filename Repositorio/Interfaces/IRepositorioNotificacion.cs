using Dominio;

namespace Repositorio.Interfaces;

public interface IRepositorioNotificacion
{
    void Agregar(Notificacion notificacion);
    Notificacion? Obtener(int id);
    IEnumerable<Notificacion> ObtenerTodas();
    void Actualizar(Notificacion notificacion);
}
