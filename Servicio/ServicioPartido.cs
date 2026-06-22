using Dominio;
using Dtos;
using Repositorio.Interfaces;
using Servicio.Interfaces;

namespace Servicio;

public class ServicioPartido
{
    private readonly IRepositorioPartido _repositorioPartido;
    private readonly IRepositorioEstadio _repositorioEstadio;
    private readonly IRepositorioEquipo _repositorioEquipo;
    private readonly IServicioRanking _servicioRanking;
    private readonly IServicioLogs? _servicioLogs;
    private readonly IServicioUsuario? _servicioUsuario;

    public ServicioPartido(IRepositorioPartido repositorioPartido, IRepositorioEstadio repositorioEstadio,
        IRepositorioEquipo repositorioEquipo, IServicioRanking servicioRanking, IServicioLogs? servicioLogs = null,
        IServicioUsuario? servicioUsuario = null)
    {
        _repositorioPartido = repositorioPartido;
        _repositorioEstadio = repositorioEstadio;
        _repositorioEquipo = repositorioEquipo;
        _servicioRanking = servicioRanking;
        _servicioLogs = servicioLogs;
        _servicioUsuario = servicioUsuario;
    }

    public void RegistrarPartido(PartidoDto partidoDto)
    {
        if (partidoDto is null)
            throw new ArgumentNullException(nameof(partidoDto));

        var partido = AEntidad(partidoDto);
        _repositorioPartido.Agregar(partido);
        _servicioLogs?.RegistrarAccion("RegistrarPartido", $"Partido: {partido.Id} - {partido.EquipoLocal.Nombre} vs {partido.EquipoVisitante.Nombre} - {partido.Fecha}", _servicioUsuario?.ObtenerUsuarioLogeado());
    }

    public Partido? ObtenerPartidoPorId(int id) => _repositorioPartido.Obtener(id);

    public IEnumerable<Partido> ObtenerPartidosPorGrupo(Grupos grupo) => _repositorioPartido.ObtenerPorGrupo(grupo);

    public IEnumerable<Partido> ObtenerPartidos() => _repositorioPartido.ObtenerTodos();

    public void EliminarPartido(int id)
    {
        _repositorioPartido.Eliminar(id);
        _servicioLogs?.RegistrarAccion("EliminarPartido", $"Partido eliminado: {id}", _servicioUsuario?.ObtenerUsuarioLogeado());
    }

    public void ActualizarPartido(PartidoDto partidoDto, int id)
    {
        var partidoAnterior = _repositorioPartido.Obtener(id);
        var estabaJugado = partidoAnterior?.Jugado ?? false;

        var partido = AEntidad(partidoDto);
        partido.Id = id;
        _repositorioPartido.ActualizarPartido(partido);

        if (partido.Jugado || estabaJugado)
            _servicioRanking.RecalcularYPersistir(_repositorioEquipo, _repositorioPartido);

        _servicioLogs?.RegistrarAccion("ActualizarPartido", $"Partido modificado: {partido.Id}", _servicioUsuario?.ObtenerUsuarioLogeado());
    }

    private Partido AEntidad(PartidoDto dto)
    {
        var estadio = _repositorioEstadio.Obtener(dto.NombreEstadio)
            ?? throw new InvalidOperationException($"No se encontró el estadio con nombre {dto.NombreEstadio}");

        var equipoLocal = _repositorioEquipo.Obtener(dto.NombreEquipoLocal)
            ?? throw new InvalidOperationException($"No se encontró el equipo local con nombre {dto.NombreEquipoLocal}");

        var equipoVisitante = _repositorioEquipo.Obtener(dto.NombreEquipoVisitante)
            ?? throw new InvalidOperationException($"No se encontró el equipo visitante con nombre {dto.NombreEquipoVisitante}");

        Equipo? vencedor = null;
        if (!string.IsNullOrWhiteSpace(dto.NombreVencedor))
        {
            vencedor = _repositorioEquipo.Obtener(dto.NombreVencedor)
                ?? throw new InvalidOperationException($"No se encontró el equipo vencedor con nombre {dto.NombreVencedor}");
        }

        Partido partido;

        if (dto.Fase.HasValue)
        {
            partido = new Partido(dto.Fecha, estadio, equipoLocal, equipoVisitante, dto.Fase.Value, dto.Etiqueta ?? "");
        }
        else
        {
            if (!dto.Grupo.HasValue)
                throw new InvalidOperationException("Un partido de fase de grupos debe tener un grupo asignado.");

            partido = new Partido(dto.Fecha, estadio, equipoLocal, equipoVisitante, dto.Grupo.Value,
                dto.GolesLocal, dto.GolesVisitante);
        }

        if (dto.GolesLocal.HasValue && dto.GolesVisitante.HasValue)
        {
            Equipo? vencedorPenales = null;
            if (dto.DefinicionPenales && vencedor != null)
                vencedorPenales = vencedor;

            partido.RegistrarResultado(dto.GolesLocal, dto.GolesVisitante, vencedorPenales);
        }

        partido.RegistrarTarjetas(dto.AmarillasLocal, dto.RojasLocal,
            dto.AmarillasVisitante, dto.RojasVisitante);

        return partido;
    }
}
