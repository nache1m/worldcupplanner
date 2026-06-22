using System;

namespace Dtos
{
    public class FixtureExportacionDto
    {
        public DateTime Fecha { get; set; }
        public string Estadio { get; set; } = string.Empty;
        public string EquipoLocal { get; set; } = string.Empty;
        public string EquipoVisitante { get; set; } = string.Empty;
        public int? GolesLocal { get; set; }
        public int? GolesVisitante { get; set; }
        public string? Vencedor { get; set; }
        public string? Fase { get; set; }
        public string? Grupo { get; set; }
        public string? Etiqueta { get; set; }
        public int AmarillasLocal { get; set; }
        public int RojasLocal { get; set; }
        public int AmarillasVisitante { get; set; }
        public int RojasVisitante { get; set; }
    }
}