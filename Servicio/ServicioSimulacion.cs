using Dominio;
using Repositorio.Interfaces;
using Servicio.Interfaces;

namespace Servicio;

public class ServicioSimulacion
{
    private readonly IRepositorioPartido _repositorioPartido;
    private readonly IRepositorioEquipo _repositorioEquipo;
    private readonly IServicioRanking _servicioRanking;
    private readonly IEnumerable<IMotorSimulacion> _motores;
    private readonly IRepositorioParametrosFixture _repositorioParametros;
    private readonly IServicioLogs? _servicioLogs;
    private readonly IServicioUsuario? _servicioUsuario;
    private readonly IServicioNotificacion? _servicioNotificacion;

    public ServicioSimulacion(IRepositorioPartido repositorioPartido, IRepositorioEquipo repositorioEquipo,
        IServicioRanking servicioRanking, IEnumerable<IMotorSimulacion> motores,
        IRepositorioParametrosFixture repositorioParametros,
        IServicioLogs? servicioLogs = null, IServicioUsuario? servicioUsuario = null,
        IServicioNotificacion? servicioNotificacion = null)
    {
        _repositorioPartido = repositorioPartido;
        _repositorioEquipo = repositorioEquipo;
        _servicioRanking = servicioRanking;
        _motores = motores;
        _repositorioParametros = repositorioParametros;
        _servicioLogs = servicioLogs;
        _servicioUsuario = servicioUsuario;
        _servicioNotificacion = servicioNotificacion;
    }

    public IEnumerable<string> ObtenerMotoresDisponibles() => _motores.Select(m => m.Nombre);

    public string ObtenerMotorActivo() => _repositorioParametros.Obtener().MotorSimulacion;

    public void SimularResultados(int semilla)
    {
        var motor = ObtenerMotor(_repositorioParametros.Obtener().MotorSimulacion);
        var numeroAleatorio = new Random(semilla);
        var simulados = 0;
        var partidosSimulados = new List<Partido>();

        foreach (var partido in _repositorioPartido.ObtenerTodos().Where(p => !p.Jugado))
        {
            var (golesLocal, golesVisitante) =
                motor.SimularGoles(partido.EquipoLocal, partido.EquipoVisitante, numeroAleatorio);

            Equipo? vencedorEnPenales = null;
            if (partido.Fase != null && golesLocal == golesVisitante)
            {
                vencedorEnPenales =
                    motor.SimularGanadorPenales(partido.EquipoLocal, partido.EquipoVisitante, numeroAleatorio);
            }

            partido.RegistrarResultado(golesLocal, golesVisitante, vencedorEnPenales);

            simulados++;
            partidosSimulados.Add(partido);
        }

        if (simulados > 0)
            _servicioRanking.RecalcularYPersistir(_repositorioEquipo, _repositorioPartido);

        foreach (var partido in partidosSimulados)
            _servicioNotificacion?.NotificarResultadoCargado(partido);

        _servicioLogs?.RegistrarAccion("SimularResultados",
            $"Semilla: {semilla}, Partidos simulados: {simulados}, Motor: {motor.Nombre}",
            _servicioUsuario?.ObtenerUsuarioLogeado());
    }

    private IMotorSimulacion ObtenerMotor(string nombre) =>
        _motores.FirstOrDefault(m => m.Nombre == nombre)
        ?? throw new InvalidOperationException(
            $"El motor de simulación '{nombre}' no es válido.");
}
