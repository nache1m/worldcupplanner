using Dominio;

namespace Dtos;

public class PartidoDto
{
    public DateTime Fecha { get; set; }
    public string NombreEstadio { get; set; }
    public string NombreEquipoLocal { get; set; }
    public string NombreEquipoVisitante { get; set; }
    public Grupos? Grupo { get; set; }
    public Fase? Fase { get; set; }
    public string? Etiqueta { get; set; }
    public int? GolesLocal { get; set; }
    public int? GolesVisitante { get; set; }
    public bool DefinicionPenales { get; set; }
    public string? NombreVencedor { get; set; }
    public int AmarillasLocal { get; set; }
    public int RojasLocal { get; set; }
    public int AmarillasVisitante { get; set; }
    public int RojasVisitante { get; set; }

    public PartidoDto(DateTime fecha, string nombreEstadio, string nombreEquipoLocal,
        string nombreEquipoVisitante, Grupos? grupo, Fase? fase = null, string? etiqueta = null,
        int? golesLocal = null, int? golesVisitante = null, bool definicionPenales = false,
        string? nombreVencedor = null, int amarillasLocal = 0, int rojasLocal = 0,
        int amarillasVisitante = 0, int rojasVisitante = 0)
    {
        Fecha = fecha;
        NombreEstadio = nombreEstadio;
        NombreEquipoLocal = nombreEquipoLocal;
        NombreEquipoVisitante = nombreEquipoVisitante;
        Grupo = grupo;
        Fase = fase;
        Etiqueta = etiqueta;
        GolesLocal = golesLocal;
        GolesVisitante = golesVisitante;
        DefinicionPenales = definicionPenales;
        NombreVencedor = nombreVencedor;
        AmarillasLocal = amarillasLocal;
        RojasLocal = rojasLocal;
        AmarillasVisitante = amarillasVisitante;
        RojasVisitante = rojasVisitante;
    }
}
