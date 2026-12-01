namespace Biblio.IRepo;

public interface IRepoPlantilla
{
    List<Plantilla> ObtenerTodos();
    Plantilla? ObtenerPorId(uint id);
    Plantilla? ObtenerTodoDelUsuario(ushort idUsuario);
    Plantilla Agregar(Plantilla plantilla);
    bool Eliminar(uint id);
}