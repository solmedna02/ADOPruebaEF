using System.Threading;

namespace WebApiPrueba.Entities
{
    public class Categorias
    {
        public int Id { get; set; }
        public string? Etiqueta { get; set; }
        public List<Tareas> Tareas { get; set; } = new List<Tareas>();
    }
}
