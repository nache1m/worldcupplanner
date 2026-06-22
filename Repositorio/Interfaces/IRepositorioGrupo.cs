using Dominio;

namespace Repositorio.Interfaces;

public interface IRepositorioGrupo
{
    void Agregar(Grupo grupo);
    Grupo? Obtener(Grupos nombre);
    IEnumerable<Grupo> ObtenerTodos();
    bool Existe(Grupos nombre);
    void Eliminar(Grupos nombre);
    void GuardarCambios();
}
