using Biblio;
using Biblio.IRepo;
using System.Text.Json;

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
        JsonElement idPlantilla,
        JsonElement idFutbolista,
        JsonElement futbolistaTitular)
    {
        var erroresFormato = new List<string>();
        uint idPlantillaValidado = 0;
        ushort idFutbolistaValidado = 0;
        bool futbolistaTitularValidado = false;

        if (idPlantilla.ValueKind != JsonValueKind.Number ||
            !idPlantilla.TryGetUInt32(out idPlantillaValidado))
        {
            erroresFormato.Add("'idPlantilla' debe ser un número entero uint.");
        }

        if (idFutbolista.ValueKind != JsonValueKind.Number ||
            !idFutbolista.TryGetUInt16(out idFutbolistaValidado))
        {
            erroresFormato.Add("'idFutbolista' debe ser un número entero ushort.");
        }

        if (futbolistaTitular.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
        {
            erroresFormato.Add("'futbolistaTitular' debe ser booleano (true o false).");
        }
        else
        {
            futbolistaTitularValidado = futbolistaTitular.GetBoolean();
        }

        if (erroresFormato.Count > 0)
        {
            throw new ArgumentException(
                $"Formato inválido: {string.Join(" ", erroresFormato)} Respeta el formato de los tipos de dato.");
        }

        ValidarIds(idPlantillaValidado, idFutbolistaValidado);

        var plantilla = _plantillaRepository.ObtenerPorId(idPlantillaValidado);
        ValidarSi(plantilla is null,
            () => new KeyNotFoundException("La plantilla no existe."));

        var futbolista = _futbolistaRepository.ObtenerPorId(idFutbolistaValidado);
        ValidarSi(futbolista is null,
            () => new KeyNotFoundException("El futbolista no existe."));

        ValidarSi(_repository.ObtenerPorId(idPlantillaValidado, idFutbolistaValidado) is not null,
            () => new InvalidOperationException("El futbolista ya está asociado a esta plantilla."));

        ValidarSi(plantilla!.detalles.Count >= CantidadMaximaFutbolistas,
            () => new InvalidOperationException("La plantilla alcanzó su cantidad máxima de 20 futbolistas."));

        ValidarSi(futbolista!.cotizacion > plantilla.presupuesto,
            () => new InvalidOperationException("El presupuesto disponible no alcanza para incorporar este futbolista."));

        ValidarSi(plantilla.cantFutbolista > 20,
            () => new ArgumentOutOfRangeException(nameof(plantilla), "La cantidad máxima de futbolistas por plantilla es 20."));
            
        var asociacion = new PlantillaFutbolista
        {
            idPlantilla = idPlantillaValidado,
            idFutbolista = idFutbolistaValidado,
            futbolistaTitular = futbolistaTitularValidado,
            nombreFutbolista = $"{futbolista.nombre} {futbolista.apellido}".Trim()
        };

        return _repository.Agregar(asociacion);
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
            () => new ArgumentOutOfRangeException(
                nameof(idFutbolista),
                "El campo 'idFutbolista' debe ser un número entero ushort mayor que cero; respeta el formato del tipo de dato."));
    }

    private static void ValidarIdPlantilla(uint idPlantilla)
    {
        ValidarSi(idPlantilla == 0,
            () => new ArgumentOutOfRangeException(
                nameof(idPlantilla),
                "El campo 'idPlantilla' debe ser un número entero uint mayor que cero; respeta el formato del tipo de dato."));
    }

    private static void ValidarSi(bool condicion, Func<Exception> crearExcepcion)
    {
        if (condicion)
        {
            throw crearExcepcion();
        }
    }
}
