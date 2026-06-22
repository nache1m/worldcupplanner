using Dominio;

namespace Repositorio.Interfaces;

public interface IRepositorioParametrosFixture
{
    ParametrosFixture Obtener();
    void Guardar(ParametrosFixture parametros);
    void RestablecerDefaults();
}
