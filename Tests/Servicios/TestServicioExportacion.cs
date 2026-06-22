using Moq;
using Dominio;
using Repositorio.Interfaces;
using Servicio;

namespace Tests.Servicios
{
    [TestClass]
    public class TestServicioExportacion
    {
        private Mock<IRepositorioLogs> _mockRepoLogs;
        private Mock<IRepositorioPartido> _mockRepoPartido;
        private Mock<ServicioUsuario> _mockServicioUsuario; 
        
        private ServicioExportacion _servicio;
        private Usuario _usuarioAdmin;

        [TestInitialize]
        public void Setup()
        {
            _mockRepoLogs = new Mock<IRepositorioLogs>();
            _mockRepoPartido = new Mock<IRepositorioPartido>();
            _mockServicioUsuario = new Mock<ServicioUsuario>(null, null); 

            _servicio = new ServicioExportacion(
                _mockRepoLogs.Object, 
                _mockRepoPartido.Object, 
                _mockServicioUsuario.Object);

            _usuarioAdmin = new Usuario(
                "Juan", 
                "Perez", 
                "admin@test.com", 
                new DateOnly(1990, 1, 1), 
                "Password123!", 
                Roles.Administrador);

            _mockServicioUsuario.Setup(s => s.ObtenerUsuarioLogeado()).Returns(_usuarioAdmin);
        }
        
        [TestMethod]
        [ExpectedException(typeof(UnauthorizedAccessException))]
        public void ExportarLogsCsv_UsuarioSinPermisos_LanzaExcepcion()
        {
            var usuarioComun = new Usuario(
                "Pepe", 
                "Gomez", 
                "editor@test.com", 
                new DateOnly(1995, 5, 5), 
                "Password123!", 
                Roles.Editor); 

            _mockServicioUsuario.Setup(s => s.ObtenerUsuarioLogeado()).Returns(usuarioComun);

            _servicio.ExportarLogsCsv(DateTime.Now.AddDays(-1), DateTime.Now);
        }

        [TestMethod]
        [ExpectedException(typeof(UnauthorizedAccessException))]
        public void ExportarLogsCsv_UsuarioNoLogeado_LanzaExcepcion()
        {
            _mockServicioUsuario.Setup(s => s.ObtenerUsuarioLogeado()).Returns((Usuario)null);
            _servicio.ExportarLogsCsv(DateTime.Now.AddDays(-1), DateTime.Now);
        }
        
