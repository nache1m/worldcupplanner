using System.Globalization;
using ClosedXML.Excel;
using CsvHelper;
using Dtos;
using Dominio;
using Repositorio.Interfaces;
using Servicio.Interfaces;

namespace Servicio;

public class ServicioExportacion : IServicioExportacion
{
    private readonly IRepositorioLogs _repositorioLogs;
    private readonly IRepositorioPartido _repositorioPartido;
    private readonly IServicioUsuario _servicioUsuario;
    private readonly IServicioLogs? _servicioLogs;

    public ServicioExportacion(IRepositorioLogs repositorioLogs, IRepositorioPartido repositorioPartido,
        IServicioUsuario servicioUsuario, IServicioLogs? servicioLogs = null)
    {
        _repositorioLogs = repositorioLogs;
        _repositorioPartido = repositorioPartido;
        _servicioUsuario = servicioUsuario;
        _servicioLogs = servicioLogs;
    }

    private void VerificarPermisos()
    {
        var usuario = _servicioUsuario.ObtenerUsuarioLogeado();
        if (usuario is null)
            throw new UnauthorizedAccessException("Debe iniciar sesión para realizar la exportación.");

        var tienePermiso = usuario.Roles.HasFlag(Roles.Administrador) || usuario.Roles.HasFlag(Roles.Periodista);
        if (!tienePermiso)
            throw new UnauthorizedAccessException("No tiene permisos para exportar auditorías.");
    }

    private void LoguearExportacion(string accion, string formato, string tipo, DateTime desde, DateTime hasta) =>
        _servicioLogs?.RegistrarAccion(accion,
            $"Exportación de {tipo} en {formato} desde {desde:O} hasta {hasta:O}",
            _servicioUsuario.ObtenerUsuarioLogeado());

    public byte[] ExportarLogsCsv(DateTime desde, DateTime hasta)
    {
        VerificarPermisos();
        if (desde > hasta)
            throw new ArgumentException("La fecha de inicio no puede ser posterior a la fecha de fin.");
        var logs = _repositorioLogs.ObtenerPorRangoFecha(desde, hasta)
            .Select(l => new LogExportacionDto
            {
                Timestamp = DateTime.Parse(l.Timestamp).ToLocalTime(),
                Usuario = l.Usuario,
                Accion = l.Accion,
                Detalles = l.Detalles
            })
            .ToList();

        using var mem = new MemoryStream();
        using (var writer = new StreamWriter(mem, leaveOpen: true))
        using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
        {
            csv.WriteRecords(logs);
        }

        LoguearExportacion("ExportarLogsCsv", "CSV", "Logs", desde, hasta);

        return mem.ToArray();
    }

    public byte[] ExportarLogsXlsx(DateTime desde, DateTime hasta)
    {
        VerificarPermisos();
        var logs = _repositorioLogs.ObtenerPorRangoFecha(desde, hasta)
            .Select(l => new LogExportacionDto
            {
                Timestamp = DateTime.Parse(l.Timestamp).ToLocalTime(),
                Usuario = l.Usuario,
                Accion = l.Accion,
                Detalles = l.Detalles
            })
            .ToList();

        using var mem = new MemoryStream();
        using (var wb = new XLWorkbook())
        {
            var ws = wb.Worksheets.Add("Logs");
            ws.Cell(1, 1).Value = "Timestamp";
            ws.Cell(1, 2).Value = "Usuario";
            ws.Cell(1, 3).Value = "Accion";
            ws.Cell(1, 4).Value = "Detalles";

            for (int i = 0; i < logs.Count; i++)
            {
                var row = i + 2;
                var item = logs[i];
                ws.Cell(row, 1).Value = item.Timestamp;
                ws.Cell(row, 2).Value = item.Usuario;
                ws.Cell(row, 3).Value = item.Accion;
                ws.Cell(row, 4).Value = item.Detalles;
            }

            ws.Columns().AdjustToContents();
            wb.SaveAs(mem);
        }

        LoguearExportacion("ExportarLogsXlsx", "XLSX", "Logs", desde, hasta);

        return mem.ToArray();
    }

