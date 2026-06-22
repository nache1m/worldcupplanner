using Dominio;
using Dtos;
using InterfazUsuario.Data;
using Servicio;

namespace InterfazUsuario.Controladores;

public class ControladorPartido
{
    private readonly ServicioPartido _servicio;
    private readonly LogicaSesion _sesion;

    public ControladorPartido(ServicioPartido servicio, LogicaSesion sesion)
    {
        _servicio = servicio;
        _sesion = sesion;
    }

    public IEnumerable<Partido> ObtenerPartidos() => _servicio.ObtenerPartidos();

    public IEnumerable<Partido> ObtenerPartidosPorGrupo(Grupos grupo) => _servicio.ObtenerPartidosPorGrupo(grupo);

    public Partido? ObtenerPartidoPorId(int id) => _servicio.ObtenerPartidoPorId(id);

    public void RegistrarPartido(PartidoDto dto)
    {
        VerificarPermiso(u => u.PuedeEditarPartido());
        _servicio.RegistrarPartido(dto);
    }

    public void ActualizarPartido(PartidoDto dto, int id)
    {
        VerificarPermiso(u => u.PuedeEditarPartido());
        _servicio.ActualizarPartido(dto, id);
    }

    public void EliminarPartido(int id)
    {
        VerificarPermiso(u => u.PuedeEditarPartido());
        _servicio.EliminarPartido(id);
    }

    private void VerificarPermiso(Func<Usuario, bool> permiso)
    {
        var usuario = ObtenerUsuarioActual();
        if (!permiso(usuario))
            throw new UnauthorizedAccessException("No tiene permisos para realizar esta acción.");
    }

    private Usuario ObtenerUsuarioActual()
    {
        var usuario = _sesion.ObtenerUsuarioActual();
        if (usuario is null)
            throw new UnauthorizedAccessException("Debe iniciar sesión para realizar esta acción.");
        return usuario;
    }
}
