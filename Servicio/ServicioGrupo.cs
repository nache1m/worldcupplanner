using Dominio;
using Repositorio.Interfaces;

namespace Servicio;

public class ServicioGrupo
{
    private readonly IRepositorioGrupo _repositorioGrupo;

    public ServicioGrupo(IRepositorioGrupo repositorioGrupo)
    {
        _repositorioGrupo = repositorioGrupo;
    }

    public void RegistrarGrupo(Grupo grupo)
    {
        _repositorioGrupo.Agregar(grupo);
    }

    public Grupo? ObtenerGrupoPorNombre(Grupos nombre)
    {
        return _repositorioGrupo.Obtener(nombre);
    }

    public IEnumerable<Grupo> ObtenerGrupos()
    {
        return _repositorioGrupo.ObtenerTodos();
    }

    public void EliminarGrupo(Grupos nombre)
    {
        _repositorioGrupo.Eliminar(nombre);
    }
}
