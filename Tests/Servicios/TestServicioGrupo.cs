using Dominio;
using Microsoft.EntityFrameworkCore;
using Repositorio;
using Repositorio.DataAccess;
using Servicio;

namespace Tests.Servicios;

[TestClass]
public class TestServicioGrupo
{
    private RepositorioGrupo _repositorio = null!;
    private ServicioGrupo _servicio = null!;
    private SqlContext _context = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();
        
        _repositorio = new RepositorioGrupo(_context);
        _servicio = new ServicioGrupo(_repositorio);
    }

    [TestMethod]
    public void RegistrarGrupo_AgregaGrupoCorrectamente()
    {
        _repositorio.Eliminar(Grupos.A);

        var grupo = new Grupo(Grupos.A);
        _servicio.RegistrarGrupo(grupo);

        Assert.IsTrue(_repositorio.Existe(Grupos.A));
        Assert.AreEqual(Grupos.A, _repositorio.Obtener(Grupos.A)!.Nombre);
    }

    [TestMethod]
    public void RegistrarGrupo_CuandoGrupoEsNull_LanzaArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _servicio.RegistrarGrupo(null!));
    }

    [TestMethod]
    public void RegistrarGrupo_CuandoNombreDuplicado_LanzaInvalidOperationException()
    {
        var grupo = new Grupo(Grupos.A);
        Assert.ThrowsException<InvalidOperationException>(() => _servicio.RegistrarGrupo(grupo));
    }

    [TestMethod]
    public void ObtenerGrupoPorNombre_CuandoExiste_RetornaGrupo()
    {
        var resultado = _servicio.ObtenerGrupoPorNombre(Grupos.A);
        Assert.IsNotNull(resultado);
        Assert.AreEqual(Grupos.A, resultado!.Nombre);
    }

    [TestMethod]
    public void ObtenerGrupoPorNombre_CuandoNoExiste_RetornaNull()
    {
        _repositorio.Eliminar(Grupos.B);
        var resultado = _servicio.ObtenerGrupoPorNombre(Grupos.B);
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public void ObtenerGrupos_RetornaTodosLosGrupos()
    {
        var todos = _servicio.ObtenerGrupos().ToList();
        Assert.AreEqual(12, todos.Count);
    }

    [TestMethod]
    public void EliminarGrupo_CuandoExiste_RemueveGrupo()
    {
        _servicio.EliminarGrupo(Grupos.C);
        Assert.IsFalse(_repositorio.Existe(Grupos.C));
    }

    [TestMethod]
    public void EliminarGrupo_CuandoNoExiste_LanzaInvalidOperationException()
    {
        _repositorio.Eliminar(Grupos.D);
        Assert.ThrowsException<InvalidOperationException>(() => _servicio.EliminarGrupo(Grupos.D));
    }
}
