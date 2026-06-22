using Dominio;
using Dtos;
using Repositorio.Interfaces;
using Servicio.Interfaces;

namespace Servicio;

public class ServicioCruces
{
    private readonly IRepositorioGrupo _repoGrupo;
    private readonly IRepositorioPartido _repoPartido;
    private readonly IRepositorioEstadio _repoEstadio;
    private readonly ServicioEstadisticas _servicioEstadisticas;
    private readonly IServicioLogs _servicioLogs;
    private readonly IServicioUsuario _servicioUsuario;
    private readonly ServicioSimulacion _servicioSimulacion;

    private int _semilla;
    private Random _rnd = new();

    private const int MejoresPrimeros = 8;
    private const int TercerosSeleccionados = 8;
    private const int MejoresSegundos = 8;

    private const int MaxPartidosPorDia = 3;
    private const int HoraInicio = 14;
    private const int SeparacionHoras = 4;
    private const int DiasEntreRondas = 3;

    public ServicioCruces(
        IRepositorioGrupo repoGrupo,
        IRepositorioPartido repoPartido,
        IRepositorioEstadio repoEstadio,
        ServicioEstadisticas servicioEstadisticas,
        IServicioLogs servicioLogs,
        IServicioUsuario servicioUsuario,
        ServicioSimulacion servicioSimulacion)
    {
        _repoGrupo = repoGrupo;
        _repoPartido = repoPartido;
        _repoEstadio = repoEstadio;
        _servicioEstadisticas = servicioEstadisticas;
        _servicioLogs = servicioLogs;
        _servicioUsuario = servicioUsuario;
        _servicioSimulacion = servicioSimulacion;
    }

    public void SimularTorneo(int semilla)
    {
        _semilla = semilla;
        _servicioSimulacion.SimularResultados(_semilla);

        while (HaySiguienteRondaPorGenerar())
        {
            GenerarCruces(_semilla);
            _servicioSimulacion.SimularResultados(_semilla);
        }
    }

    public void GenerarCruces(int semilla)
    {
        var partidos = _repoPartido.ObtenerTodos().ToList();

        if (partidos.All(p => p.Fase != Fase.Dieciseisavos))
        {
            if (semilla != 0) _semilla = semilla;
            _rnd = new Random(_semilla);
            GenerarDieciseisavos();
        }
        else if (PuedeGenerar(partidos, Fase.Dieciseisavos, Fase.Octavos))
            GenerarOctavos();
        else if (PuedeGenerar(partidos, Fase.Octavos, Fase.Cuartos))
            GenerarCuartos();
        else if (PuedeGenerar(partidos, Fase.Cuartos, Fase.Semifinal))
            GenerarSemifinales();
        else if (PuedeGenerar(partidos, Fase.Semifinal, Fase.Final))
            GenerarFinalYTercerPuesto();
    }


    public bool HayCrucesGenerados()
    {
        return _repoPartido.ObtenerTodos().Any(p => p.Fase != null);
    }

    public bool HaySiguienteRondaPorGenerar()
    {
        var partidos = _repoPartido.ObtenerTodos().ToList();

        if (!partidos.Any()) return false;
        if (partidos.Any(p => p.Fase == Fase.Final)) return false;

        if (partidos.All(p => p.Fase == null))
            return partidos.All(p => p.Jugado);

        var ultimaFaseCreada = partidos.Where(p => p.Fase != null).Max(p => p.Fase!.Value);
        return partidos.Where(p => p.Fase == ultimaFaseCreada).All(p => p.Jugado);
    }

    public IEnumerable<Partido> ObtenerCrucesPorFase(Fase fase)
    {
        return _repoPartido.ObtenerTodos().Where(p => p.Fase == fase);
    }

    public bool PuedeEditarse(Partido partido)
    {
        var todos = _repoPartido.ObtenerTodos().ToList();
        if (todos.All(p => p.Fase == null)) return partido.Fase == null;

        var ultimaFase = todos.Where(p => p.Fase != null).Max(p => p.Fase!.Value);
        if (ultimaFase == Fase.Final)
            return partido.Fase == Fase.Final || partido.Fase == Fase.TercerPuesto;

        return partido.Fase == ultimaFase;
    }

