using WebApiPrueba.Dtos;
using WebApiPrueba.Entities;

namespace WebApiPrueba.Mapper
{
    public static class TareaMapper
    {
        public static TareaDto ToTareaDto(this Tareas tarea)
        {
            return new TareaDto
            {
                Nombre = tarea.Nombre,
                Asignatura = tarea.Asignatura,
                Estado = tarea.Estado,
                CategoriaId = tarea.CategoriaId
            };
        }

        public static Tareas ToTareaFromTareaDTO(this TareaDto tareadto)
        {
            return new Tareas
            {
                Nombre = tareadto.Nombre,
                Asignatura = tareadto.Asignatura,
                Estado = tareadto.Estado,
                CategoriaId = tareadto.CategoriaId
            };
        }
    }
}
