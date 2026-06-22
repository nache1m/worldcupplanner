using Dominio;

namespace Dtos;

public class EstadioDto
{
    public string Nombre { get; }
    public string Ciudad { get; }
    public int Capacidad { get; }
    public string? Descripcion { get; }

    public EstadioDto(string nombre, string ciudad, int capacidad, string? descripcion = null)
    {
        Nombre = nombre;
        Ciudad = ciudad;
        Capacidad = capacidad;
        Descripcion = descripcion;
    }

}