    private static bool PuedeGenerar(List<Partido> partidos, Fase faseAnterior, Fase faseSiguiente)
    {
        var partidosFaseAnterior = partidos.Where(p => p.Fase == faseAnterior).ToList();
        var partidosFaseSiguiente = partidos.Where(p => p.Fase == faseSiguiente).ToList();

        return !partidosFaseSiguiente.Any() && partidosFaseAnterior.Any() && partidosFaseAnterior.All(p => p.Jugado);
    }

    private void GenerarDieciseisavos()
    {
        ValidarFaseDeGruposCompleta();
        EliminarPartidosSegundaFase();

        var (primeros, segundos, terceros) = ObtenerClasificados();
        var emparejamientos = GenerarEmparejamientosDieciseisavos(primeros, segundos, terceros);

        PersistirPartidos(emparejamientos, Fase.Dieciseisavos);

        RegistrarLogFase(Fase.Dieciseisavos);
    }

    private void GenerarOctavos()
    {
        var dieciseisavos = ObtenerPorFase(Fase.Dieciseisavos);
        var emparejamientos = new List<(Equipo Local, Equipo Visitante, string Etiqueta)>();

        for (int i = 1; i <= 8; i++)
        {
            var a = dieciseisavos.First(p => p.Etiqueta == $"A{i}");
            var b = dieciseisavos.First(p => p.Etiqueta == $"B{i}");
            emparejamientos.Add((a.Vencedor!, b.Vencedor!, $"C{i}"));
        }

        PersistirPartidos(emparejamientos, Fase.Octavos);
        RegistrarLogFase(Fase.Octavos);
    }

    private void GenerarCuartos()
    {
        var octavos = ObtenerPorFase(Fase.Octavos);
        var emparejamientos = new List<(Equipo Local, Equipo Visitante, string Etiqueta)>();

        for (int i = 0; i < 4; i++)
        {
            var c1 = octavos.First(p => p.Etiqueta == $"C{i * 2 + 1}");
            var c2 = octavos.First(p => p.Etiqueta == $"C{i * 2 + 2}");
            emparejamientos.Add((c1.Vencedor!, c2.Vencedor!, $"D{i + 1}"));
        }

        PersistirPartidos(emparejamientos, Fase.Cuartos);
        RegistrarLogFase(Fase.Cuartos);
    }

    private void GenerarSemifinales()
    {
        var cuartos = ObtenerPorFase(Fase.Cuartos);
        var d1 = cuartos.First(p => p.Etiqueta == "D1");
        var d2 = cuartos.First(p => p.Etiqueta == "D2");
        var d3 = cuartos.First(p => p.Etiqueta == "D3");
        var d4 = cuartos.First(p => p.Etiqueta == "D4");

        var emparejamientos = new List<(Equipo Local, Equipo Visitante, string Etiqueta)>
        {
            (d1.Vencedor!, d2.Vencedor!, "S1"),
            (d3.Vencedor!, d4.Vencedor!, "S2"),
        };

        PersistirPartidos(emparejamientos, Fase.Semifinal);
        RegistrarLogFase(Fase.Semifinal);
    }

    private void GenerarFinalYTercerPuesto()
    {
        var semifinales = ObtenerPorFase(Fase.Semifinal);
        var s1 = semifinales.First(p => p.Etiqueta == "S1");
        var s2 = semifinales.First(p => p.Etiqueta == "S2");

        var perdedorS1 = s1.Vencedor == s1.EquipoLocal ? s1.EquipoVisitante : s1.EquipoLocal;
        var perdedorS2 = s2.Vencedor == s2.EquipoLocal ? s2.EquipoVisitante : s2.EquipoLocal;

        var fechaBase = CalcularFechaBase(Fase.TercerPuesto);
        var estadios = _repoEstadio.ObtenerTodos().OrderBy(e => e.NombreNormalizado).ToList();

        var horaTercerPuesto = fechaBase.AddHours(HoraInicio);
        var horaFinal = fechaBase.AddHours(HoraInicio + SeparacionHoras);

        _repoPartido.Agregar(new Partido(horaTercerPuesto, estadios[0],
            perdedorS1, perdedorS2, fase: Fase.TercerPuesto, etiqueta: "3ro"));
        _repoPartido.Agregar(new Partido(horaFinal, estadios[1 % estadios.Count],
            s1.Vencedor!, s2.Vencedor!, fase: Fase.Final, etiqueta: "Final"));
        RegistrarLogFase(Fase.Final);
    }

