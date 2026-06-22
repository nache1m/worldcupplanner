using Dominio;

namespace Repositorio.Interfaces;

public interface IRepositorioLogs
{
    void Registrar(Log entry);
    IEnumerable<Log> ObtenerTodos();
    IEnumerable<Log> ObtenerPorRangoFecha(DateTime desde, DateTime hasta);
}
