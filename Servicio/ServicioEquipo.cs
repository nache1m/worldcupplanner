using Dominio;
using Dtos;
using Repositorio.Interfaces;
using Servicio.Interfaces;

namespace Servicio;

public class ServicioEquipo
{
    
    private const string ColumnaNombre = "Nombre";
    private const string ColumnaConfederacion = "Confederacion";
    private const string ColumnaRanking = "RankingFIFA";
    
    private static readonly Dictionary<Confederacion, int> CuposPorConfederacion = new()
    {
        { Confederacion.UEFA, 16 },
        { Confederacion.CONMEBOL, 7 },
        { Confederacion.CONCACAF, 7 },
        { Confederacion.CAF, 9 },
        { Confederacion.AFC, 8 },
        { Confederacion.OFC, 1 }
    };
    
    private static readonly string[] ColumnasObligatorias =
    [
        ColumnaNombre,
        ColumnaConfederacion,
        ColumnaRanking
    ];

    private readonly IRepositorioEquipo _repositorioEquipo;
    private readonly IServicioLogs? _servicioLogs;
    private readonly IServicioUsuario? _servicioUsuario;

    public ServicioEquipo(IRepositorioEquipo repositorioEquipo, IServicioLogs? servicioLogs = null, IServicioUsuario? servicioUsuario = null)
    {
        _repositorioEquipo = repositorioEquipo;
        _servicioLogs = servicioLogs;
        _servicioUsuario = servicioUsuario;
    }

    public void AgregarEquipo(EquipoDto equipoDto)
    {
        var equipo = AEntidad(equipoDto);
        ValidarCupoDisponible(equipo);
        _repositorioEquipo.Agregar(equipo);
        _servicioLogs?.RegistrarAccion("AgregarEquipo", $"Equipo: {equipo.Nombre}", _servicioUsuario?.ObtenerUsuarioLogeado());
    }

    public void GenerarEquiposAutomaticamente(int semillaCompletar = 1)
    {
        ValidarCuposActuales();
        var random = new Random(semillaCompletar);

        foreach (var cupo in CuposPorConfederacion)
        {
            var cantidadActual = _repositorioEquipo.ObtenerPorConfederacion(cupo.Key).Count();

            while (cantidadActual < cupo.Value)
            {
                var nombre = GenerarNombreDeterministico(cupo.Key);
                var ranking = random.Next(300, 2501);

                _repositorioEquipo.Agregar(new Equipo(nombre, cupo.Key, ranking));
                cantidadActual++;
            }
        }

        _servicioLogs?.RegistrarAccion("GenerarEquiposAutomaticamente", $"Semilla: {semillaCompletar}", _servicioUsuario?.ObtenerUsuarioLogeado());
    }

    public IEnumerable<Equipo> ObtenerEquipos()
    {
        return _repositorioEquipo.ObtenerTodos();
    }

    public Equipo? ObtenerEquipoPorNombre(string nombre)
    {
        return _repositorioEquipo.Obtener(nombre);
    }

    public IEnumerable<Equipo> ObtenerEquiposPorConfederacion(Confederacion confederacion)
    {
        return _repositorioEquipo.ObtenerPorConfederacion(confederacion);
    }

    public void ActualizarEquipo(string nombreActual, EquipoDto equipoDto)
    {
        var equipo = _repositorioEquipo.Obtener(nombreActual)
            ?? throw new InvalidOperationException($"No existe un equipo con el nombre {nombreActual}.");

        var equipoActualizado = AEntidad(equipoDto);
        // El ranking actual ya incluye los partidos jugados: solo un valor nuevo cambia la base del recálculo.
        if (equipoActualizado.RankingFifa == equipo.RankingFifa)
            equipoActualizado.RankingFifaInicial = equipo.RankingFifaInicial;
        ValidarCupoDisponible(equipoActualizado, nombreActual);
        _repositorioEquipo.Actualizar(nombreActual, equipoActualizado);
        _servicioLogs?.RegistrarAccion("ActualizarEquipo", $"Equipo actualizado: {nombreActual} -> {equipoActualizado.Nombre}", _servicioUsuario?.ObtenerUsuarioLogeado());
    }

    private static Equipo AEntidad(EquipoDto dto)
    {
        return new Equipo(dto.Nombre, dto.Confederacion, dto.RankingFifa, dto.Bandera);
    }

    public void EliminarEquipo(string nombre)
    {
        _repositorioEquipo.Eliminar(nombre);
        _servicioLogs?.RegistrarAccion("EliminarEquipo", $"Equipo eliminado: {nombre}", _servicioUsuario?.ObtenerUsuarioLogeado());
    }

    public void EliminarTodosLosEquipos()
    {
        foreach (var equipo in _repositorioEquipo.ObtenerTodos().ToList())
        {
            _repositorioEquipo.Eliminar(equipo.Nombre);
        }
    }

