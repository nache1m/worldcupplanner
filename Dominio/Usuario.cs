namespace Dominio;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Email { get; set; }
    public DateOnly FechaNacimiento { get; set; }
    public string Contrasena { get; set; }
    public Roles Roles { get; set; }

    private Usuario() { }

    public Usuario(string nombre, string apellido, string email, DateOnly fechaNacimiento, string contrasena,
        Roles roles = Roles.Editor)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(apellido))
            throw new ArgumentException("El apellido es obligatorio.");

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("El email es obligatorio.");

        if (string.IsNullOrWhiteSpace(contrasena))
            throw new ArgumentException("La contraseña es obligatoria.");

        ValidarContrasena(contrasena);
    
        Nombre = nombre;
        Apellido = apellido;
        Email = email;
        FechaNacimiento = fechaNacimiento;
        Contrasena = HashContrasena(contrasena);
        Roles = roles;
    }

    private static void ValidarContrasena(string contrasena)
    {
        if (contrasena.Length < 8)
            throw new ArgumentException("La contraseña debe tener al menos 8 caracteres.");

        if (!contrasena.Any(char.IsUpper))
            throw new ArgumentException("La contraseña debe incluir al menos una mayúscula.");

        if (!contrasena.Any(char.IsLower))
            throw new ArgumentException("La contraseña debe incluir al menos una minúscula.");

        if (!contrasena.Any(char.IsDigit))
            throw new ArgumentException("La contraseña debe incluir al menos un número.");

        if (!contrasena.Any(c => "!@#$%&*()-_=+[]{};:,.?/\\|<>".Contains(c)))
            throw new ArgumentException("La contraseña debe incluir al menos un carácter especial.");
    }

    public static string HashContrasena(string contrasena)
    {
        return Convert.ToBase64String(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(contrasena)));
    }
    
    public void CambiarContrasena(string nuevaContrasena)
    {
        ValidarContrasena(nuevaContrasena);
        Contrasena = HashContrasena(nuevaContrasena);
    }

    private bool EsAdmin => Roles.HasFlag(Roles.Administrador);

    public bool PuedeGestionarUsuarios() => EsAdmin;
    public bool PuedeGestionarEquipos() => EsAdmin;
    public bool PuedeGestionarEstadios() => EsAdmin;
    public bool PuedeGestionarYGenerarEquipos() => EsAdmin;
    public bool PuedeVerLogsSistema() => EsAdmin;

    public bool PuedeGenerarFixture() => EsAdmin || Roles.HasFlag(Roles.Editor);
    public bool PuedeConsultarFixture() => EsAdmin || Roles.HasFlag(Roles.Editor) || Roles.HasFlag(Roles.Periodista);
    public bool PuedeEditarPartido() => EsAdmin || Roles.HasFlag(Roles.Editor);
    public bool PuedeSimularResultados() => EsAdmin || Roles.HasFlag(Roles.Editor);
    public bool PuedeRealizarSorteosCruces() => EsAdmin || Roles.HasFlag(Roles.Editor);
    public bool PuedeImportar() => EsAdmin || Roles.HasFlag(Roles.Editor);
}
