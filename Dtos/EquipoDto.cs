using Dominio;

namespace Dtos;

public class EquipoDto
{
    public string Nombre { get; }
    public Confederacion Confederacion { get; }
    public int RankingFifa { get; }
    public string? Bandera { get; }

    public EquipoDto(string nombre, Confederacion confederacion, int rankingFifa, string? bandera = null)
    {
        Nombre = nombre;
        Confederacion = confederacion;
        RankingFifa = rankingFifa;
        Bandera = bandera;
    }

}