    private void ValidarCupoDisponible(Equipo equipo, string? nombreActual = null)
    {
        if (equipo is null)
            throw new ArgumentNullException(nameof(equipo));

        var cantidad = _repositorioEquipo.ObtenerPorConfederacion(equipo.Confederacion)
            .Count(e => nombreActual is null || !e.Nombre.Equals(nombreActual, StringComparison.OrdinalIgnoreCase));

        if (cantidad >= CuposPorConfederacion[equipo.Confederacion])
            throw new InvalidOperationException($"La confederación {equipo.Confederacion} ya alcanzó su cupo máximo.");
    }

    private void ValidarCuposActuales()
    {
        foreach (var cupo in CuposPorConfederacion)
        {
            if (_repositorioEquipo.ObtenerPorConfederacion(cupo.Key).Count() > cupo.Value)
                throw new InvalidOperationException($"La confederación {cupo.Key} supera su cupo máximo.");
        }
    }

    private string GenerarNombreDeterministico(Confederacion confederacion)
    {
        var numero = 1;
        string nombre;

        do
        {
            nombre = $"{confederacion}_{numero:00}";
            numero++;
        } while (_repositorioEquipo.Existe(nombre));

        return nombre;
    }

    public void ImportarEquiposExtensibilidad(IEnumerable<string> lineasCsv)
    {
        if (lineasCsv is null)
            throw new ArgumentNullException(nameof(lineasCsv));

        var lineas = lineasCsv
            .Where(linea => !string.IsNullOrWhiteSpace(linea))
            .ToList();

        if (lineas.Count < 2)
            throw new InvalidOperationException("El archivo CSV debe contener encabezados y al menos un equipo.");

        var indicesColumnas = ObtenerIndicesColumnas(lineas[0]);

        foreach (var linea in lineas.Skip(1))
        {
            try
            {
                var equipoDto = CrearEquipoDtoDesdeLineaCsv(linea, indicesColumnas);
                AgregarEquipo(equipoDto);
                _servicioLogs?.RegistrarAccion("ImportarEquipo", $"Importado: {equipoDto.Nombre}", _servicioUsuario?.ObtenerUsuarioLogeado());
            }
            catch (Exception ex)
            {
                _servicioLogs?.RegistrarAccion("ImportarEquipoError", $"Linea: {linea}. Error: {ex.Message}", _servicioUsuario?.ObtenerUsuarioLogeado());
            }
        }
    }

    private static Dictionary<string, int> ObtenerIndicesColumnas(string encabezado)
    {
        var columnas = encabezado.Split(',');

        var indicesColumnas = columnas
            .Select((nombreColumna, indice) => new
            {
                Nombre = nombreColumna.Trim(),
                Indice = indice
            })
            .ToDictionary(
                columna => columna.Nombre,
                columna => columna.Indice,
                StringComparer.OrdinalIgnoreCase);

        ValidarColumnasObligatorias(indicesColumnas);

        return indicesColumnas;
    }

    private static void ValidarColumnasObligatorias(Dictionary<string, int> indicesColumnas)
    {
        foreach (var columnaObligatoria in ColumnasObligatorias)
        {
            if (!indicesColumnas.ContainsKey(columnaObligatoria))
                throw new InvalidOperationException($"El archivo CSV no contiene la columna obligatoria '{columnaObligatoria}'.");
        }
    }

    private static EquipoDto CrearEquipoDtoDesdeLineaCsv(string linea, Dictionary<string, int> indicesColumnas)
    {
        var valores = linea.Split(',');

        var nombre = ObtenerValorColumna(valores, indicesColumnas, ColumnaNombre);
        var confederacion = ObtenerConfederacion(valores, indicesColumnas);
        var ranking = ObtenerRanking(valores, indicesColumnas);

        return new EquipoDto(nombre, confederacion, ranking);
    }

    private static string ObtenerValorColumna(string[] valores, Dictionary<string, int> indicesColumnas, string nombreColumna)
    {
        var indice = indicesColumnas[nombreColumna];

        if (indice >= valores.Length)
            throw new InvalidOperationException($"La línea CSV no contiene valor para la columna '{nombreColumna}'.");

        return valores[indice].Trim();
    }

    private static Confederacion ObtenerConfederacion( string[] valores, Dictionary<string, int> indicesColumnas)
    {
        var valor = ObtenerValorColumna(valores, indicesColumnas, ColumnaConfederacion);

        if (!Enum.TryParse(valor, true, out Confederacion confederacion))
            throw new InvalidOperationException($"La confederación '{valor}' no es válida.");

        return confederacion;
    }

    private static int ObtenerRanking(string[] valores, Dictionary<string, int> indicesColumnas)
    {
        var valor = ObtenerValorColumna(valores, indicesColumnas, ColumnaRanking);

        if (!int.TryParse(valor, out var ranking))
            throw new InvalidOperationException($"El ranking '{valor}' no es válido.");

        return ranking;
    }
}
