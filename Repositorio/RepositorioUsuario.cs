using Dominio;
using Repositorio.Interfaces;
using Repositorio.DataAccess;

namespace Repositorio;

public class RepositorioUsuario: IRepositorioUsuario
{
    private readonly SqlContext _context;

    public RepositorioUsuario(SqlContext context)
    {
        _context = context;
    }

    public void Agregar(Usuario usuario)
    {
        if (usuario is null)
            throw new ArgumentNullException(nameof(usuario));

        if (Existe(usuario.Email))
            throw new InvalidOperationException($"Ya existe un usuario con el email {usuario.Email}.");

        _context.usuarios.Add(usuario);
        _context.SaveChanges();
    }

    public Usuario? ObtenerPorEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("El email es obligatorio.", nameof(email));

        return _context.usuarios.FirstOrDefault(u =>
            u.Email.ToLower() == email.ToLower());
    }

    public Usuario? ObtenerPorNombreDeUsuario(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre es obligatorio.", nameof(nombre));

        return _context.usuarios.FirstOrDefault(u =>
            u.Nombre.ToLower() == nombre.ToLower());
    }

    public IEnumerable<Usuario> ObtenerTodos()
    {
        return _context.usuarios.ToList();
    }

    public bool Existe(string email)
    {
        return _context.usuarios.Any(u =>
            u.Email.ToLower() == email.ToLower());
    }

    public void Eliminar(string email)
    {
        var usuario = ObtenerPorEmail(email);

        if (usuario is null)
            throw new InvalidOperationException($"No existe un usuario con el email {email}.");

        _context.usuarios.Remove(usuario);
        _context.SaveChanges();
    }
    public void Actualizar(string emailActual, Usuario usuarioActualizado)
    {
        if (string.IsNullOrWhiteSpace(emailActual))
            throw new ArgumentException("El email actual es obligatorio.", nameof(emailActual));

        if (usuarioActualizado is null)
            throw new ArgumentNullException(nameof(usuarioActualizado));

        var usuarioExistente = ObtenerPorEmail(emailActual);

        if (usuarioExistente is null)
            throw new InvalidOperationException($"No existe un usuario con el email {emailActual}.");

        var cambioEmail = !emailActual.Equals(usuarioActualizado.Email, StringComparison.OrdinalIgnoreCase);

        if (cambioEmail && Existe(usuarioActualizado.Email))
            throw new InvalidOperationException($"Ya existe un usuario con el email {usuarioActualizado.Email}.");

        usuarioExistente.Nombre = usuarioActualizado.Nombre;
        usuarioExistente.Apellido = usuarioActualizado.Apellido;
        usuarioExistente.Email = usuarioActualizado.Email;
        usuarioExistente.FechaNacimiento = usuarioActualizado.FechaNacimiento;
        usuarioExistente.Contrasena = usuarioActualizado.Contrasena;
        usuarioExistente.Roles = usuarioActualizado.Roles;

        _context.SaveChanges();
    }
    
}
