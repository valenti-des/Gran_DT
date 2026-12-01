using System.Collections.Generic;
using Biblio;
using Biblio.IRepo;

namespace Servicios;

public class ServiciosUsuario
{
    private readonly IRepoUsuario _repository;
    private readonly IEstrategiaCodificacion _estrategiaCodificacion;

    public ServiciosUsuario(
        IRepoUsuario repository,
        IEstrategiaCodificacion estrategiaCodificacion)
    {
        _repository = repository;
        _estrategiaCodificacion = estrategiaCodificacion;
    }

    public List<Usuario> ObtenerTodos()
    {
        return _repository.ObtenerTodos();
    }

    public Usuario? obtenerPorEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("El email es obligatorio.", nameof(email));
        }

        return _repository.ObtenerPorEmail(email);
    }

    public Usuario? ObtenerPorId(ushort idUsuario)
    {
        return _repository.ObtenerPorId(idUsuario);
    }

     public List<Plantilla> ObtenerPlantillasPorIdUsuario(ushort idUsuario)
    {
        if (_repository.ObtenerPorId(idUsuario) is null)
        {
            throw new ArgumentOutOfRangeException(nameof(idUsuario), "El usuario no existe.");
        }
        return _repository.ObtenerPlantillasPorIdUsuario(idUsuario);
    }

    public Usuario Agregar(Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);

        ValidarSi(string.IsNullOrWhiteSpace(usuario.nombre),
            () => new ArgumentException("El nombre del usuario es obligatorio.", nameof(usuario)));
        ValidarSi(string.IsNullOrWhiteSpace(usuario.apellido),
            () => new ArgumentException("El apellido del usuario es obligatorio.", nameof(usuario)));

        ValidarSi(string.IsNullOrWhiteSpace(usuario.email),
            () => new ArgumentException("El email es obligatorio.", nameof(usuario)));

        ValidarSi(!usuario.email.Contains('@') || usuario.email.Length > 100,
            () => new ArgumentException("El email no tiene un formato válido.", nameof(usuario)));

        ValidarSi(usuario.fechaNac is not null && usuario.fechaNac > DateOnly.FromDateTime(DateTime.Today),
            () => new ArgumentException("La fecha de nacimiento del usuario no puede ser futura.", nameof(usuario)));

        ValidarSi(string.IsNullOrWhiteSpace(usuario.contrasena),
            () => new ArgumentException("La contraseña es obligatoria.", nameof(usuario)));

        ValidarSi(usuario.contrasena.Length < 8,
            () => new ArgumentException("La contraseña debe tener al menos 8 caracteres.", nameof(usuario)));

        ValidarSi(_repository.ObtenerPorEmail(usuario.email) is not null,
            () => new InvalidOperationException("Ya existe un usuario registrado con ese email."));

        usuario.contrasena = _estrategiaCodificacion.codificar(usuario.contrasena);

        return _repository.Agregar(usuario);
    }

    public bool Eliminar(ushort idUsuario)
    {
        return _repository.Eliminar(idUsuario);
    }

    private static void ValidarSi(bool condicion, Func<Exception> crearExcepcion)
    {
        if (condicion)
        {
            throw crearExcepcion();
        }
    }
}