    private List<(Equipo Local, Equipo Visitante, string Etiqueta)> GenerarEmparejamientosDieciseisavos(
        List<Clasificado> primeros, List<Clasificado> segundos, List<Clasificado> terceros)
    {
        var primerosOrdenados = OrdenarPorEstadisticas(primeros);
        var segundosOrdenados = OrdenarPorEstadisticas(segundos);
        var tercerosOrdenados = SeleccionarMejoresTerceros(terceros);

        var mejoresPrimeros = Desempatar(primerosOrdenados.Take(MejoresPrimeros).ToList());
        var peoresPrimeros = Desempatar(primerosOrdenados.Skip(MejoresPrimeros).ToList());

        var mejoresSegundos = Desempatar(segundosOrdenados.Take(MejoresSegundos).ToList());
        var peoresSegundos = Desempatar(segundosOrdenados.Skip(MejoresSegundos).ToList());

        var mejoresTerceros = Desempatar(tercerosOrdenados);

        var crucesIzquierda = Emparejar(mejoresPrimeros, mejoresTerceros, "A");
        var crucesDerecha = Emparejar(peoresPrimeros, peoresSegundos, "B")
            .Concat(EmparejarMismaLista(mejoresSegundos, "B")).ToList();

        return crucesIzquierda.Concat(crucesDerecha).ToList();
    }

    private void PersistirPartidos(List<(Equipo Local, Equipo Visitante, string Etiqueta)> emparejamientos, Fase fase)
    {
        var estadios = _repoEstadio.ObtenerTodos().OrderBy(e => e.NombreNormalizado).ToList();
        var fechaBase = CalcularFechaBase(fase);

        for (int i = 0; i < emparejamientos.Count; i++)
        {
            var (local, visitante, etiqueta) = emparejamientos[i];
            var fecha = CalcularFecha(fechaBase, i, estadios.Count);
            var estadio = estadios[i % estadios.Count];
            _repoPartido.Agregar(new Partido(fecha, estadio, local, visitante, fase: fase, etiqueta: etiqueta));
        }
    }

    private DateTime CalcularFechaBase(Fase fase)
    {
        Fase? faseAnterior = fase == Fase.Dieciseisavos ? null : fase - 1;

        return _repoPartido.ObtenerTodos()
            .Where(p => p.Fase == faseAnterior)
            .Max(p => p.Fecha)
            .Date.AddDays(DiasEntreRondas);
    }

    private List<Partido> ObtenerPorFase(Fase fase)
    {
        return _repoPartido.ObtenerTodos().Where(p => p.Fase == fase).ToList();
    }

    private static DateTime CalcularFecha(DateTime fechaBase, int indice, int numEstadios)
    {
        int partidosPorDia = numEstadios * MaxPartidosPorDia;
        int dia = indice / partidosPorDia;
        int matchEnDia = indice % partidosPorDia;
        int slot = matchEnDia / numEstadios;
        return fechaBase.AddDays(dia).AddHours(HoraInicio + slot * SeparacionHoras);
    }

    private void ValidarFaseDeGruposCompleta()
    {
        foreach (var grupo in _repoGrupo.ObtenerTodos())
        {
            var partidos = _repoPartido.ObtenerPorGrupo(grupo.Nombre);
            if (!partidos.Any() || partidos.Any(p => !p.Jugado))
                throw new InvalidOperationException(
                    "Todos los partidos de la fase de grupos deben estar jugados para generar los cruces.");
        }
    }

    private void EliminarPartidosSegundaFase()
    {
        var segundaFase = _repoPartido.ObtenerTodos().Where(p => p.Fase != null).ToList();
        foreach (var p in segundaFase)
            _repoPartido.Eliminar(p.Id);
    }

