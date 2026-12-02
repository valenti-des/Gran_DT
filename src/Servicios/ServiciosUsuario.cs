using System.Collections.Generic;
using System.Text.RegularExpressions;
using Biblio;
using Biblio.IRepo;

namespace Servicios;

public class ServiciosUsuario
{
    private readonly IRepoUsuario _repository;
    private readonly IRepoPlantilla _plantillaRepository;
    private readonly IEstrategiaCodificacion _estrategiaCodificacion;

    public ServiciosUsuario(
        IRepoUsuario repository,
        IRepoPlantilla plantillaRepository,
        IEstrategiaCodificacion estrategiaCodificacion)
    {
        _repository = repository;
        _plantillaRepository = plantillaRepository;
        _estrategiaCodificacion = estrategiaCodificacion;
    }

    public List<Usuario> ObtenerTodos()
    {
        return _repository.ObtenerTodos();
    }

       public Usuario? ObtenerPorId(ushort idUsuario)
    {
        return _repository.ObtenerPorId(idUsuario);
    }


    public Plantilla CrearPlantilla(PlantillaCreacionUsuario plantilla, ushort idUsuario)
    {
        ArgumentNullException.ThrowIfNull(plantilla);

        ValidarSi(string.IsNullOrWhiteSpace(plantilla.nombreP),
            () => new ArgumentException("El nombre de la plantilla es obligatorio.", nameof(plantilla)));
        ValidarSi(!Regex.IsMatch(plantilla.nombreP, @"^[\p{L}\p{N}\s]+$"),
            () => new ArgumentException("El nombre solo puede contener letras, números y espacios.", nameof(plantilla)));

        var nuevaPlantilla = new Plantilla
        {
            nombreP = plantilla.nombreP,
            idUsuario = idUsuario
        };

        return _plantillaRepository.Agregar(nuevaPlantilla);
        
    }
     public List<Plantilla> ObtenerPlantillasPorIdUsuario(ushort idUsuario)
    {
        if (_repository.ObtenerPorId(idUsuario) is null)
        {
            throw new KeyNotFoundException("El usuario no existe.");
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
        
        ValidarSi(_repository.ObtenerTodos().Exists(u => u.email == usuario.email),
            () => new ArgumentException("El email ya está registrado.", nameof(usuario)));

        ValidarSi(usuario.fechaNac is not null && usuario.fechaNac > DateOnly.FromDateTime(DateTime.Today),
            () => new ArgumentException("La fecha de nacimiento del usuario no puede ser futura.", nameof(usuario)));

        ValidarSi(string.IsNullOrWhiteSpace(usuario.contrasena),
            () => new ArgumentException("La contraseña es obligatoria.", nameof(usuario)));

        ValidarSi(usuario.contrasena.Length < 8,
            () => new ArgumentException("La contraseña debe tener al menos 8 caracteres.", nameof(usuario)));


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