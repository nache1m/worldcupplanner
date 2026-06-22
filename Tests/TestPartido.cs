using Dominio;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests;

[TestClass]
public class TestPartido
{
    private Equipo equipoLocal = new Equipo("Argentina", Confederacion.CONMEBOL, 1500);
    private Equipo equipoVisitante = new Equipo("Brasil", Confederacion.CONMEBOL, 1400);
    private Estadio estadio = new Estadio("Estadio Centenario", "Montevideo", 60000);
    private DateTime fecha = new DateTime(2026, 6, 15, 18, 0, 0);

    [TestMethod]
    public void Partido_SeCreaCorrectamente()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);

        Assert.AreEqual(0, partido.Id);
        Assert.AreEqual(fecha, partido.Fecha);
        Assert.AreEqual(estadio, partido.Estadio);
        Assert.AreEqual(equipoLocal, partido.EquipoLocal);
        Assert.AreEqual(equipoVisitante, partido.EquipoVisitante);
        Assert.AreEqual(Grupos.A, partido.Grupo);
        Assert.IsNull(partido.GolesLocal);
        Assert.IsNull(partido.GolesVisitante);
        Assert.IsNull(partido.Vencedor);
    }

    [TestMethod]
    public void Partido_SeCreaConGoles()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A, 2, 1);

        Assert.AreEqual(2, partido.GolesLocal);
        Assert.AreEqual(1, partido.GolesVisitante);
    }

    [TestMethod]
    public void Partido_EstadioNoPuedeSerNull()
    {
        Assert.ThrowsException<ArgumentNullException>(() =>
            new Partido(fecha, null!, equipoLocal, equipoVisitante, Grupos.A));
    }

    [TestMethod]
    public void Partido_EquipoLocalNoPuedeSerNull()
    {
        Assert.ThrowsException<ArgumentNullException>(() =>
            new Partido(fecha, estadio, null!, equipoVisitante, Grupos.A));
    }

    [TestMethod]
    public void Partido_EquipoVisitanteNoPuedeSerNull()
    {
        Assert.ThrowsException<ArgumentNullException>(() =>
            new Partido(fecha, estadio, equipoLocal, null!, Grupos.A));
    }

    [TestMethod]
    public void Partido_NoPermiteMismoEquipoComoLocalYVisitante()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new Partido(fecha, estadio, equipoLocal, equipoLocal, Grupos.A));
    }

    [TestMethod]
    public void Partido_GrupoAEsValido()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);
        Assert.AreEqual(Grupos.A, partido.Grupo);
    }

    [TestMethod]
    public void Partido_GrupoLEsValido()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.L);
        Assert.AreEqual(Grupos.L, partido.Grupo);
    }

    [TestMethod]
    public void Partido_GolesLocalNoNegativo()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A, -1, 0));
    }

    [TestMethod]
    public void Partido_GolesVisitanteNoNegativo()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A, 0, -1));
    }

    [TestMethod]
    public void Partido_VencedorEsEquipoLocalCuandoGanaLocal()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A, 2, 1);
        Assert.AreEqual(equipoLocal, partido.Vencedor);
    }

    [TestMethod]
    public void Partido_VencedorEsEquipoVisitanteCuandoGanaVisitante()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A, 0, 1);
        Assert.AreEqual(equipoVisitante, partido.Vencedor);
    }

    [TestMethod]
    public void Partido_VencedorEsNullCuandoEmpate()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A, 1, 1);
        Assert.IsNull(partido.Vencedor);
    }

    [TestMethod]
    public void Partido_VencedorEsNullSinGoles()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);
        Assert.IsNull(partido.Vencedor);
    }

    [TestMethod]
    public void RegistrarResultado_FaseGrupos_GanaLocal_AsignaVencedorYNoDefinicionPenales()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);

        partido.RegistrarResultado(2, 1);

        Assert.AreEqual(equipoLocal, partido.Vencedor);
        Assert.IsFalse(partido.DefinicionPenales);
        Assert.AreEqual(2, partido.GolesLocal);
        Assert.AreEqual(1, partido.GolesVisitante);
    }

    [TestMethod]
    public void RegistrarResultado_FaseGrupos_GanaVisitante_AsignaVencedor()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);

        partido.RegistrarResultado(0, 3);

        Assert.AreEqual(equipoVisitante, partido.Vencedor);
    }

    [TestMethod]
    public void RegistrarResultado_FaseGrupos_Empate_DejaVencedorEnNull()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);

        partido.RegistrarResultado(1, 1);

        Assert.IsNull(partido.Vencedor);
        Assert.IsFalse(partido.DefinicionPenales);
    }

    [TestMethod]
    public void RegistrarResultado_Eliminatoria_EmpateConVencedorEnPenales_AsignaVencedor()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Fase.Octavos, "C1");

        partido.RegistrarResultado(1, 1, equipoVisitante);

        Assert.IsTrue(partido.DefinicionPenales);
        Assert.AreEqual(equipoVisitante, partido.Vencedor);
    }

    [TestMethod]
    public void RegistrarResultado_Eliminatoria_EmpateSinVencedorEnPenales_LanzaExcepcion()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Fase.Octavos, "C1");

        Assert.ThrowsException<ArgumentException>(() => partido.RegistrarResultado(1, 1));
    }

    [TestMethod]
    public void RegistrarResultado_Eliminatoria_GanaLocalSinPenales()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Fase.Semifinal, "S1");

        partido.RegistrarResultado(3, 1);

        Assert.AreEqual(equipoLocal, partido.Vencedor);
        Assert.IsFalse(partido.DefinicionPenales);
    }

    [TestMethod]
    public void RegistrarResultado_GolesNull_LimpiaVencedorYGoles()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A, 2, 1);

        partido.RegistrarResultado(null, null);

        Assert.IsNull(partido.Vencedor);
        Assert.IsNull(partido.GolesLocal);
        Assert.IsNull(partido.GolesVisitante);
        Assert.IsFalse(partido.DefinicionPenales);
    }

    [TestMethod]
    public void RegistrarResultado_SobreescribeResultadoAnterior()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A, 2, 1);
        Assert.AreEqual(equipoLocal, partido.Vencedor);

        partido.RegistrarResultado(0, 4);

        Assert.AreEqual(equipoVisitante, partido.Vencedor);
        Assert.AreEqual(0, partido.GolesLocal);
        Assert.AreEqual(4, partido.GolesVisitante);
    }

    [TestMethod]
    public void RegistrarResultado_EliminatoriaPasaAEmpate_ActivaDefinicionPenales()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Fase.Octavos, "C1");
        partido.RegistrarResultado(2, 1);
        Assert.IsFalse(partido.DefinicionPenales);

        partido.RegistrarResultado(2, 2, equipoLocal);

        Assert.IsTrue(partido.DefinicionPenales);
    }

    [TestMethod]
    public void RegistrarResultado_EliminatoriaPasaDeEmpateAGanador_DesactivaDefinicionPenales()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Fase.Octavos, "C1");
        partido.RegistrarResultado(1, 1, equipoLocal);
        Assert.IsTrue(partido.DefinicionPenales);

        partido.RegistrarResultado(3, 1);

        Assert.IsFalse(partido.DefinicionPenales);
        Assert.AreEqual(equipoLocal, partido.Vencedor);
    }

    [TestMethod]
    public void PartidoEliminatoria_SeCreaConFaseYEtiqueta()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Fase.Cuartos, "D1");

        Assert.AreEqual(Fase.Cuartos, partido.Fase);
        Assert.AreEqual("D1", partido.Etiqueta);
        Assert.IsNull(partido.Grupo);
        Assert.IsNull(partido.GolesLocal);
        Assert.IsNull(partido.GolesVisitante);
        Assert.IsNull(partido.Vencedor);
    }

    [TestMethod]
    public void PartidoEliminatoria_EstadioNoPuedeSerNull()
    {
        Assert.ThrowsException<ArgumentNullException>(() =>
            new Partido(fecha, null!, equipoLocal, equipoVisitante, Fase.Octavos, "C1"));
    }

    [TestMethod]
    public void PartidoEliminatoria_EquipoLocalNoPuedeSerNull()
    {
        Assert.ThrowsException<ArgumentNullException>(() =>
            new Partido(fecha, estadio, null!, equipoVisitante, Fase.Octavos, "C1"));
    }

    [TestMethod]
    public void PartidoEliminatoria_EquipoVisitanteNoPuedeSerNull()
    {
        Assert.ThrowsException<ArgumentNullException>(() =>
            new Partido(fecha, estadio, equipoLocal, null!, Fase.Octavos, "C1"));
    }

    [TestMethod]
    public void PartidoEliminatoria_NoPermiteMismoEquipoComoLocalYVisitante()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new Partido(fecha, estadio, equipoLocal, equipoLocal, Fase.Octavos, "C1"));
    }

    [TestMethod]
    public void Jugado_RetornaFalse_SiAlgunGolEsNull()
    {
        var sinGoles = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);
        Assert.IsFalse(sinGoles.Jugado);
    }

    [TestMethod]
    public void Jugado_RetornaTrue_CuandoAmbosGolesEstanCargados()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A, 2, 1);
        Assert.IsTrue(partido.Jugado);
    }

    [TestMethod]
    public void Partido_SeCreaSinTarjetas()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);

        Assert.AreEqual(0, partido.AmarillasLocal);
        Assert.AreEqual(0, partido.RojasLocal);
        Assert.AreEqual(0, partido.AmarillasVisitante);
        Assert.AreEqual(0, partido.RojasVisitante);
    }

    [TestMethod]
    public void RegistrarTarjetas_AsignaCantidadesPorEquipo()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);

        partido.RegistrarTarjetas(3, 1, 2, 0);

        Assert.AreEqual(3, partido.AmarillasLocal);
        Assert.AreEqual(1, partido.RojasLocal);
        Assert.AreEqual(2, partido.AmarillasVisitante);
        Assert.AreEqual(0, partido.RojasVisitante);
    }

    [TestMethod]
    public void RegistrarTarjetas_SobreescribeValoresAnteriores()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);
        partido.RegistrarTarjetas(3, 1, 2, 0);

        partido.RegistrarTarjetas(0, 0, 1, 1);

        Assert.AreEqual(0, partido.AmarillasLocal);
        Assert.AreEqual(0, partido.RojasLocal);
        Assert.AreEqual(1, partido.AmarillasVisitante);
        Assert.AreEqual(1, partido.RojasVisitante);
    }

    [TestMethod]
    public void RegistrarTarjetas_AmarillasLocalNegativa_LanzaExcepcion()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);

        Assert.ThrowsException<ArgumentException>(() => partido.RegistrarTarjetas(-1, 0, 0, 0));
    }

    [TestMethod]
    public void RegistrarTarjetas_RojasVisitanteNegativa_LanzaExcepcion()
    {
        var partido = new Partido(fecha, estadio, equipoLocal, equipoVisitante, Grupos.A);

        Assert.ThrowsException<ArgumentException>(() => partido.RegistrarTarjetas(0, 0, 0, -1));
    }
}
