using Dominio;
using Microsoft.EntityFrameworkCore;
using Repositorio;
using Repositorio.DataAccess;
using Servicio;

namespace Tests.Servicios;

[TestClass]
public class TestServicioNotificacion
{
    private RepositorioNotificacion _repositorioNotificacion = null!;
    private RepositorioUsuario _repositorioUsuario = null!;
    private ServicioNotificacion _servicio = null!;
    private SqlContext _context = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
        _repositorioUsuario = new RepositorioUsuario(_context);
        _repositorioNotificacion = new RepositorioNotificacion(_context);
        _servicio = new ServicioNotificacion(_repositorioNotificacion, _repositorioUsuario);
    }

    [TestMethod]
    public void NotificarResultadoCargado_CreaNotificacionGeneralParaPeriodistas()
    {
        _repositorioUsuario.Agregar(new Usuario("Per", "Iodista", "periodista@test.com",
            new DateOnly(1990, 1, 1), "Periodista123!", Roles.Periodista));
        _repositorioUsuario.Agregar(new Usuario("Otra", "Periodista", "otra@test.com",
            new DateOnly(1990, 1, 1), "Periodista123!", Roles.Periodista));
        _repositorioUsuario.Agregar(new Usuario("Edi", "Tor", "editor@test.com",
            new DateOnly(1990, 1, 1), "Editor123!", Roles.Editor));

        var partido = new Partido(
            DateTime.Now,
            new Estadio("Est1", "Ciudad", 30000),
            new Equipo("Local", Confederacion.UEFA, 1500),
            new Equipo("Visitante", Confederacion.UEFA, 1400),
            Grupos.A,
            3,
            1)
        {
            Id = 10
        };

        _servicio.NotificarResultadoCargado(partido);

        var notificacionesPeriodista = _servicio.ObtenerNotificaciones("periodista@test.com").ToList();
        var notificacionesOtraPeriodista = _servicio.ObtenerNotificaciones("otra@test.com").ToList();
        var notificacionesEditor = _servicio.ObtenerNotificaciones("editor@test.com").ToList();
        Assert.AreEqual(1, notificacionesPeriodista.Count);
        Assert.AreEqual(1, notificacionesOtraPeriodista.Count);
        Assert.AreEqual(0, notificacionesEditor.Count);
        Assert.AreEqual(notificacionesPeriodista[0].Id, notificacionesOtraPeriodista[0].Id);
        Assert.IsFalse(notificacionesPeriodista[0].Leida);
        Assert.AreEqual(10, notificacionesPeriodista[0].PartidoId);
        Assert.IsTrue(notificacionesPeriodista[0].Mensaje.Contains("Local 3 - 1 Visitante"));
    }

    [TestMethod]
    public void MarcarComoLeida_CuandoUsuarioEsPeriodista_ActualizaEstado()
    {
        _repositorioUsuario.Agregar(new Usuario("Per", "Iodista", "periodista@test.com",
            new DateOnly(1990, 1, 1), "Periodista123!", Roles.Periodista));
        _repositorioNotificacion.Agregar(new Notificacion(1, "Resultado cargado"));
        var notificacion = _servicio.ObtenerNotificaciones("periodista@test.com").First();

        _servicio.MarcarComoLeida(notificacion.Id, "periodista@test.com");

        var actualizada = _servicio.ObtenerNotificaciones("periodista@test.com").First();
        Assert.IsTrue(actualizada.Leida);
    }

    [TestMethod]
    public void MarcarComoLeida_CuandoUsuarioNoEsPeriodista_LanzaUnauthorizedAccessException()
    {
        _repositorioUsuario.Agregar(new Usuario("Per", "Iodista", "periodista@test.com",
            new DateOnly(1990, 1, 1), "Periodista123!", Roles.Periodista));
        _repositorioUsuario.Agregar(new Usuario("Edi", "Tor", "editor@test.com",
            new DateOnly(1990, 1, 1), "Editor123!", Roles.Editor));
        _repositorioNotificacion.Agregar(new Notificacion(1, "Resultado cargado"));
        var notificacion = _servicio.ObtenerNotificaciones("periodista@test.com").First();

        Assert.ThrowsException<UnauthorizedAccessException>(() =>
            _servicio.MarcarComoLeida(notificacion.Id, "editor@test.com"));
    }
    [TestMethod]