    public byte[] ExportarFixtureCsv(DateTime desde, DateTime hasta)
    {
        VerificarPermisos();
        if (desde > hasta)
            throw new ArgumentException("La fecha de inicio no puede ser posterior a la fecha de fin.");
        var partidos = _repositorioPartido.ObtenerPorRangoFecha(desde, hasta)
            .Select(p => new FixtureExportacionDto
            {
                Fecha = p.Fecha,
                Estadio = p.Estadio?.Nombre ?? string.Empty,
                EquipoLocal = p.EquipoLocal?.Nombre ?? string.Empty,
                EquipoVisitante = p.EquipoVisitante?.Nombre ?? string.Empty,
                GolesLocal = p.GolesLocal,
                GolesVisitante = p.GolesVisitante,
                Vencedor = p.Vencedor?.Nombre,
                Fase = p.Fase?.ToString(),
                Grupo = p.Grupo?.ToString(),
                Etiqueta = p.Etiqueta,
                AmarillasLocal = p.AmarillasLocal,
                RojasLocal = p.RojasLocal,
                AmarillasVisitante = p.AmarillasVisitante,
                RojasVisitante = p.RojasVisitante
            })
            .ToList();

        using var mem = new MemoryStream();
        using (var writer = new StreamWriter(mem, leaveOpen: true))
        using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
        {
            csv.WriteRecords(partidos);
        }

        LoguearExportacion("ExportarFixtureCsv", "CSV", "Fixture", desde, hasta);

        return mem.ToArray();
    }

    public byte[] ExportarFixtureXlsx(DateTime desde, DateTime hasta)
    {
        VerificarPermisos();
        if (desde > hasta)
            throw new ArgumentException("La fecha de inicio no puede ser posterior a la fecha de fin.");
        var partidos = _repositorioPartido.ObtenerPorRangoFecha(desde, hasta)
            .Select(p => new FixtureExportacionDto
            {
                Fecha = p.Fecha,
                Estadio = p.Estadio?.Nombre ?? string.Empty,
                EquipoLocal = p.EquipoLocal?.Nombre ?? string.Empty,
                EquipoVisitante = p.EquipoVisitante?.Nombre ?? string.Empty,
                GolesLocal = p.GolesLocal,
                GolesVisitante = p.GolesVisitante,
                Vencedor = p.Vencedor?.Nombre,
                Fase = p.Fase?.ToString(),
                Grupo = p.Grupo?.ToString(),
                Etiqueta = p.Etiqueta,
                AmarillasLocal = p.AmarillasLocal,
                RojasLocal = p.RojasLocal,
                AmarillasVisitante = p.AmarillasVisitante,
                RojasVisitante = p.RojasVisitante
            })
            .ToList();

        using var mem = new MemoryStream();
        using (var wb = new XLWorkbook())
        {
            var ws = wb.Worksheets.Add("Fixture");
            ws.Cell(1, 1).Value = "Fecha";
            ws.Cell(1, 2).Value = "Estadio";
            ws.Cell(1, 3).Value = "EquipoLocal";
            ws.Cell(1, 4).Value = "EquipoVisitante";
            ws.Cell(1, 5).Value = "GolesLocal";
            ws.Cell(1, 6).Value = "GolesVisitante";
            ws.Cell(1, 7).Value = "Vencedor";
            ws.Cell(1, 8).Value = "Fase";
            ws.Cell(1, 9).Value = "Grupo";
            ws.Cell(1, 10).Value = "Etiqueta";
            ws.Cell(1, 11).Value = "AmarillasLocal";
            ws.Cell(1, 12).Value = "RojasLocal";
            ws.Cell(1, 13).Value = "AmarillasVisitante";
            ws.Cell(1, 14).Value = "RojasVisitante";

            for (int i = 0; i < partidos.Count; i++)
            {
                var row = i + 2;
                var item = partidos[i];
                ws.Cell(row, 1).Value = item.Fecha;
                ws.Cell(row, 2).Value = item.Estadio;
                ws.Cell(row, 3).Value = item.EquipoLocal;
                ws.Cell(row, 4).Value = item.EquipoVisitante;
                ws.Cell(row, 5).Value = item.GolesLocal;
                ws.Cell(row, 6).Value = item.GolesVisitante;
                ws.Cell(row, 7).Value = item.Vencedor;
                ws.Cell(row, 8).Value = item.Fase;
                ws.Cell(row, 9).Value = item.Grupo;
                ws.Cell(row, 10).Value = item.Etiqueta;
                ws.Cell(row, 11).Value = item.AmarillasLocal;
                ws.Cell(row, 12).Value = item.RojasLocal;
                ws.Cell(row, 13).Value = item.AmarillasVisitante;
                ws.Cell(row, 14).Value = item.RojasVisitante;
            }

            ws.Columns().AdjustToContents();
            wb.SaveAs(mem);
        }

        LoguearExportacion("ExportarFixtureXlsx", "XLSX", "Fixture", desde, hasta);

        return mem.ToArray();
    }
}
