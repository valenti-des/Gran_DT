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
        ValidarSi(futbolista.fechaNac == default || futbolista.fechaNac > DateOnly.FromDateTime(DateTime.Today), () => new ArgumentException("La fecha de nacimiento del futbolista es inválida.", nameof(futbolista)), "La fecha de nacimiento del futbolista es inválida.");
        ValidarSi(futbolista.fechaNac == default || futbolista.fechaNac > DateOnly.FromDateTime(DateTime.Today), () => new ArgumentException("La fecha de nacimiento del futbolista es inválida.", nameof(futbolista)), "La fecha de nacimiento del futbolista es inválida.");
        ValidarSi(futbolista.cotizacion < 0, () => new ArgumentOutOfRangeException("La cotizacion del futbolista no puede ser negativa."),nameof(futbolista));
        



        futbolista.nombre = futbolista.nombre.Trim();
        futbolista.apellido = futbolista.apellido.Trim();
        return _repository.Agregar(futbolista);
    }

    public bool Eliminar(ushort id)
    {
        return _repository.Eliminar(id);
    }

    private static void ValidarSi(bool condicion, Func<Exception> crearExcepcion, string mensaje)
    {
        if (condicion)
        {
            throw crearExcepcion();
        }
    }
}
