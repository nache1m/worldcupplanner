namespace Dominio;

public class Notificacion
{
    public int Id { get; set; }
    public int PartidoId { get; set; }
    public string Mensaje { get; set; }
    public DateTime FechaCreacion { get; set; }
    public bool Leida { get; set; }

    public Notificacion(int partidoId, string mensaje)
    {
        PartidoId = partidoId;
        Mensaje = mensaje;
        FechaCreacion = DateTime.Now;
        Leida = false;
    }
}
