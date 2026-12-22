using Dominio;

namespace InterfazUsuario;

/// <summary>Ordena los cruces para dibujarlos: el ganador del partido i pasa al partido i / 2 de la ronda siguiente.</summary>
public static class RondasLlaves
{
    public const int Final = 4;
    public const int Campeon = 5;

    private static readonly string[][] Etiquetas =
    [
        Enumerable.Range(1, 8).SelectMany(i => new[] { $"A{i}", $"B{i}" }).ToArray(),
        Enumerable.Range(1, 8).Select(i => $"C{i}").ToArray(),
        ["D1", "D2", "D3", "D4"],
        ["S1", "S2"],
        ["Final", "3ro"]
    ];

    public static Partido?[][] Armar(IEnumerable<Partido> partidos)
    {
        var cruces = partidos.Where(p => p.Fase != null).ToList();
        return Etiquetas.Select(ronda => ronda.Select(e => cruces.FirstOrDefault(p => p.Etiqueta == e)).ToArray()).ToArray();
    }

    /// <summary>Los que llegaron a cada instancia: 48, 32, 16, 8, 4 y 2 lugares, con null donde todavía no hay equipo.</summary>
    public static Equipo?[][] Embudo(IEnumerable<Equipo> equipos, Partido?[][] rondas) =>
    [
        Completar(equipos, 48),
        .. rondas.Select((r, i) => Completar(r.Take(16 >> i).SelectMany(p => new[] { p?.EquipoLocal, p?.EquipoVisitante }), 32 >> i))
    ];

    private static Equipo?[] Completar(IEnumerable<Equipo?> equipos, int lugares) =>
        equipos.Concat(Enumerable.Repeat<Equipo?>(null, lugares)).Take(lugares).ToArray();

    /// <summary>Hasta dónde se puede avanzar: -1 sin cruces, 0 a 4 la última ronda armada, 5 con la final jugada.</summary>
    public static int Ultima(Partido?[][] rondas) =>
        rondas[Final][0] is { Jugado: true } ? Campeon : Array.FindLastIndex(rondas, r => r.Any(p => p != null));
}