    private (List<Clasificado> primeros, List<Clasificado> segundos, List<Clasificado> terceros) ObtenerClasificados()
    {
        var primeros = new List<Clasificado>();
        var segundos = new List<Clasificado>();
        var terceros = new List<Clasificado>();

        foreach (var grupo in _repoGrupo.ObtenerTodos())
        {
            var clasificacion = ObtenerClasificadosGrupo(grupo);
            primeros.Add(clasificacion[0]);
            segundos.Add(clasificacion[1]);
            terceros.Add(clasificacion[2]);
        }

        return (primeros, segundos, terceros);
    }

    private List<Clasificado> ObtenerClasificadosGrupo(Grupo grupo)
    {
        var equiposConStats = grupo.Equipos
            .Select(e => new Clasificado(e, grupo.Nombre,
                _servicioEstadisticas.ObtenerEstadisticas(e, grupo.Nombre)))
            .ToList();

        return OrdenarPorEstadisticas(equiposConStats);
    }

    private List<Clasificado> OrdenarPorEstadisticas(List<Clasificado> lista)
    {
        return lista
            .GroupBy(x => (x.Stats.Puntos, x.Stats.DiferenciaGoles, x.Stats.GolesFavor))
            .OrderByDescending(g => g.Key.Puntos)
            .ThenByDescending(g => g.Key.DiferenciaGoles)
            .ThenByDescending(g => g.Key.GolesFavor)
            .SelectMany(g => Desempatar(g.ToList()))
            .ToList();
    }

    private List<Clasificado> SeleccionarMejoresTerceros(List<Clasificado> terceros)
    {
        return OrdenarPorEstadisticas(terceros).Take(TercerosSeleccionados).ToList();
    }

    private List<Clasificado> Desempatar(List<Clasificado> lista)
    {
        var copia = lista.ToList();
        for (int i = copia.Count - 1; i > 0; i--)
        {
            int j = _rnd.Next(i + 1);
            (copia[i], copia[j]) = (copia[j], copia[i]);
        }

        return copia;
    }

    private static List<(Equipo Local, Equipo Visitante, string Etiqueta)> Emparejar(
        List<Clasificado> listaLocales, List<Clasificado> listaVisitantes, string prefijoEtiqueta)
    {
        var resultado = new List<(Equipo, Equipo, string)>();
        var visitantesDisponibles = listaVisitantes.ToList();
        int numeroEtiqueta = 1;

        foreach (var local in listaLocales)
        {
            var visitante = visitantesDisponibles.FirstOrDefault(v => v.Grupo != local.Grupo)
                            ?? visitantesDisponibles.First();
            visitantesDisponibles.Remove(visitante);

            resultado.Add((local.Equipo, visitante.Equipo, $"{prefijoEtiqueta}{numeroEtiqueta}"));
            numeroEtiqueta++;
        }

        return resultado;
    }

    private static List<(Equipo Local, Equipo Visitante, string Etiqueta)> EmparejarMismaLista(
        List<Clasificado> lista, string prefijoEtiqueta)
    {
        var resultado = new List<(Equipo, Equipo, string)>();
        var equiposDisponibles = lista.ToList();
        int numeroEtiqueta = 5;

        while (equiposDisponibles.Count >= 2)
        {
            var local = equiposDisponibles[0];
            equiposDisponibles.RemoveAt(0);

            var visitante = equiposDisponibles.FirstOrDefault(v => v.Grupo != local.Grupo)
                            ?? equiposDisponibles.First();
            equiposDisponibles.Remove(visitante);

            resultado.Add((local.Equipo, visitante.Equipo, $"{prefijoEtiqueta}{numeroEtiqueta}"));
            numeroEtiqueta++;
        }

        return resultado;
    }


    private void RegistrarLogFase(Fase fase)
    {
        _servicioLogs.RegistrarAccion($"Generar{fase}", $"Semilla: {_semilla}",
            _servicioUsuario.ObtenerUsuarioLogeado());
    }

    private record Clasificado(Equipo Equipo, Grupos Grupo, EstadisticasDto Stats);
}