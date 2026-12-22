using Dominio;
using Repositorio.Interfaces;
using Servicio;
using Servicio.Interfaces;

namespace InterfazUsuario;

/// <summary>Corre la importación real en memoria, para mostrar qué va a pasar antes de tocar la base.</summary>
public sealed class EnsayoImportacion : IRepositorioEquipo, IServicioLogs
{
    private readonly List<Equipo> _equipos = [];
    private readonly List<string> _rechazos = [];

    private EnsayoImportacion() { }

    public IReadOnlyList<Equipo> Equipos => _equipos;
    public IReadOnlyList<string> Rechazos => _rechazos;

    /// <exception cref="InvalidOperationException">El archivo no tiene equipos o le faltan columnas.</exception>
    public static EnsayoImportacion Probar(IEnumerable<string> lineas)
    {
        var ensayo = new EnsayoImportacion();
        new ServicioEquipo(ensayo, ensayo).ImportarEquiposExtensibilidad(lineas);
        return ensayo;
    }

    public void Agregar(Equipo equipo)
    {
        if (Existe(equipo.Nombre))
            throw new InvalidOperationException($"Ya existe un equipo con el nombre {equipo.Nombre}.");
        _equipos.Add(equipo);
    }

    public Equipo? Obtener(string nombre) => _equipos.Find(e => e.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
    public bool Existe(string nombre) => Obtener(nombre) is not null;
    public IEnumerable<Equipo> ObtenerTodos() => _equipos;
    public IEnumerable<Equipo> ObtenerPorConfederacion(Confederacion confederacion) => _equipos.Where(e => e.Confederacion == confederacion);
    public void Actualizar(string nombreActual, Equipo equipoActualizado) => throw new NotSupportedException();
    public void Eliminar(string nombre) => throw new NotSupportedException();

    public void RegistrarAccion(string accion, string detalles, Usuario? usuario)
    {
        if (accion == "ImportarEquipoError") _rechazos.Add(detalles.Replace("\r", ""));
    }

    public IEnumerable<Log> ObtenerLogs() => [];
}
