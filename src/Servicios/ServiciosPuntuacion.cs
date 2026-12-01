using Biblio;
using Biblio.IRepo;

namespace Servicios;

public class ServiciosPuntuacion
{
    private readonly IRepoPuntuacion _repository;
    private readonly IRepoFutbolista _futbolistaRepository;

    public ServiciosPuntuacion(
        IRepoPuntuacion repository,
        IRepoFutbolista futbolistaRepository)
    {
        _repository = repository;
        _futbolistaRepository = futbolistaRepository;
    }

    public Puntuacion? ObtenerPorId(uint id)
    {
        return _repository.ObtenerPorId(id);
    }

    public List<Puntuacion> ObtenerTodos()
    {
        return _repository.ObtenerTodos();
    }

    public Puntuacion Agregar(Puntuacion puntuacion)
    {
        ArgumentNullException.ThrowIfNull(puntuacion);

        if (_futbolistaRepository.ObtenerPorId(puntuacion.idFutbolista) is null)
        {
            throw new KeyNotFoundException("El futbolista no existe.");
        }

        // puntuacion no existe
        // nroFecha no existe
        ValidarSi( puntuacion?.puntuacion is null || puntuacion.puntuacion <= 0m,
            () => new ArgumentException("La puntuación es obligatoria.", nameof(puntuacion)));

        ValidarSi(puntuacion?.puntuacion is null or < 1m or > 10m,
            () => new ArgumentException("La puntuación debe estar entre 1 y 10.", nameof(puntuacion)));

        if (puntuacion?.nroFecha is null or < 1 or > 50)
        {
            throw new ArgumentException("El número de fecha debe estar entre 1 y 50.", nameof(puntuacion));
        }

        return _repository.Agregar(puntuacion);
    }

    public bool Eliminar(uint id)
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
