using Dominio;
using Dtos;
using Repositorio.Interfaces;
using Servicio.Interfaces;

namespace Servicio;

public class ServicioFixture
{
    private readonly IRepositorioEquipo _repoEquipo;
    private readonly IRepositorioEstadio _repoEstadio;
    private readonly IRepositorioPartido _repoPartido;
    private readonly IRepositorioGrupo _repoGrupo;
    private readonly IRepositorioParametrosFixture _repoParametros;
    private readonly IEnumerable<IMotorSimulacion> _motores;
    private readonly IServicioLogs _servicioLogs;
    private readonly IServicioUsuario _servicioUsuario;

    private const int EquiposRequeridos = 48;
    private const int EstadiosMinimos = 4;
    private const int CantidadBombos = 4;
    private const int EquiposPorBombo = 12;

    private static readonly (int local, int visitante)[][] EmparejamientosJornada =
    [
        [(0, 3), (1, 2)],
        [(0, 2), (1, 3)],
        [(0, 1), (2, 3)],
    ];

    public ServicioFixture(
        IRepositorioEquipo repoEquipo,
        IRepositorioEstadio repoEstadio,
        IRepositorioPartido repoPartido,
        IRepositorioGrupo repoGrupo,
        IRepositorioParametrosFixture repoParametros,
        IEnumerable<IMotorSimulacion> motores,
        IServicioLogs servicioLogs,
        IServicioUsuario servicioUsuario)
    {
        _repoEquipo = repoEquipo;
        _repoEstadio = repoEstadio;
        _repoPartido = repoPartido;
        _repoGrupo = repoGrupo;
        _repoParametros = repoParametros;
        _motores = motores;
        _servicioLogs = servicioLogs;
        _servicioUsuario = servicioUsuario;
    }

    public IEnumerable<string> ObtenerMotoresDisponibles() => _motores.Select(m => m.Nombre);

    public void GenerarFixture(ParametrosFixtureDto parametros)
    {
        ValidarPrecondiciones(parametros);
        LimpiarEstadoPrevio();

        var ordenados = OrdenarEquipos(parametros.SemillaFixture);
        DistribuirEnGrupos(ordenados);
        _repoGrupo.GuardarCambios();

        var grupos = _repoGrupo.ObtenerTodos().ToList();
        var estadios = OrdenarEstadios();
        var partidos = GenerarCalendario(grupos, parametros, estadios);

        PersistirPartidos(partidos);

        _repoParametros.Guardar(new ParametrosFixture(parametros.SemillaFixture, parametros.FechaInicioTorneo,
            parametros.MaxPartidosPorDia, parametros.SeparacionEntreFechas, parametros.MotorSimulacion));

        _servicioLogs.RegistrarAccion("GenerarFixture",
            $"Semilla: {parametros.SemillaFixture}, Motor de simulación: {parametros.MotorSimulacion}",
            _servicioUsuario.ObtenerUsuarioLogeado());
    }

    public ParametrosFixtureDto ObtenerParametros()
    {
        var parametros = _repoParametros.Obtener();
        return new ParametrosFixtureDto
        {
            SemillaFixture = parametros.SemillaFixture,
            FechaInicioTorneo = parametros.FechaInicioTorneo,
            MaxPartidosPorDia = parametros.MaxPartidosPorDia,
            SeparacionEntreFechas = parametros.SeparacionEntreFechas,
            MotorSimulacion = parametros.MotorSimulacion
        };
    }

    private void ValidarPrecondiciones(ParametrosFixtureDto parametros)
    {
        var cantidadEquipos = _repoEquipo.ObtenerTodos().Count();
        if (cantidadEquipos != EquiposRequeridos)
            throw new InvalidOperationException(
                $"Se requieren exactamente {EquiposRequeridos} equipos. Actualmente hay {cantidadEquipos}.");

        var cantidadEstadios = _repoEstadio.ObtenerTodos().Count();
        if (cantidadEstadios < EstadiosMinimos)
            throw new InvalidOperationException(
                $"Se requieren al menos {EstadiosMinimos} estadios. Actualmente hay {cantidadEstadios}.");

        if (!ObtenerMotoresDisponibles().Contains(parametros.MotorSimulacion))
            throw new InvalidOperationException(
                $"El motor de simulación '{parametros.MotorSimulacion}' no es válido.");
    }

