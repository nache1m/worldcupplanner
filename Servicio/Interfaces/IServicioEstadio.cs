using Dominio;
using Dtos;

namespace Servicio.Interfaces;

public interface IServicioEstadio
{
    public void RegistrarEstadio(EstadioDto estadioDto);

    public Estadio? ObtenerEstadioPorNombre(string nombre);
    public IEnumerable<Estadio> ObtenerEstadios();

    public void EliminarEstadio(string nombre);
}