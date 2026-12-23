using Microsoft.EntityFrameworkCore;
using Repositorio.DataAccess;

namespace InterfazUsuario.Data;

/// <summary>Base en memoria propia de cada visita: nadie ve ni rompe el torneo de otro, y se borra al irse.</summary>
public sealed class BaseDemo : IDisposable
{
    private readonly string _nombre = Guid.NewGuid().ToString();

    public BaseDemo()
    {
        using var context = Abrir();
        DatosDemo.Cargar(context);
    }

    public void Configurar(DbContextOptionsBuilder opciones) => opciones.UseInMemoryDatabase(_nombre);

    public void Dispose()
    {
        using var context = Abrir();
        context.Database.EnsureDeleted();
    }

    private SqlContext Abrir()
    {
        var opciones = new DbContextOptionsBuilder<SqlContext>();
        Configurar(opciones);
        return new SqlContext(opciones.Options);
    }
}
