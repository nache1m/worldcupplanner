namespace Dominio;

public class Equipo
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public Confederacion Confederacion { get; set; }
    public int RankingFifa { get; set; }
    public int RankingFifaInicial { get; set; }
    public string? Bandera { get; set; }

    private Equipo() { }

    public Equipo(string nombre, Confederacion confederacion, int rankingFifa, string? bandera = null)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if (nombre.Length > 60)
            throw new ArgumentException("El nombre no puede exceder 60 caracteres.");

        if (!Enum.IsDefined(typeof(Confederacion), confederacion))
            throw new ArgumentException("La confederación es obligatoria.");

        if (rankingFifa < 300 || rankingFifa > 2500)
            throw new ArgumentException("El Ranking FIFA debe estar entre 300 y 2500.");

        Nombre = nombre;
        Confederacion = confederacion;
        RankingFifa = rankingFifa;
        RankingFifaInicial = rankingFifa;
        Bandera = bandera;
    }

    public void ActualizarRanking(int nuevoRanking)
    {
        if (nuevoRanking < 300 || nuevoRanking > 2500)
            throw new ArgumentException("El ranking debe estar entre 300 y 2500.");

        RankingFifa = nuevoRanking;
    }
}
