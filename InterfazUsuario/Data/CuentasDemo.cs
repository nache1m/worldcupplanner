using Dominio;
using Repositorio.DataAccess;

namespace InterfazUsuario.Data;

public record CuentaDemo(Roles Rol, string Email, string Contrasena, string Tarea);

/// <summary>Cuentas públicas para entrar con un clic. Solo existen con "Demo": true en la configuración.</summary>
public static class CuentasDemo
{
    public static readonly CuentaDemo[] Todas =
    [
        new(Roles.Administrador, "admin@ort.edu.uy", "Admin123!", "Acceso a todo"),
        new(Roles.Editor, "editor1@demo.com", "Editor123!", "Carga equipos y resultados"),
        new(Roles.Periodista, "periodista1@demo.com", "Periodista123!", "Solo lectura, con notificaciones")
    ];

    /// <summary>Agrega las que falten; no toca las que ya existen.</summary>
    public static void Crear(SqlContext context)
    {
        var existentes = context.usuarios.Select(u => u.Email.ToLower()).ToHashSet();
        context.usuarios.AddRange(Todas.Where(c => !existentes.Contains(c.Email))
            .Select(c => new Usuario(c.Rol.ToString(), "Demo", c.Email, new DateOnly(2000, 1, 1), c.Contrasena, c.Rol)));
        context.SaveChanges();
    }

    /// <summary>Deja las tres cuentas como al principio, por si un visitante de la demo pública las cambió o borró.</summary>
    public static void Restaurar(SqlContext context)
    {
        Crear(context);
        var usuarios = context.usuarios.ToList();
        foreach (var cuenta in Todas)
        {
            var usuario = usuarios.First(u => u.Email.Equals(cuenta.Email, StringComparison.OrdinalIgnoreCase));
            usuario.Contrasena = Usuario.HashContrasena(cuenta.Contrasena);
            usuario.Roles = cuenta.Rol;
        }
        context.SaveChanges();
    }
}
