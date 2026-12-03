using Biblio;
using Biblio.IRepo;

namespace Servicios;

public class ServiciosFutbolista
{
    private readonly IRepoFutbolista _repository;

    public ServiciosFutbolista(IRepoFutbolista repository)
    {
        _repository = repository;
    }
    public List<Futbolista> ObtenerTodos()
    {
        return _repository.ObtenerTodos();
    }

    public Futbolista? ObtenerPorId(ushort id)
    {
        return _repository.ObtenerPorId(id);
    }

    public Futbolista Agregar(Futbolista futbolista)
    {
        ArgumentNullException.ThrowIfNull(futbolista);

        ValidarSi(string.IsNullOrWhiteSpace(futbolista.nombre),
            () => new ArgumentException("El nombre del futbolista es obligatorio.", nameof(futbolista)));

        ValidarSi(string.IsNullOrWhiteSpace(futbolista.apellido),
            () => new ArgumentException("El apellido del futbolista es obligatorio.", nameof(futbolista)));

        ValidarSi(futbolista.fechaNac == default || futbolista.fechaNac > DateOnly.FromDateTime(DateTime.Today),
            () => new ArgumentException("La fecha de nacimiento del futbolista es inválida.", nameof(futbolista)));


        ValidarSi(futbolista.cotizacion < 0m,
            () => new ArgumentOutOfRangeException(nameof(futbolista), "La cotización del futbolista no puede ser negativa."));

        ValidarSi(futbolista.cotizacion > 99_999_999.99m,
            () => new ArgumentOutOfRangeException(nameof(futbolista), "La cotización no puede superar 99.999.999,99."));

        ValidarSi(futbolista.idEquipo == 0,
            () => new ArgumentException("Debe indicarse el equipo del futbolista.", nameof(futbolista)));

        ValidarSi(futbolista.idTipoFutbolista == 0,
            () => new ArgumentException("Debe indicarse la posición del futbolista.", nameof(futbolista)));

        futbolista.nombre = futbolista.nombre.Trim();
        futbolista.apellido = futbolista.apellido.Trim();
        futbolista.apodo = futbolista.apodo?.Trim();

        var futbolistasExistentes = _repository.ObtenerTodos();
        var yaExiste = futbolistasExistentes?.Exists(f =>
            string.Equals(f.nombre?.Trim(), futbolista.nombre, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(f.apellido?.Trim(), futbolista.apellido, StringComparison.OrdinalIgnoreCase)) == true;

        ValidarSi(yaExiste,
            () => new InvalidOperationException("Ya existe un futbolista con ese nombre y apellido."));

        return _repository.Agregar(futbolista);
    }

    public bool Eliminar(ushort id)
    {
        return _repository.Eliminar(id);
    }

    private static void ValidarSi(bool condicion, Func<Exception> crearExcepcion)
    {
        if (condicion)
        {
            throw crearExcepcion();
        }
    }
}
