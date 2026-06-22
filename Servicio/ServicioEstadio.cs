using Dominio;
using Dtos;
using Repositorio.Interfaces;
using Servicio.Interfaces;

namespace Servicio;

public class ServicioEstadio: IServicioEstadio
{
    private readonly IRepositorioEstadio _repositorioEstadio;
    private readonly IServicioLogs? _servicioLogs;
    private readonly IServicioUsuario? _servicioUsuario;

    public ServicioEstadio(IRepositorioEstadio repositorioEstadio, IServicioLogs? servicioLogs = null, IServicioUsuario? servicioUsuario = null)
    {
        _repositorioEstadio = repositorioEstadio;
        _servicioLogs = servicioLogs;
        _servicioUsuario = servicioUsuario;
    }

    public void RegistrarEstadio(EstadioDto estadioDto)
    {
        if (estadioDto is null)
            throw new ArgumentNullException(nameof(estadioDto));

        var estadio = AEntidad(estadioDto);
        _repositorioEstadio.Agregar(estadio);
        _servicioLogs?.RegistrarAccion("RegistrarEstadio", $"Estadio: {estadio.Nombre}", _servicioUsuario?.ObtenerUsuarioLogeado());
    }

    private static Estadio AEntidad(EstadioDto dto)
    {
        return new Estadio(dto.Nombre, dto.Ciudad, dto.Capacidad, dto.Descripcion);
    }

    public Estadio? ObtenerEstadioPorNombre(string nombre)
    {
        return _repositorioEstadio.Obtener(nombre);
    }

    public IEnumerable<Estadio> ObtenerEstadios()
    {
        return _repositorioEstadio.ObtenerTodos();
    }

    public void EliminarEstadio(string nombre)
    {
        _repositorioEstadio.Eliminar(nombre);
        _servicioLogs?.RegistrarAccion("EliminarEstadio", $"Estadio eliminado: {nombre}", _servicioUsuario?.ObtenerUsuarioLogeado());
    }
}
