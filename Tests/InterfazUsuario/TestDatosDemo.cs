using Dominio;
using Dtos;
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
    public void BaseDemo_EmpiezaListaParaSortearYConTodasLasBanderas()
    {
        using var visita = new BaseDemo();
        using var context = Abrir(visita);

        Assert.AreEqual(48, context.equipos.Count());
        Assert.AreEqual(16, context.estadios.Count());
        Assert.AreEqual(12, context.grupos.Count());
        Assert.AreEqual(3, context.usuarios.Count());
        Assert.AreEqual(0, context.partidos.Count());
        Assert.AreEqual(48, context.equipos.ToList().Select(Banderas.De).OfType<string>().Distinct().Count());
    }

    [TestMethod]
    public void BaseDemo_CadaVisitaTieneLaSuyaYSeBorraAlTerminar()
    {
        var una = new BaseDemo();
        using var otra = new BaseDemo();
        using (var context = Abrir(una))
        {
            context.equipos.RemoveRange(context.equipos);
            context.SaveChanges();
        }

        using (var context = Abrir(otra)) Assert.AreEqual(48, context.equipos.Count());
        una.Dispose();
        using (var context = Abrir(una)) Assert.AreEqual(0, context.usuarios.Count());
    }

    [TestMethod]
    public void Importar_RecuperaUnMundialJugadoYPermiteSeguir()
    {
        using var antes = new BaseDemo();
        using (var context = Abrir(antes)) JugarMundial(context);
        var copia = antes.Exportar();

        using var despues = new BaseDemo();
        Assert.IsTrue(despues.Importar(copia));

        Assert.AreEqual(copia, despues.Exportar());
        using (var context = Abrir(despues))
        {
            var final = new RepositorioPartido(context).ObtenerTodos().Single(p => p.Fase == Fase.Final);
            Assert.IsNotNull(final.Vencedor);
            Assert.IsNotNull(final.Estadio);
            Assert.IsTrue(new RepositorioGrupo(context).ObtenerTodos().All(g => g.Equipos.Count == 4));
            context.estadios.Add(new Estadio("Centenario", "Montevideo", 60000));
            context.notificaciones.Add(new Notificacion(final.Id, "Nueva"));
            context.logs.Add(new Log("Nueva", "", "Alguien"));
            context.SaveChanges();
            Assert.AreEqual(17, context.estadios.Count());
        }
    }

    [TestMethod]
    [DataRow("esto no es una copia")]
    [DataRow("null")]
    [DataRow("{\"Dominio.Otro\":[{\"Id\":1}]}")]
    [DataRow("{\"Dominio.Equipo\":[{\"Id\":1}]}")]
    [DataRow("{\"Dominio.Equipo\":[{\"Id\":1},{\"Id\":1}]}")]
    public void Importar_CopiaInservible_DejaLosDatosComoEstaban(string copia)
    {
        using var visita = new BaseDemo();
        var antes = visita.Exportar();

        Assert.IsFalse(visita.Importar(copia));

        Assert.AreEqual(antes, visita.Exportar());
    }

    [TestMethod]
    public void Bandera_LaSubidaAManoTienePrioridad()
    {
        Assert.AreEqual("data:propia", Banderas.De(new Equipo("Uruguay", Confederacion.CONMEBOL, 1650, "data:propia")));
        Assert.AreEqual("banderas/uy.svg", Banderas.De(new Equipo("Uruguay", Confederacion.CONMEBOL, 1650)));
        Assert.IsNull(Banderas.De(new Equipo("UEFA_01", Confederacion.UEFA, 1650)));
    }

    private static void JugarMundial(SqlContext context)
    {
        var equipos = new RepositorioEquipo(context);
        var estadios = new RepositorioEstadio(context);
        var partidos = new RepositorioPartido(context);
        var grupos = new RepositorioGrupo(context);
        var parametros = new RepositorioParametrosFixture(context);
        var logs = new ServicioLogs(new RepositorioLogs(context));
        var usuarios = new ServicioUsuario(new RepositorioUsuario(context));
        IMotorSimulacion[] motores = [new MotorProbabilistico(), new MotorAleatorio()];
        var simulacion = new ServicioSimulacion(partidos, equipos, new ServicioRanking(), motores, parametros);
        new ServicioFixture(equipos, estadios, partidos, grupos, parametros, motores, logs, usuarios).GenerarFixture(new ParametrosFixtureDto
        {
            SemillaFixture = 2026, FechaInicioTorneo = new DateOnly(2026, 6, 1), MaxPartidosPorDia = 3,
            SeparacionEntreFechas = 3, MotorSimulacion = "Probabilístico"
        });
        new ServicioCruces(grupos, partidos, estadios, new ServicioEstadisticas(partidos), logs, usuarios, simulacion).SimularTorneo(2026);
    }

    private static SqlContext Abrir(BaseDemo visita)
    {
        var opciones = new DbContextOptionsBuilder<SqlContext>();
        visita.Configurar(opciones);
        return new SqlContext(opciones.Options);
    }
}
