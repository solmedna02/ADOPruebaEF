using WebApiPrueba.Entities;

namespace WebApiPrueba.Dtos
{
    public class TareaDto
    {
        public string Nombre { get; set; } = string.Empty;

        public string Asignatura { get; set; } = string.Empty;

        public Estado Estado { get; set; }

        public int CategoriaId { get; set; }
    }
}
