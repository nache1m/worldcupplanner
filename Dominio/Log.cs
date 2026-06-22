namespace Dominio;

public class Log
{
    public int Id { get; set; }
    public string Timestamp { get; set; }
    public string Usuario { get; set; }
    public string Accion { get; set; }
    public string Detalles { get; set; }

    public string DisplayTimestamp =>
        DateTime.Parse(Timestamp).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");

    private Log() { }

    public Log(string accion, string detalles, string usuario)
    {
        Timestamp = DateTime.UtcNow.ToString("o");
        Accion = accion;
        Detalles = detalles;
        Usuario = usuario;
    }
}
