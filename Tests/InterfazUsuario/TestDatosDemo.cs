using Dominio;
using InterfazUsuario;
using InterfazUsuario.Data;
using Microsoft.EntityFrameworkCore;
using Repositorio;
using Repositorio.DataAccess;
using Servicio;

namespace Tests.InterfazUsuario;

[TestClass]
public class TestDatosDemo
{
    [TestMethod]
    public void Cargar_DejaUnMundialJugadoYConTodasLasBanderas()
    {
        using var context = new SqlContext(new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        context.Database.EnsureCreated();
        var equipos = new RepositorioEquipo(context);
        var estadios = new RepositorioEstadio(context);
        var partidos = new RepositorioPartido(context);
        var grupos = new RepositorioGrupo(context);
        var parametros = new RepositorioParametrosFixture(context);
        var logs = new ServicioLogs(new RepositorioLogs(context));
        var usuarios = new ServicioUsuario(new RepositorioUsuario(context));
        IMotorSimulacion[] motores = [new MotorProbabilistico(), new MotorAleatorio()];
        var simulacion = new ServicioSimulacion(partidos, equipos, new ServicioRanking(), motores, parametros);

        DatosDemo.Cargar(context,
            new ServicioFixture(equipos, estadios, partidos, grupos, parametros, motores, logs, usuarios),
            new ServicioCruces(grupos, partidos, estadios, new ServicioEstadisticas(partidos), logs, usuarios, simulacion));

        Assert.AreEqual(48, context.equipos.Count());
        Assert.AreEqual(16, context.estadios.Count());
        Assert.AreEqual(104, context.partidos.ToList().Count(p => p.Jugado));
        Assert.IsNotNull(context.partidos.Single(p => p.Fase == Fase.Final).Vencedor);
        Assert.AreEqual(48, context.equipos.ToList().Select(Banderas.De).OfType<string>().Distinct().Count());
    }

    [TestMethod]
    public void Bandera_LaSubidaAManoTienePrioridad()
    {
        Assert.AreEqual("data:propia", Banderas.De(new Equipo("Uruguay", Confederacion.CONMEBOL, 1650, "data:propia")));
        Assert.AreEqual("banderas/uy.svg", Banderas.De(new Equipo("Uruguay", Confederacion.CONMEBOL, 1650)));
        Assert.IsNull(Banderas.De(new Equipo("UEFA_01", Confederacion.UEFA, 1650)));
    }
}
