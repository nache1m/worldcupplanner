using Dominio;

namespace InterfazUsuario;

public record PasoSorteo(
    string Equipo,
    Confederacion Confederacion,
    int Bombo,
    Grupos Grupo,
    IReadOnlyList<Grupos> Descartados,
    string Explicacion);

/// <summary>Reconstruye el orden del sorteo a partir del fixture ya generado; no decide nada.</summary>
public static class SecuenciaSorteo
{
    private const int Bombos = 4;

    public static List<PasoSorteo> Construir(IReadOnlyCollection<Grupo> grupos, IReadOnlyCollection<Partido> partidos)
    {
        var ubicados = grupos
            .SelectMany(g => g.Equipos.Select(e => (Equipo: e, Grupo: g.Nombre, Bombo: BomboDe(e, g.Nombre, partidos))))
            .ToList();

        var pasos = new List<PasoSorteo>();
        for (var bombo = 0; bombo < Bombos; bombo++)
        {
            var delBombo = ubicados.Where(u => u.Bombo == bombo)
                .OrderByDescending(u => u.Equipo.RankingFifaInicial).ThenBy(u => u.Grupo).ToList();

            for (var i = 0; i < delBombo.Count; i++)
            {
                var (equipo, grupo, _) = delBombo[i];
                var descartados = delBombo.Skip(i + 1).Select(u => u.Grupo)
                    .Where(g => ubicados.Count(u => u.Grupo == g && u.Bombo < bombo &&
                                                    u.Equipo.Confederacion == equipo.Confederacion) >= Cupo(equipo))
                    .Order().ToList();
                pasos.Add(new PasoSorteo(equipo.Nombre, equipo.Confederacion, bombo, grupo, descartados,
                    Explicar(equipo, descartados)));
            }
        }

        return pasos;
    }

    // ServicioFixture arma cada grupo en orden de bombo y con eso reparte la localía:
    // el del bombo 1 es local tres veces, el del 2 dos, el del 3 una y el del 4 ninguna.
    private static int BomboDe(Equipo equipo, Grupos grupo, IEnumerable<Partido> partidos) =>
        Bombos - 1 - partidos.Count(p => p.Fase == null && p.Grupo == grupo && p.EquipoLocal.Id == equipo.Id);

    // Misma regla que ServicioFixture.PuedeAgregarAlGrupo, que es privada.
    private static int Cupo(Equipo equipo) => equipo.Confederacion == Confederacion.UEFA ? 2 : 1;

    private static string Explicar(Equipo equipo, List<Grupos> descartados)
    {
        if (descartados.Count == 0) return "";
        var ocupado = equipo.Confederacion == Confederacion.UEFA ? "dos de UEFA" : $"uno de {equipo.Confederacion}";
        if (descartados.Count == 1) return $"No puede ir al {descartados[0]}: ya tiene {ocupado}.";
        var lista = string.Join(", ", descartados.SkipLast(1)) + " ni " + descartados[^1];
        return $"No puede ir a {lista}: ya tienen {ocupado}.";
    }
}