        [TestMethod]
        public void ExportarLogsCsv_RangoValidoConDatos_RetornaArchivoConContenido()
        {
            var desde = new DateTime(2026, 6, 1);
            var hasta = new DateTime(2026, 6, 30);
            
            var logsFalsos = new List<Log>
            {
                new Log("Login", "Inicio de sesión OK", "admin@test.com"),
                new Log("Exportar", "Exportación realizada", "periodista@test.com")
            };

            _mockRepoLogs.Setup(r => r.ObtenerPorRangoFecha(desde, hasta)).Returns(logsFalsos);

            var resultado = _servicio.ExportarLogsCsv(desde, hasta);

            Assert.IsNotNull(resultado);
            Assert.IsTrue(resultado.Length > 0);
            _mockRepoLogs.Verify(r => r.ObtenerPorRangoFecha(desde, hasta), Times.Once);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ExportarLogsCsv_RangoInvalido_LanzaExcepcion()
        {
            var desde = new DateTime(2026, 6, 30);
            var hasta = new DateTime(2026, 6, 1); 
            _servicio.ExportarLogsCsv(desde, hasta);
        }

        [TestMethod]
        public void ExportarLogsCsv_SinDatosEnRango_RetornaArchivoSoloConEncabezados()
        {
            var desde = new DateTime(2026, 6, 1);
            var hasta = new DateTime(2026, 6, 30);
            
            _mockRepoLogs.Setup(r => r.ObtenerPorRangoFecha(desde, hasta)).Returns(new List<Log>()); 

            var resultado = _servicio.ExportarLogsCsv(desde, hasta);

            Assert.IsNotNull(resultado);
            Assert.IsTrue(resultado.Length > 0);
        }
        
        [TestMethod]
        public void ExportarFixtureXlsx_RangoValidoConDatos_RetornaArchivoConContenido()
        {
            var desde = new DateTime(2026, 6, 1);
            var hasta = new DateTime(2026, 6, 30);
            
            var equipoLocal = new Equipo("Uruguay", Confederacion.CONMEBOL, 1600, "uru.png");
            var equipoVisitante = new Equipo("Brasil", Confederacion.CONMEBOL, 1800, "bra.png");
            
            var estadio = new Estadio("Centenario", "Montevideo", 60000); 

            var partidoSimulado = new Partido(new DateTime(2026, 6, 15), estadio, equipoLocal, equipoVisitante, Fase.Octavos, "Octavos de Final");
            
            partidoSimulado.RegistrarResultado(2, 0);

            var partidosFalsos = new List<Partido> { partidoSimulado };

            _mockRepoPartido.Setup(r => r.ObtenerPorRangoFecha(desde, hasta)).Returns(partidosFalsos);

            var resultado = _servicio.ExportarFixtureXlsx(desde, hasta);

            Assert.IsNotNull(resultado);
            Assert.IsTrue(resultado.Length > 0);
            _mockRepoPartido.Verify(r => r.ObtenerPorRangoFecha(desde, hasta), Times.Once);
        }
        [TestMethod]
public void ExportarLogsXlsx_RangoValidoConDatos_RetornaArchivoConContenido()
{
    var desde = new DateTime(2026, 6, 1);
    var hasta = new DateTime(2026, 6, 30);
    
    var logsFalsos = new List<Log>
    {
        new Log("Login", "Inicio de sesión OK", "admin@test.com"),
        new Log("Exportar", "Exportación a Excel realizada", "periodista@test.com")
    };

    _mockRepoLogs.Setup(r => r.ObtenerPorRangoFecha(desde, hasta)).Returns(logsFalsos);

    var resultado = _servicio.ExportarLogsXlsx(desde, hasta);

    Assert.IsNotNull(resultado);
    Assert.IsTrue(resultado.Length > 0);
    _mockRepoLogs.Verify(r => r.ObtenerPorRangoFecha(desde, hasta), Times.Once);
}

[TestMethod]
public void ExportarLogsXlsx_SinDatosEnRango_RetornaArchivoSoloConEncabezados()
{
    var desde = new DateTime(2026, 6, 1);
    var hasta = new DateTime(2026, 6, 30);
    
    _mockRepoLogs.Setup(r => r.ObtenerPorRangoFecha(desde, hasta)).Returns(new List<Log>()); 

    var resultado = _servicio.ExportarLogsXlsx(desde, hasta);

    Assert.IsNotNull(resultado);
    Assert.IsTrue(resultado.Length > 0, "El archivo debe contener al menos los encabezados de las columnas.");
}


// --- TESTS PARA ExportarFixtureCsv ---

[TestMethod]
public void ExportarFixtureCsv_RangoValidoConDatos_RetornaArchivoConContenido()
{
    var desde = new DateTime(2026, 6, 1);
    var hasta = new DateTime(2026, 6, 30);
    
    var equipoLocal = new Equipo("Uruguay", Confederacion.CONMEBOL, 1600, "uru.png");
    var equipoVisitante = new Equipo("Brasil", Confederacion.CONMEBOL, 1800, "bra.png");
    var estadio = new Estadio("Centenario", "Montevideo", 60000); 

    var partidoSimulado = new Partido(new DateTime(2026, 6, 15), estadio, equipoLocal, equipoVisitante, Fase.Octavos, "Octavos de Final");
    partidoSimulado.RegistrarResultado(2, 0);

    var partidosFalsos = new List<Partido> { partidoSimulado };

    _mockRepoPartido.Setup(r => r.ObtenerPorRangoFecha(desde, hasta)).Returns(partidosFalsos);

    var resultado = _servicio.ExportarFixtureCsv(desde, hasta);

    Assert.IsNotNull(resultado);
    Assert.IsTrue(resultado.Length > 0);
    _mockRepoPartido.Verify(r => r.ObtenerPorRangoFecha(desde, hasta), Times.Once);
}

[TestMethod]
[ExpectedException(typeof(ArgumentException))]
public void ExportarFixtureCsv_RangoInvalido_LanzaExcepcion()
{
    // Rango invertido: desde es mayor que hasta
    var desde = new DateTime(2026, 6, 30);
    var hasta = new DateTime(2026, 6, 1); 
    
    _servicio.ExportarFixtureCsv(desde, hasta);
}

[TestMethod]
public void ExportarFixtureCsv_SinDatosEnRango_RetornaArchivoSoloConEncabezados()
{
    var desde = new DateTime(2026, 6, 1);
    var hasta = new DateTime(2026, 6, 30);
    
    _mockRepoPartido.Setup(r => r.ObtenerPorRangoFecha(desde, hasta)).Returns(new List<Partido>()); 

    var resultado = _servicio.ExportarFixtureCsv(desde, hasta);

    Assert.IsNotNull(resultado);
    Assert.IsTrue(resultado.Length > 0, "El CSV generado debe contener al menos la fila de encabezados.");
}
    }
}