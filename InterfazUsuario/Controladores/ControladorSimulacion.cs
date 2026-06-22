using Dominio;
using InterfazUsuario.Data;
using Servicio;

namespace InterfazUsuario.Controladores;

public class ControladorSimulacion
{
    private readonly ServicioSimulacion _servicio;
    private readonly LogicaSesion _sesion;

    public ControladorSimulacion(ServicioSimulacion servicio, LogicaSesion sesion)
    {
        _servicio = servicio;
        _sesion = sesion;
    }

    public void SimularResultados(int semilla)
    {
        var usuario = _sesion.ObtenerUsuarioActual();
        if (usuario is null || !usuario.PuedeSimularResultados())
            throw new UnauthorizedAccessException("No tiene permisos para realizar esta acción.");

        _servicio.SimularResultados(semilla);
    }
}
