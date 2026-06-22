using Dominio;

namespace Servicio;

public interface IMotorSimulacion
{
    string Nombre { get; }

    (int golesLocal, int golesVisitante) SimularGoles(Equipo equipoLocal, Equipo equipoVisitante, Random numeroAleatorio);

    Equipo SimularGanadorPenales(Equipo equipoLocal, Equipo equipoVisitante, Random numeroAleatorio);
}
