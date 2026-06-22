namespace Servicio.Interfaces
{
    public interface IServicioExportacion
    {
        byte[] ExportarLogsCsv(DateTime desde, DateTime hasta);
        byte[] ExportarLogsXlsx(DateTime desde, DateTime hasta);
        byte[] ExportarFixtureCsv(DateTime desde, DateTime hasta);
        byte[] ExportarFixtureXlsx(DateTime desde, DateTime hasta);
    }
}
