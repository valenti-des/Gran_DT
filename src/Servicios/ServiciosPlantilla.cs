using System.Collections.Generic;
using System.Text.RegularExpressions;
using Biblio;
using Biblio.IRepo;

namespace Servicios;

public class ServiciosPlantilla
{
    private readonly IRepoPlantilla _repository;

    public ServiciosPlantilla(IRepoPlantilla repository)
    {
        _repository = repository;
    }

    public List<Plantilla> ObtenerTodos()
    {
        return _repository.ObtenerTodos();
    }

    public Plantilla? ObtenerPorId(uint id)
    {
        return _repository.ObtenerPorId(id);
    }

    public PlantillaValidezSalida? ObtenerValidez(uint idPlantilla)
    {
        var plantilla = _repository.ObtenerPorId(idPlantilla);
        if (plantilla is null)
            return null;

        var titulares = plantilla.detalles.Where(detalle => detalle.futbolistaTitular).ToList();
        var arqueros = titulares.Count(detalle => detalle.futbolista?.idTipoFutbolista == 1);
        var defensores = titulares.Count(detalle => detalle.futbolista?.idTipoFutbolista == 2);
        var mediocampistas = titulares.Count(detalle => detalle.futbolista?.idTipoFutbolista == 3);
        var delanteros = titulares.Count(detalle => detalle.futbolista?.idTipoFutbolista == 4);
        var errores = new List<string>();

        ValidarSi(plantilla.presupuesto < 0m,
            () => new ArgumentOutOfRangeException(
                nameof(plantilla.presupuesto), "El presupuesto disponible no puede ser negativo."),
            errores);

        ValidarSi(plantilla.detalles.Count > plantilla.maxFutbolistas,
            () => new InvalidOperationException(
                $"La plantilla no puede superar los {plantilla.maxFutbolistas} futbolistas."),
            errores);

        ValidarSi(arqueros != 1,
            () => new InvalidOperationException($"La composición requiere 1 arquero; hay {arqueros}."),
            errores);

        ValidarSi(defensores != 4,
            () => new InvalidOperationException($"La composición requiere 4 defensores; hay {defensores}."),
            errores);

        ValidarSi(mediocampistas != 4,
            () => new InvalidOperationException($"La composición requiere 4 mediocampistas; hay {mediocampistas}."),
            errores);

        ValidarSi(delanteros != 2,
            () => new InvalidOperationException($"La composición requiere 2 delanteros; hay {delanteros}."),
            errores);

        return new PlantillaValidezSalida
        {
            idPlantilla = plantilla.idPlantilla,
            presupuestoDisponible = plantilla.presupuesto,
            presupuestoConsumido = plantilla.detalles.Sum(detalle => detalle.futbolista?.cotizacion ?? 0m),
            cantidadFutbolistas = plantilla.detalles.Count,
            cantidadTitulares = titulares.Count,
            arqueros = arqueros,
            defensores = defensores,
            mediocampistas = mediocampistas,
            delanteros = delanteros,
            esValida = errores.Count == 0,
            errores = errores
        };
    }

    public decimal? ObtenerPuntajeFecha(uint idPlantilla, byte nroFecha)
    {
        ValidarSi(idPlantilla == 0,
            () => new ArgumentOutOfRangeException(nameof(idPlantilla), "El id de la plantilla debe ser mayor que cero."));

        ValidarSi(nroFecha is < 1 or > 49,
            () => new ArgumentOutOfRangeException(nameof(nroFecha), "La fecha debe estar entre 1 y 49."));

        ValidarSi(_repository.ObtenerPorId(idPlantilla) is null,
            () => new KeyNotFoundException("La plantilla no existe."));

        return _repository.ObtenerPuntajeFecha(idPlantilla, nroFecha) ?? 0m;
    }

    public Plantilla? ObtenerTodoDelUsuario(ushort idUsuario)
    {
        return _repository.ObtenerTodoDelUsuario(idUsuario);
    }

    public Plantilla Agregar(Plantilla plantilla)
    {
        ArgumentNullException.ThrowIfNull(plantilla);

        ValidarSi(string.IsNullOrWhiteSpace(plantilla.nombreP),
            () => new ArgumentException("El nombre de la plantilla es obligatorio.", nameof(plantilla)));

        ValidarSi(Regex.IsMatch(plantilla.nombreP.Trim(), @"[^\p{L}\p{N}\s]"),
            () => new ArgumentException("El nombre solo puede contener letras, números y espacios.", nameof(plantilla)));

        ValidarSi(plantilla.presupuesto < 0m,
            () => new ArgumentOutOfRangeException(nameof(plantilla), "El presupuesto no puede ser negativo."));

        ValidarSi(plantilla.presupuesto > 100_000_000m,
            () => new ArgumentOutOfRangeException(nameof(plantilla), "El presupuesto no puede superar 100.000.000."));

        ValidarSi(plantilla.idUsuario == 0,
            () => new ArgumentException("Debe indicarse el usuario propietario.", nameof(plantilla)));

        plantilla.nombreP = plantilla.nombreP.Trim();
        return _repository.Agregar(plantilla);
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

    private static void ValidarSi(bool condicion, Func<Exception> crearExcepcion, List<string> errores)
    {
        if (condicion)
            errores.Add(crearExcepcion().Message);
    }
}