    public void EliminarFixture()
    {
        LimpiarEstadoPrevio();
        _repoParametros.RestablecerDefaults();

        _servicioLogs.RegistrarAccion("EliminarFixture", "Fixture eliminado",
            _servicioUsuario.ObtenerUsuarioLogeado());
    }

    private void LimpiarEstadoPrevio()
    {
        _repoPartido.EliminarTodos();
        foreach (var grupo in _repoGrupo.ObtenerTodos())
            grupo.Equipos.Clear();

        foreach (var equipo in _repoEquipo.ObtenerTodos())
        {
            equipo.ActualizarRanking(equipo.RankingFifaInicial);
            _repoEquipo.Actualizar(equipo.Nombre, equipo);
        }

        _repoGrupo.GuardarCambios();
    }

    private List<Equipo> OrdenarEquipos(int semilla)
    {
        var equiposAgrupadosPorRanking = _repoEquipo.ObtenerTodos()
            .GroupBy(e => e.RankingFifa)
            .OrderByDescending(g => g.Key);

        var numeroAleatorio = new Random(semilla);
        var resultado = new List<Equipo>();

        foreach (var grupo in equiposAgrupadosPorRanking)
        {
            var equipos = grupo.ToList();
            for (int i = equipos.Count - 1; i > 0; i--)
            {
                int j = numeroAleatorio.Next(i + 1);
                (equipos[i], equipos[j]) = (equipos[j], equipos[i]);
            }

            resultado.AddRange(equipos);
        }

        return resultado;
    }

    private void DistribuirEnGrupos(List<Equipo> ordenados)
    {
        var grupos = _repoGrupo.ObtenerTodos().ToList();

        for (int bombo = 0; bombo < CantidadBombos; bombo++)
        {
            var equiposBombo = ordenados.Skip(bombo * EquiposPorBombo).Take(EquiposPorBombo).ToList();
            var gruposSinAsignar = grupos.ToList();
            var asignaciones = new Grupo[EquiposPorBombo];

            for (int posEquipoActual = 0; posEquipoActual < EquiposPorBombo; posEquipoActual++)
                AsignarEquipo(equiposBombo, posEquipoActual, grupos, gruposSinAsignar, asignaciones);
        }
    }

    private void AsignarEquipo(List<Equipo> equiposBombo, int posEquipoActual, List<Grupo> grupos,
        List<Grupo> gruposSinAsignar, Grupo[] asignaciones)
    {
        var equipoActual = equiposBombo[posEquipoActual];
        var grupoCandidato = grupos[posEquipoActual];

        if (gruposSinAsignar.Contains(grupoCandidato) && PuedeAgregarAlGrupo(grupoCandidato, equipoActual))
        {
            grupoCandidato.Equipos.Add(equipoActual);
            gruposSinAsignar.Remove(grupoCandidato);
            asignaciones[posEquipoActual] = grupoCandidato;
            return;
        }

        var grupoAlternativo = gruposSinAsignar.FirstOrDefault(g => PuedeAgregarAlGrupo(g, equipoActual));
        if (grupoAlternativo != null)
        {
            grupoAlternativo.Equipos.Add(equipoActual);
            gruposSinAsignar.Remove(grupoAlternativo);
            asignaciones[posEquipoActual] = grupoAlternativo;
            return;
        }

        bool intercambiado = Intercambiar(equipoActual, equiposBombo, posEquipoActual, gruposSinAsignar, asignaciones);
        if (!intercambiado)
            throw new InvalidOperationException(
                "No se puede distribuir equipos respetando restricciones de confederación.");
    }