public void Agregar_CuandoNotificacionEsNull_LanzaArgumentNullException()
{
    Assert.ThrowsException<ArgumentNullException>(() => _repositorioNotificacion.Agregar(null!));
}

[TestMethod]
public void Actualizar_CuandoNotificacionEsNull_LanzaArgumentNullException()
{
    Assert.ThrowsException<ArgumentNullException>(() => _repositorioNotificacion.Actualizar(null!));
}

[TestMethod]
public void Actualizar_CuandoNotificacionNoExiste_LanzaInvalidOperationException()
{
    var notificacionInexistente = new Notificacion(1, "Resultado parcial") { Id = 999 };

    Assert.ThrowsException<InvalidOperationException>(() => _repositorioNotificacion.Actualizar(notificacionInexistente));
}

[TestMethod]
public void Actualizar_CuandoExiste_ModificaTodosLosCamposCorrectamente()
{
    var notificacion = new Notificacion(1, "Mensaje Original") { Leida = false, FechaCreacion = DateTime.UtcNow.AddHours(-1) };
    _repositorioNotificacion.Agregar(notificacion);

    var nuevaFecha = DateTime.UtcNow;
    notificacion.Mensaje = "Mensaje Modificado";
    notificacion.Leida = true;
    notificacion.PartidoId = 5;
    notificacion.FechaCreacion = nuevaFecha;

    _repositorioNotificacion.Actualizar(notificacion);

    var obtenida = _repositorioNotificacion.Obtener(notificacion.Id);
    Assert.IsNotNull(obtenida);
    Assert.IsTrue(obtenida.Leida);
    Assert.AreEqual("Mensaje Modificado", obtenida.Mensaje);
    Assert.AreEqual(5, obtenida.PartidoId);
    Assert.AreEqual(nuevaFecha, obtenida.FechaCreacion);
}

[TestMethod]
public void ObtenerTodas_RetornaNotificacionesOrdenadasPorFechaDescendente()
{
    var fechaBase = DateTime.UtcNow;
    var n1 = new Notificacion(1, "Antigua") { FechaCreacion = fechaBase.AddDays(-2) };
    var n2 = new Notificacion(2, "Reciente") { FechaCreacion = fechaBase };
    var n3 = new Notificacion(3, "Intermedia") { FechaCreacion = fechaBase.AddDays(-1) };

    _repositorioNotificacion.Agregar(n1);
    _repositorioNotificacion.Agregar(n2);
    _repositorioNotificacion.Agregar(n3);

    var resultado = _repositorioNotificacion.ObtenerTodas().ToList();

    Assert.AreEqual(3, resultado.Count);
    Assert.AreEqual(n2.Id, resultado[0].Id);
    Assert.AreEqual(n3.Id, resultado[1].Id);
    Assert.AreEqual(n1.Id, resultado[2].Id);
}

[TestMethod]
public void NotificarResultadoCargado_PartidoNull_LanzaArgumentNullException()
{
    Assert.ThrowsException<ArgumentNullException>(() => _servicio.NotificarResultadoCargado(null!));
}

[TestMethod]
public void MarcarComoLeida_NotificacionInexistente_LanzaInvalidOperationException()
{
    Assert.ThrowsException<InvalidOperationException>(() => _servicio.MarcarComoLeida(999, "periodista@test.com"));
}


