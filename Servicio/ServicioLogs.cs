using Dominio;
using Repositorio.Interfaces;
using Servicio.Interfaces;

namespace Servicio;

public class ServicioLogs : IServicioLogs
{
    private readonly IRepositorioLogs _repositorio;

    public ServicioLogs(IRepositorioLogs repositorio)
    {
        _repositorio = repositorio;
    }

    public void RegistrarAccion(string accion, string detalles, Usuario? usuario)
    {
        var usuarioStr = usuario?.Email ?? "system";
        var entry = new Log(accion, detalles, usuarioStr);
        _repositorio.Registrar(entry);
    }

    public IEnumerable<Log> ObtenerLogs() => _repositorio.ObtenerTodos();
}