    private bool Intercambiar(Equipo equipoActual, List<Equipo> equiposBombo, int posEquipoActual,
        List<Grupo> gruposSinAsignar, Grupo[] asignaciones)
    {
        for (int posEquipoCambio = 0; posEquipoCambio < posEquipoActual; posEquipoCambio++)
        {
            var equipoCambio = equiposBombo[posEquipoCambio];
            var grupoCambio = asignaciones[posEquipoCambio];

            grupoCambio.Equipos.Remove(equipoCambio);
            if (PuedeAgregarAlGrupo(grupoCambio, equipoActual))
            {
                var nuevoGrupoCambio = gruposSinAsignar.FirstOrDefault(g => PuedeAgregarAlGrupo(g, equipoCambio));
                if (nuevoGrupoCambio != null)
                {
                    grupoCambio.Equipos.Add(equipoActual);
                    nuevoGrupoCambio.Equipos.Add(equipoCambio);
                    gruposSinAsignar.Remove(nuevoGrupoCambio);
                    asignaciones[posEquipoActual] = grupoCambio;
                    asignaciones[posEquipoCambio] = nuevoGrupoCambio;
                    return true;
                }
            }

            grupoCambio.Equipos.Add(equipoCambio);
        }

        return false;
    }

    private bool PuedeAgregarAlGrupo(Grupo grupo, Equipo equipo)
    {
        int cupoMax = equipo.Confederacion == Confederacion.UEFA ? 2 : 1;
        int cantidadActual = grupo.Equipos.Count(e => e.Confederacion == equipo.Confederacion);

        return cantidadActual < cupoMax;
    }

    private List<Estadio> OrdenarEstadios()
    {
        return _repoEstadio.ObtenerTodos()
            .OrderBy(e => e.NombreNormalizado)
            .ToList();
    }

    private List<Partido> GenerarCalendario(List<Grupo> grupos, ParametrosFixtureDto parametros, List<Estadio> estadios)
    {
        var partidos = new List<Partido>();

        var agenda = new ServicioAgendaEstadio(estadios, parametros.MaxPartidosPorDia);

        var fechaMinimaPorGrupo = grupos.ToDictionary(g => g.Nombre, _ => parametros.FechaInicioTorneo);

        foreach (var jornada in EmparejamientosJornada[..2])
        {
            foreach (var grupo in grupos)
            {
                var equipos = grupo.Equipos;
                DateOnly ultimaFecha = fechaMinimaPorGrupo[grupo.Nombre];

                foreach (var (local, visitante) in jornada)
                {
                    var fechaCandidata = fechaMinimaPorGrupo[grupo.Nombre];
                    var (estadio, fechaHora) = agenda.ReservarFecha(fechaCandidata);

                    partidos.Add(new Partido(fechaHora, estadio, equipos[local], equipos[visitante],
                        grupo.Nombre));

                    ultimaFecha = DateOnly.FromDateTime(fechaHora);
                }

                fechaMinimaPorGrupo[grupo.Nombre] = ultimaFecha.AddDays(parametros.SeparacionEntreFechas);
            }
        }

        foreach (var grupo in grupos)
        {
            var equipos = grupo.Equipos;
            var (estadio1, estadio2, fechaHora) = agenda.ReservarFechasSimultaneas(fechaMinimaPorGrupo[grupo.Nombre]);
            var (local1, visitante1) = EmparejamientosJornada[2][0];
            var (local2, visitante2) = EmparejamientosJornada[2][1];

            partidos.Add(new Partido(fechaHora, estadio1, equipos[local1], equipos[visitante1],
                grupo.Nombre));
            partidos.Add(new Partido(fechaHora, estadio2, equipos[local2], equipos[visitante2],
                grupo.Nombre));
        }

        return partidos;
    }

    private void PersistirPartidos(List<Partido> partidos)
    {
        foreach (var partido in partidos)
            _repoPartido.Agregar(partido);
    }
}
