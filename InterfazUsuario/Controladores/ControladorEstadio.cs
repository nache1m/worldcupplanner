using Dominio;
using Dtos;
using Servicio.Interfaces;

namespace InterfazUsuario.Controladores;

public class ControladorEstadio
{
    private readonly IServicioEstadio _servicioEstadio;

    public ControladorEstadio(IServicioEstadio servicioEstadio)
    {
        _servicioEstadio = servicioEstadio;
    }

    
    public void RegistrarEstadio(EstadioDto estadioDto)
    {
        _servicioEstadio.RegistrarEstadio(estadioDto);
    }

    public Estadio? ObtenerEstadioPorNombre(string nombre)
    {
        return _servicioEstadio.ObtenerEstadioPorNombre(nombre);
    }

    public IEnumerable<Estadio> ObtenerEstadios()
    {
        return _servicioEstadio.ObtenerEstadios();
    }

    public void EliminarEstadio(string nombre)
    {
        _servicioEstadio.EliminarEstadio(nombre);
    }
}