[TestMethod]
public void MarcarTodasComoLeidas_UsuarioNoEsPeriodista_LanzaUnauthorizedAccessException()
{
    _repositorioUsuario.Agregar(new Usuario("Edi", "Tor", "editor@test.com", new DateOnly(1990, 1, 1), "Editor123!", Roles.Editor));
    
    Assert.ThrowsException<UnauthorizedAccessException>(() => _servicio.MarcarTodasComoLeidas("editor@test.com"));
}

[TestMethod]
public void MarcarTodasComoLeidas_ConNotificacionesPendientes_ActualizaTodasALeidas()
{
    _repositorioUsuario.Agregar(new Usuario("Per", "Iodista", "periodista@test.com", new DateOnly(1990, 1, 1), "Pass123!", Roles.Periodista));
    
    _repositorioNotificacion.Agregar(new Notificacion(1, "Mensaje 1") { Leida = false });
    _repositorioNotificacion.Agregar(new Notificacion(2, "Mensaje 2") { Leida = false });
    _repositorioNotificacion.Agregar(new Notificacion(3, "Mensaje 3") { Leida = true }); // Ya leída previamente

    _servicio.MarcarTodasComoLeidas("periodista@test.com");

    var notificaciones = _repositorioNotificacion.ObtenerTodas().ToList();
    Assert.IsTrue(notificaciones.All(n => n.Leida), "Todas las notificaciones deberían estar marcadas como leídas.");
}

[TestMethod]
public void MarcarTodasComoLeidas_SinNotificacionesPendientes_NoHaceNadaYNoFalla()
{
    _repositorioUsuario.Agregar(new Usuario("Per", "Iodista", "periodista@test.com", new DateOnly(1990, 1, 1), "Pass123!", Roles.Periodista));
    
    _repositorioNotificacion.Agregar(new Notificacion(1, "Mensaje 1") { Leida = true }); // Solo hay leídas

    _servicio.MarcarTodasComoLeidas("periodista@test.com");

    var notificaciones = _repositorioNotificacion.ObtenerTodas().ToList();
    Assert.IsTrue(notificaciones.All(n => n.Leida), "El estado debe mantenerse en leído sin lanzar excepciones.");
}
[TestMethod]
public void NotificarResultadoCargado_PartidoNoJugado_NoCreaNotificacion()
{
    var partidoNoJugado = new Partido(
        DateTime.Now,
        new Estadio("Est", "Ciudad", 30000), // <-- Corregido a 30000 para cumplir con la validación del dominio
        new Equipo("Local", Confederacion.CONMEBOL, 1500),
        new Equipo("Visitante", Confederacion.CONMEBOL, 1400),
        Grupos.A);

    _servicio.NotificarResultadoCargado(partidoNoJugado);

    var notificaciones = _repositorioNotificacion.ObtenerTodas().ToList();
    Assert.AreEqual(0, notificaciones.Count, "No se debe crear una notificación si el partido no está jugado.");
}

[TestMethod]
public void NotificarResultadoCargado_ConDefinicionPorPenales_IncluyeGanadorEnElMensaje()
{
    _repositorioUsuario.Agregar(new Usuario("Per", "Iodista", "periodista@test.com", new DateOnly(1990, 1, 1), "Pass123!", Roles.Periodista));
    
    var equipoLocal = new Equipo("Local", Confederacion.CONMEBOL, 1500);
    var equipoVisitante = new Equipo("Visitante", Confederacion.CONMEBOL, 1400);
    
    var partido = new Partido(DateTime.Now, new Estadio("Est", "Ciudad", 30000), equipoLocal, equipoVisitante, Grupos.A, 1, 1)
    {
        Id = 20,
        DefinicionPenales = true,
        Vencedor = equipoLocal
    };

    _servicio.NotificarResultadoCargado(partido);

    var notificacion = _servicio.ObtenerNotificaciones("periodista@test.com").First();
    Assert.IsTrue(notificacion.Mensaje.Contains("Ganador por penales: Local"), "El mensaje debe indicar quién ganó por penales.");
}
}
