using WebApiPrueba.Dtos;
using WebApiPrueba.Entities;

namespace WebApiPrueba.Services
{
    public interface ITareasService
    {
        Task<List<Tareas>> GetAllAsync();

        Task<Tareas?> GetPorIdAsync(int id);

        Task<Tareas> CrearTareaAsync(Tareas tarea);

        Task<Tareas?> UpdateAsync(int id, TareaDto tareaDTO);
        Task<Tareas?> UpdatePartialAsync(int id, TareaDto tareaDTO);

        Task<Tareas?> DeleteAsync(int id);
        Task<bool> DeleteLogicAsync(int id);
    }
}
