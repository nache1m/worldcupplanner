using Dominio;
using Servicio;

namespace Tests.Servicios;

[TestClass]
public class TestServicioAgendaEstadio
{
    private List<Estadio> _estadios = null!;
    private static readonly DateOnly FechaInicio = new(2026, 6, 1);

    [TestInitialize]
    public void Inicializar()
    {
        _estadios = new List<Estadio>
        {
            new("Estadio 1", "Ciudad 1", 30000),
            new("Estadio 2", "Ciudad 2", 30000),
            new("Estadio 3", "Ciudad 3", 30000),
            new("Estadio 4", "Ciudad 4", 30000),
        };
    }

    [TestMethod]
    public void ReservarFecha_PrimerPartido_UsaPrimerEstadioYHoraBase()
    {
        var agenda = new ServicioAgendaEstadio(_estadios, cupoMaximoPorDia: 3);

        var (estadio, fechaHora) = agenda.ReservarFecha(FechaInicio);

        Assert.AreEqual("Estadio 1", estadio.Nombre);
        Assert.AreEqual(FechaInicio.ToDateTime(new TimeOnly(14, 0)), fechaHora);
    }

    [TestMethod]
    public void ReservarFecha_LlenaUnEstadioCompletoAntesDePasarAlSiguiente()
    {
        var agenda = new ServicioAgendaEstadio(_estadios, cupoMaximoPorDia: 3);

        var r1 = agenda.ReservarFecha(FechaInicio);
        var r2 = agenda.ReservarFecha(FechaInicio);
        var r3 = agenda.ReservarFecha(FechaInicio);
        var r4 = agenda.ReservarFecha(FechaInicio);

        Assert.AreEqual("Estadio 1", r1.estadio.Nombre);
        Assert.AreEqual("Estadio 1", r2.estadio.Nombre);
        Assert.AreEqual("Estadio 1", r3.estadio.Nombre);
        Assert.AreEqual("Estadio 2", r4.estadio.Nombre);
        Assert.AreEqual(FechaInicio.ToDateTime(new TimeOnly(14, 0)), r1.fechaHora);
        Assert.AreEqual(FechaInicio.ToDateTime(new TimeOnly(18, 0)), r2.fechaHora);
        Assert.AreEqual(FechaInicio.ToDateTime(new TimeOnly(22, 0)), r3.fechaHora);
        Assert.AreEqual(FechaInicio.ToDateTime(new TimeOnly(14, 0)), r4.fechaHora);
    }

    [TestMethod]
    public void ReservarFecha_CuartoPartido_PasaAlSiguienteEstadioYResetea()
    {
        var agenda = new ServicioAgendaEstadio(_estadios, cupoMaximoPorDia: 3);

        for (int i = 0; i < 3; i++) agenda.ReservarFecha(FechaInicio);
        var cuarto = agenda.ReservarFecha(FechaInicio);

        Assert.AreEqual("Estadio 2", cuarto.estadio.Nombre);
        Assert.AreEqual(FechaInicio.ToDateTime(new TimeOnly(14, 0)), cuarto.fechaHora);
    }

    [TestMethod]
    public void ReservarFecha_AlSuperarMaxPartidosPorDiaPorEstadio_AvanzaUnDia()
    {
        var agenda = new ServicioAgendaEstadio(_estadios, cupoMaximoPorDia: 3);

        for (int i = 0; i < 12; i++) agenda.ReservarFecha(FechaInicio);
        var trece = agenda.ReservarFecha(FechaInicio);

        Assert.AreEqual(FechaInicio.AddDays(1).ToDateTime(new TimeOnly(14, 0)), trece.fechaHora);
        Assert.AreEqual("Estadio 1", trece.estadio.Nombre);
    }

    [TestMethod]
    public void ReservarFecha_RespetaCupoMaximoPorEstadio()
    {
        var agenda = new ServicioAgendaEstadio(_estadios, cupoMaximoPorDia: 2);

        var reservas = new List<(Estadio estadio, DateTime fechaHora)>();
        for (int i = 0; i < 8; i++) reservas.Add(agenda.ReservarFecha(FechaInicio));

        var porEstadioYFecha = reservas.GroupBy(r => (r.fechaHora.Date, r.estadio.Nombre));
        foreach (var grupo in porEstadioYFecha)
            Assert.IsTrue(grupo.Count() <= 2, $"Estadio {grupo.Key.Nombre} en {grupo.Key.Date} tiene {grupo.Count()} partidos");
    }

    [TestMethod]
    public void ReservarFecha_HorariosSonMultiplosDeSeparacion()
    {
        var agenda = new ServicioAgendaEstadio(_estadios, cupoMaximoPorDia: 3);

        for (int i = 0; i < 12; i++)
        {
            var hora = agenda.ReservarFecha(FechaInicio).fechaHora.Hour;
            Assert.IsTrue(hora == 14 || hora == 18 || hora == 22);
        }
    }

    [TestMethod]
    public void ReservarFechasSimultaneas_DosEstadiosDistintosMismaHora()
    {
        var agenda = new ServicioAgendaEstadio(_estadios, cupoMaximoPorDia: 3);

        var (e1, e2, fecha) = agenda.ReservarFechasSimultaneas(FechaInicio);

        Assert.AreNotEqual(e1.Nombre, e2.Nombre);
        Assert.AreEqual(FechaInicio.ToDateTime(new TimeOnly(14, 0)), fecha);
    }

    [TestMethod]
    public void ReservarFechasSimultaneas_AlAgotarseLosEstadiosAvanzaAlDiaSiguiente()
    {
        var agenda = new ServicioAgendaEstadio(_estadios, cupoMaximoPorDia: 1);

        var (_, _, fecha1) = agenda.ReservarFechasSimultaneas(FechaInicio);
        var (_, _, fecha2) = agenda.ReservarFechasSimultaneas(FechaInicio);
        var (_, _, fecha3) = agenda.ReservarFechasSimultaneas(FechaInicio);

        Assert.AreEqual(FechaInicio, DateOnly.FromDateTime(fecha1));
        Assert.AreEqual(FechaInicio, DateOnly.FromDateTime(fecha2));
        Assert.AreEqual(FechaInicio.AddDays(1), DateOnly.FromDateTime(fecha3));
    }
}
