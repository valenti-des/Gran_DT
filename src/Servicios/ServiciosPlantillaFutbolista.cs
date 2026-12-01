using Biblio;
using Biblio.IRepo;

namespace Servicios;

public class ServiciosPlantillaFutbolista
{
    private const byte CantidadMaximaFutbolistas = 20;

    private readonly IRepoPlantillaFutbolista _repository;
    private readonly IRepoPlantilla _plantillaRepository;
    private readonly IRepoFutbolista _futbolistaRepository;

    public ServiciosPlantillaFutbolista(
        IRepoPlantillaFutbolista repository,
        IRepoPlantilla plantillaRepository,
        IRepoFutbolista futbolistaRepository)
    {
        _repository = repository;
        _plantillaRepository = plantillaRepository;
        _futbolistaRepository = futbolistaRepository;
    }

    public List<PlantillaFutbolista> ObtenerPorPlantilla(uint idPlantilla)
    {
        ValidarIdPlantilla(idPlantilla);

        ValidarSi(_plantillaRepository.ObtenerPorId(idPlantilla) is null,
            () => new KeyNotFoundException("La plantilla no existe."));

        return _repository.ObtenerPorPlantilla(idPlantilla);
    }

    public PlantillaFutbolista? ObtenerPorId(uint idPlantilla, ushort idFutbolista)
    {
        ValidarIds(idPlantilla, idFutbolista);
        return _repository.ObtenerPorId(idPlantilla, idFutbolista);
    }

    public PlantillaFutbolista Agregar(
        uint idPlantilla,
        ushort idFutbolista,
        bool futbolistaTitular)
    {
        ValidarIds(idPlantilla, idFutbolista);

        var plantilla = _plantillaRepository.ObtenerPorId(idPlantilla);
        ValidarSi(plantilla is null,
            () => new KeyNotFoundException("La plantilla no existe."));

        var futbolista = _futbolistaRepository.ObtenerPorId(idFutbolista);
        ValidarSi(futbolista is null,
            () => new KeyNotFoundException("El futbolista no existe."));

        ValidarSi(_repository.ObtenerPorId(idPlantilla, idFutbolista) is not null,
            () => new InvalidOperationException("El futbolista ya está asociado a esta plantilla."));

        ValidarSi(plantilla!.detalles.Count >= CantidadMaximaFutbolistas,
            () => new InvalidOperationException("La plantilla alcanzó su cantidad máxima de 20 futbolistas."));

        ValidarSi(futbolista!.cotizacion > plantilla.presupuesto,
            () => new InvalidOperationException("El presupuesto disponible no alcanza para incorporar este futbolista."));

        var asociacion = new PlantillaFutbolista
        {
            idPlantilla = idPlantilla,
            idFutbolista = idFutbolista,
            futbolistaTitular = futbolistaTitular,
            nombreFutbolista = $"{futbolista.nombre} {futbolista.apellido}".Trim()
        };

        return _repository.Agregar(asociacion);
    }

    public PlantillaFutbolista Actualizar(
        uint idPlantilla,
        ushort idFutbolista,
        bool futbolistaTitular)
    {
        ValidarIds(idPlantilla, idFutbolista);

        ValidarSi(_plantillaRepository.ObtenerPorId(idPlantilla) is null,
            () => new KeyNotFoundException("La plantilla no existe."));

        var asociacion = _repository.ObtenerPorId(idPlantilla, idFutbolista);
        ValidarSi(asociacion is null,
            () => new KeyNotFoundException("El futbolista no pertenece a esta plantilla."));

        asociacion!.futbolistaTitular = futbolistaTitular;
        return _repository.Actualizar(asociacion);
    }

    public bool Eliminar(uint idPlantilla, ushort idFutbolista)
    {
        ValidarIds(idPlantilla, idFutbolista);
        return _repository.Eliminar(idPlantilla, idFutbolista);
    }

    private static void ValidarIds(uint idPlantilla, ushort idFutbolista)
    {
        ValidarIdPlantilla(idPlantilla);

        ValidarSi(idFutbolista == 0,
            () => new ArgumentOutOfRangeException(nameof(idFutbolista), "El id del futbolista debe ser mayor que cero."));
    }

    private static void ValidarIdPlantilla(uint idPlantilla)
    {
        ValidarSi(idPlantilla == 0,
            () => new ArgumentOutOfRangeException(nameof(idPlantilla), "El id de la plantilla debe ser mayor que cero."));
    }

    private static void ValidarSi(bool condicion, Func<Exception> crearExcepcion)
    {
        if (condicion)
        {
            throw crearExcepcion();
        }
    }
}
