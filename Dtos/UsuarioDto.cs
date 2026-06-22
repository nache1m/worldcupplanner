using Dominio;

namespace Dtos;

public class UsuarioDto
{
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Email { get; set; }
    public DateOnly FechaNacimiento { get; set; }
    public string Contrasena { get; set; }
    public Roles Roles { get; set; }

    public UsuarioDto(string nombre, string apellido, string email, DateOnly fechaNacimiento, string contrasena,
        Roles roles)
    {
        Roles = roles;
        FechaNacimiento = fechaNacimiento;
        Contrasena = contrasena;
        Email = email;
        Apellido = apellido;
        Nombre = nombre;
    }
    
    public Usuario ToUsuario()
    {
        return new Usuario(Nombre, Apellido, Email, FechaNacimiento, Contrasena, Roles);
    }
}