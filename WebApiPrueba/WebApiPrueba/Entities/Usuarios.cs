using System.Threading;

namespace WebApiPrueba.Entities
{
    public class Usuarios
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Email { get; set; }
        public string? PasswordHash { get; set; }

        public string? Rol {  get; set; }

        public List<Tareas> Tareas { get; set; } = new List<Tareas>();
    }
}
