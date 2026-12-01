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

        if (puntuacion.idFutbolista == 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(puntuacion),
                "El id del futbolista debe ser mayor que cero.");
        }

        if (_futbolistaRepository.ObtenerPorId(puntuacion.idFutbolista) is null)
        {
            throw new KeyNotFoundException("El futbolista no existe.");
        }

        if (puntuacion.puntuacion is null or < 1m or > 10m)
        {
            throw new ArgumentException("La puntuación debe estar entre 1.0 y 10.0.", nameof(puntuacion));
        }

        if (puntuacion.nroFecha is null or < 1 or > 50)
        {
            throw new ArgumentException("El número de fecha debe estar entre 1 y 50.", nameof(puntuacion));
        }

        if (_repository.ObtenerTodos().Any(p =>
                p.idFutbolista == puntuacion.idFutbolista &&
                p.nroFecha == puntuacion.nroFecha))
        {
            throw new InvalidOperationException("El futbolista ya tiene una puntuación registrada para esa fecha.");
        }

        return _repository.Agregar(puntuacion);
    }

    public bool Eliminar(uint id)
    {
        return _repository.Eliminar(id);
    }
}
