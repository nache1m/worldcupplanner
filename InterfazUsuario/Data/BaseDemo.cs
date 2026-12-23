using System.Runtime.CompilerServices;
using System.Text.Json;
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

    /// <summary>Todas las filas, por entidad, para que el navegador las guarde.</summary>
    public string Exportar()
    {
        using var context = Abrir();
        IQueryable<object>[] tablas =
        [
            context.usuarios, context.equipos, context.estadios, context.grupos, context.Set<Dictionary<string, object>>("GrupoEquipo"),
            context.partidos, context.logs, context.parametrosFixture, context.notificaciones
        ];
        foreach (var tabla in tablas) tabla.Load();
        return JsonSerializer.Serialize(context.ChangeTracker.Entries().GroupBy(e => e.Metadata.Name)
            .ToDictionary(g => g.Key, g => g.Select(e => e.Properties.ToDictionary(p => p.Metadata.Name, p => p.CurrentValue))));
    }

    /// <summary>Reemplaza los datos por los de una copia. Si la copia no sirve, quedan los que había.</summary>
    public bool Importar(string copia)
    {
        var anterior = Exportar();
        try
        {
            Reemplazar(copia);
            return true;
        }
        catch (Exception) // Llega del navegador: puede estar cortada, tocada a mano o ser de una versión anterior.
        {
            Reemplazar(anterior);
            return false;
        }
    }

    private void Reemplazar(string copia)
    {
        using var context = Abrir();
        foreach (var (nombre, filas) in JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, JsonElement>[]>>(copia)!)
        {
            var tipo = context.Model.FindEntityType(nombre)!;
            foreach (var fila in filas)
            {
                object? Valor(string columna) => fila[columna].Deserialize(tipo.FindProperty(columna)!.ClrType);
                if (tipo.HasSharedClrType)
                {
                    context.Set<Dictionary<string, object>>(nombre).Add(fila.Keys.ToDictionary(c => c, c => Valor(c)!));
                    continue;
                }
                var entrada = context.Entry(RuntimeHelpers.GetUninitializedObject(tipo.ClrType));
                foreach (var columna in fila.Keys) entrada.Property(columna).CurrentValue = Valor(columna);
                entrada.State = EntityState.Added;
            }
        }
        context.Database.EnsureDeleted();
        context.SaveChanges();
    }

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
