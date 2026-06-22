namespace Dominio;

public class Partido
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public Estadio Estadio { get; set; }
    public Equipo EquipoLocal { get; set; }
    public Equipo EquipoVisitante { get; set; }
    public Grupos? Grupo { get; set; }
    public Fase? Fase { get; set; }
    public string? Etiqueta { get; set; }
    public int? GolesLocal { get; set; }
    public int? GolesVisitante { get; set; }
    public bool DefinicionPenales { get; set; }
    public Equipo? Vencedor { get; set; }
    public int AmarillasLocal { get; private set; }
    public int RojasLocal { get; private set; }
    public int AmarillasVisitante { get; private set; }
    public int RojasVisitante { get; private set; }

    public bool Jugado => GolesLocal != null && GolesVisitante != null;

    private Partido() { }

    public void RegistrarTarjetas(int amarillasLocal, int rojasLocal, int amarillasVisitante, int rojasVisitante)
    {
        if (amarillasLocal < 0 || rojasLocal < 0 || amarillasVisitante < 0 || rojasVisitante < 0)
            throw new ArgumentException("La cantidad de tarjetas no puede ser negativa.");

        AmarillasLocal = amarillasLocal;
        RojasLocal = rojasLocal;
        AmarillasVisitante = amarillasVisitante;
        RojasVisitante = rojasVisitante;
    }

    public void RegistrarResultado(int? golesLocal, int? golesVisitante, Equipo? vencedorEnPenales = null)
    {
        GolesLocal = golesLocal;
        GolesVisitante = golesVisitante;
        DefinicionPenales = false;
        Vencedor = null;

        if (golesLocal == null || golesVisitante == null) return;

        if (golesLocal > golesVisitante)
        {
            Vencedor = EquipoLocal;
            return;
        }

        if (golesVisitante > golesLocal)
        {
            Vencedor = EquipoVisitante;
            return;
        }

        if (Fase == null) return;

        if (vencedorEnPenales == null)
            throw new ArgumentException("Se requiere indicar el ganador en penales para un empate en eliminatoria.",
                nameof(vencedorEnPenales));

        DefinicionPenales = true;
        Vencedor = vencedorEnPenales;
    }

    public Partido(DateTime fecha, Estadio estadio, Equipo equipoLocal, Equipo equipoVisitante,
        Grupos grupo, int? golesLocal = null, int? golesVisitante = null)
    {
        if (estadio == null)
            throw new ArgumentNullException(nameof(estadio), "El estadio es obligatorio.");

        if (equipoLocal == null)
            throw new ArgumentNullException(nameof(equipoLocal), "El equipo local es obligatorio.");

        if (equipoVisitante == null)
            throw new ArgumentNullException(nameof(equipoVisitante), "El equipo visitante es obligatorio.");

        if (equipoLocal == equipoVisitante)
            throw new ArgumentException("El equipo local y visitante no pueden ser el mismo.");

        if (golesLocal < 0)
            throw new ArgumentException("Los goles del equipo local no pueden ser negativos.");

        if (golesVisitante < 0)
            throw new ArgumentException("Los goles del equipo visitante no pueden ser negativos.", nameof(golesVisitante));

        Fecha = fecha;
        Estadio = estadio;
        Grupo = grupo;
        EquipoLocal = equipoLocal;
        EquipoVisitante = equipoVisitante;
        GolesLocal = golesLocal;
        GolesVisitante = golesVisitante;
        if (golesLocal != null && golesVisitante != null)
            Vencedor = golesLocal > golesVisitante ? equipoLocal
                : golesVisitante > golesLocal ? equipoVisitante
                : null;
    }

    public Partido(DateTime fecha, Estadio estadio, Equipo equipoLocal, Equipo equipoVisitante,
        Fase fase, string etiqueta)
    {
        if (estadio == null)
            throw new ArgumentNullException(nameof(estadio), "El estadio es obligatorio.");

        if (equipoLocal == null)
            throw new ArgumentNullException(nameof(equipoLocal), "El equipo local es obligatorio.");

        if (equipoVisitante == null)
            throw new ArgumentNullException(nameof(equipoVisitante), "El equipo visitante es obligatorio.");

        if (equipoLocal == equipoVisitante)
            throw new ArgumentException("El equipo local y visitante no pueden ser el mismo.", nameof(equipoVisitante));

        Fecha = fecha;
        Estadio = estadio;
        Grupo = null;
        Fase = fase;
        Etiqueta = etiqueta;
        EquipoLocal = equipoLocal;
        EquipoVisitante = equipoVisitante;
    }
}
