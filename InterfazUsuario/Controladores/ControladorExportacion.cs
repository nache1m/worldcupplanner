using System;
using InterfazUsuario.Data;
using Servicio;
using Servicio.Interfaces;

namespace InterfazUsuario.Controladores;

public class ControladorExportacion
{
    private readonly IServicioExportacion _servicioExportacion;
    private readonly LogicaSesion _sesion;

    public ControladorExportacion(IServicioExportacion servicioExportacion, LogicaSesion sesion)
    {
        _servicioExportacion = servicioExportacion;
        _sesion = sesion;
    }

    public byte[] ExportarLogsCsv(DateTime desde, DateTime hasta)
    {
        VerificarPermiso();
        return _servicioExportacion.ExportarLogsCsv(desde, hasta);
    }

    public byte[] ExportarLogsXlsx(DateTime desde, DateTime hasta)
    {
        VerificarPermiso();
        return _servicioExportacion.ExportarLogsXlsx(desde, hasta);
    }

    public byte[] ExportarFixtureCsv(DateTime desde, DateTime hasta)
    {
        VerificarPermiso();
        return _servicioExportacion.ExportarFixtureCsv(desde, hasta);
    }

    public byte[] ExportarFixtureXlsx(DateTime desde, DateTime hasta)
    {
        VerificarPermiso();
        return _servicioExportacion.ExportarFixtureXlsx(desde, hasta);
    }

    private void VerificarPermiso()
    {
        var usuario = _sesion.ObtenerUsuarioActual();
        if (usuario is null)
            throw new UnauthorizedAccessException("Debe iniciar sesión para realizar la exportación.");

        if (!(usuario.Roles.HasFlag(Dominio.Roles.Administrador) || usuario.Roles.HasFlag(Dominio.Roles.Periodista)))
            throw new UnauthorizedAccessException("No tiene permisos para exportar auditorías.");
    }
}