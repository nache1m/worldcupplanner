using Dominio;
using Microsoft.EntityFrameworkCore;
using Repositorio;
using Repositorio.DataAccess;

namespace Tests.Repositorios;

[TestClass]
public class TestRepositorioGrupo
{
    private RepositorioGrupo _repositorio = null!;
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
    }

    [TestMethod]
    public void Constructor_CreaTodosLosGrupos()
    {
        var grupos = _repositorio.ObtenerTodos().ToList();

        Assert.AreEqual(12, grupos.Count);
        Assert.IsTrue(grupos.Any(g => g.Nombre == Grupos.A));
        Assert.IsTrue(grupos.Any(g => g.Nombre == Grupos.L));
    }

    [TestMethod]
    public void Obtener_CuandoExiste_RetornaElGrupo()
    {
        var resultado = _repositorio.Obtener(Grupos.A);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(Grupos.A, resultado.Nombre);
    }

    [TestMethod]
    public void Obtener_CuandoNoExiste_RetornaNull()
    {
        _repositorio.Eliminar(Grupos.A);

        var resultado = _repositorio.Obtener(Grupos.A);

        Assert.IsNull(resultado);
    }

    [TestMethod]
    public void Existe_CuandoGrupoEstaEnRepositorio_RetornaTrue()
    {
        var existe = _repositorio.Existe(Grupos.A);

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public void Existe_CuandoGrupoNoEstaEnRepositorio_RetornaFalse()
    {
        _repositorio.Eliminar(Grupos.A);

        var existe = _repositorio.Existe(Grupos.A);

        Assert.IsFalse(existe);
    }

    [TestMethod]
    public void ObtenerTodos_RetornaCopiaDeLosGrupos()
    {
        var grupos = _repositorio.ObtenerTodos().ToList();

        grupos.Clear();

        Assert.AreEqual(12, _repositorio.ObtenerTodos().Count());
    }

    [TestMethod]
    public void Agregar_GrupoNuevo_SeGuardaCorrectamente()
    {
        _repositorio.Eliminar(Grupos.A);
        var grupo = new Grupo(Grupos.A);

        _repositorio.Agregar(grupo);

        Assert.IsTrue(_repositorio.Existe(Grupos.A));
        Assert.AreEqual(Grupos.A, _repositorio.Obtener(Grupos.A)!.Nombre);
    }

    [TestMethod]
    public void Agregar_GrupoDuplicado_LanzaExcepcion()
    {
        var grupo = new Grupo(Grupos.A);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _repositorio.Agregar(grupo));
    }

    [TestMethod]
    public void Eliminar_GrupoExistente_LoRemueveDelRepositorio()
    {
        _repositorio.Eliminar(Grupos.A);

        Assert.IsFalse(_repositorio.Existe(Grupos.A));
        Assert.IsNull(_repositorio.Obtener(Grupos.A));
    }

    [TestMethod]
    public void Eliminar_GrupoInexistente_LanzaExcepcion()
    {
        _repositorio.Eliminar(Grupos.A);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _repositorio.Eliminar(Grupos.A));
    }
}
