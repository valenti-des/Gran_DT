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
}