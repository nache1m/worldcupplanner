using System;

namespace Dtos
{
    public class LogExportacionDto
    {
        public DateTime Timestamp { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public string Accion { get; set; } = string.Empty;
        public string Detalles { get; set; } = string.Empty;
    }
}