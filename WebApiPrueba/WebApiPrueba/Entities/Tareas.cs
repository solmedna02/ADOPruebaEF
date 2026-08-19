namespace WebApiPrueba.Entities
{
    public class Tareas
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Asignatura { get; set; }
        public Estado Estado { get; set; }

        public EstadoElim EstadoElim {  get; set; }
        public int UsuarioId { get; set; } 

        public int CategoriaId { get; set; }
    }
}
