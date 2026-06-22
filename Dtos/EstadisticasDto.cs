namespace Dtos;

public class EstadisticasDto
{
    public int PartidosJugados { get; set; }
    public int PartidosGanados { get; set; }
    public int PartidosEmpatados { get; set; }
    public int PartidosPerdidos { get; set; }
    public int GolesFavor { get; set; }
    public int GolesContra { get; set; }

    public int Puntos => PartidosGanados * 3 + PartidosEmpatados;
    public int DiferenciaGoles => GolesFavor - GolesContra;
}