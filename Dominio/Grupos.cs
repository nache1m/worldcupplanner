namespace Dominio;

public class Grupo
{
    public int Id { get; set; }
    public Grupos Nombre { get; set; } // El Enum A, B, C...
    public List<Equipo> Equipos { get; set; } = new List<Equipo>();

    private Grupo() { }

    public Grupo(Grupos nombre)
    {
        Nombre = nombre;
    }
}
public enum Grupos { A, B, C, D, E, F, G, H, I, J, K, L }
