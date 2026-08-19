using Microsoft.EntityFrameworkCore;
using WebApiPrueba.Data;
using WebApiPrueba.Dtos;
using WebApiPrueba.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApiPrueba.Services
{
    public class TareaServiceImpl : ITareasService
    {
        private readonly DataContext _context;

        public TareaServiceImpl(DataContext context)
        {
            _context = context;
        }

        public async Task<Tareas> CrearTareaAsync(Tareas tarea)
        {
            await _context.Tareas.AddAsync(tarea);
            await _context.SaveChangesAsync();
            return tarea;
        }

        public async Task<Tareas?> DeleteAsync(int id)
        {
            var tarea = await _context.Tareas.FirstOrDefaultAsync(x => x.Id == id);
            if (tarea == null)
            {
                return null;
            }

            _context.Tareas.Remove(tarea);
            await _context.SaveChangesAsync();
            return tarea;
        }

        public async Task<bool> DeleteLogicAsync(int id)
        {
            var producto = await _context.Tareas
         .FirstOrDefaultAsync(p => p.Id == id);

            if (producto == null)
                return false;

            producto.EstadoElim = EstadoElim.N;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<Tareas>> GetAllAsync()
        {
            return await _context.Tareas
            .Where(p => p.EstadoElim != EstadoElim.N)
            .ToListAsync();
        }

        public async Task<Tareas?> GetPorIdAsync(int id)
        {
            return await _context.Tareas.FindAsync(id);
        }

        public async Task<Tareas?> UpdateAsync(int id, TareaDto tareaDTO)
        {
            var existingTarea = await _context.Tareas.FirstOrDefaultAsync(x => x.Id == id);

            if (existingTarea == null)
            {
                return null;
            }

            existingTarea.Nombre = tareaDTO.Nombre;
            existingTarea.Asignatura = tareaDTO.Asignatura;
            existingTarea.Estado = tareaDTO.Estado;
            existingTarea.CategoriaId = tareaDTO.CategoriaId;

            await _context.SaveChangesAsync();
            return existingTarea;
        }

        public async Task<Tareas?> UpdatePartialAsync(int id, TareaDto tareaDTO)
        {
            var tarea = await _context.Tareas
                .FirstOrDefaultAsync(p => p.Id == id);

            if (tareaDTO == null)
                return null;

            if (tareaDTO.Nombre != null)
                tarea.Nombre = tareaDTO.Nombre;

            if (tareaDTO.Asignatura != null)
                tarea.Asignatura = tareaDTO.Asignatura;

            if (tareaDTO.Estado != null)
                tarea.Estado = tareaDTO.Estado;

            if (tareaDTO.CategoriaId != 0)
                tarea.CategoriaId = tareaDTO.CategoriaId;

            await _context.SaveChangesAsync();

            return tarea;
        }
    }
}
