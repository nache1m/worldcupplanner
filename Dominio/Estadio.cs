using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Dominio;

public class Estadio
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Ciudad { get; set; }
    public int Capacidad { get; set; }
    public string? Descripcion { get; set; }

    public string NombreNormalizado
    {
        get
        {
            var sinAcentos = Nombre.Normalize(NormalizationForm.FormD)
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                .ToArray();
            return Regex.Replace(new string(sinAcentos).ToLower(), @"[^a-z0-9]+", " ").Trim();
        }
    }

    public Estadio()
    {
        
    }

    public Estadio(string nombre, string ciudad, int capacidad, string? descripcion = null)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre no puede estar vacío.");

        if (nombre.Length > 80)
            throw new ArgumentException("El nombre no puede superar los 80 caracteres.");

        if (string.IsNullOrWhiteSpace(ciudad))
            throw new ArgumentException("La ciudad no puede estar vacía.");

        if (ciudad.Length > 60)
            throw new ArgumentException("La ciudad no puede superar los 60 caracteres.");

        if (capacidad < 20000)
            throw new ArgumentException("La capacidad mínima permitida es de 20.000 espectadores.");

        if (descripcion != null && descripcion.Length > 400)
            throw new ArgumentException("La descripción no puede superar los 400 caracteres.");

        Nombre = nombre;
        Ciudad = ciudad;
        Capacidad = capacidad;
        Descripcion = descripcion;
    }
}