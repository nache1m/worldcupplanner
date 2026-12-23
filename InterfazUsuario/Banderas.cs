using Dominio;

namespace InterfazUsuario;

/// <summary>Banderas de las 48 selecciones, tomadas de flag-icons (MIT). La que se suba a mano tiene prioridad.</summary>
public static class Banderas
{
    private static readonly Dictionary<string, string> Codigos = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Arabia Saudita"] = "sa", ["Australia"] = "au", ["Catar"] = "qa", ["Corea del Sur"] = "kr",
        ["Irán"] = "ir", ["Japón"] = "jp", ["Jordania"] = "jo", ["Uzbekistán"] = "uz",
        ["Argelia"] = "dz", ["Cabo Verde"] = "cv", ["Costa de Marfil"] = "ci", ["Egipto"] = "eg", ["Ghana"] = "gh",
        ["Marruecos"] = "ma", ["Senegal"] = "sn", ["Sudáfrica"] = "za", ["Túnez"] = "tn",
        ["Canadá"] = "ca", ["Curazao"] = "cw", ["Estados Unidos"] = "us", ["Haití"] = "ht",
        ["Jamaica"] = "jm", ["México"] = "mx", ["Panamá"] = "pa",
        ["Argentina"] = "ar", ["Bolivia"] = "bo", ["Brasil"] = "br", ["Colombia"] = "co",
        ["Ecuador"] = "ec", ["Paraguay"] = "py", ["Uruguay"] = "uy", ["Nueva Zelanda"] = "nz",
        ["Alemania"] = "de", ["Austria"] = "at", ["Bélgica"] = "be", ["Bosnia y Herzegovina"] = "ba",
        ["Chequia"] = "cz", ["Croacia"] = "hr", ["Escocia"] = "gb-sct", ["España"] = "es",
        ["Francia"] = "fr", ["Inglaterra"] = "gb-eng", ["Noruega"] = "no", ["Países Bajos"] = "nl",
        ["Portugal"] = "pt", ["Suecia"] = "se", ["Suiza"] = "ch", ["Turquía"] = "tr"
    };

    public static string? De(Equipo equipo) =>
        !string.IsNullOrWhiteSpace(equipo.Bandera) ? equipo.Bandera
        : Codigos.TryGetValue(equipo.Nombre, out var codigo) ? $"banderas/{codigo}.svg" : null;
}
