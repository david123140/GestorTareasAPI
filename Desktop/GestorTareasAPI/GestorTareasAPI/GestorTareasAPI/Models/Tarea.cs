namespace GestorTareasAPI.Models
{
    public class Tarea
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaVencimiento { get; set; }

        // Llaves foráneas
        public int UsuarioId { get; set; }
        public int EstadoId { get; set; }
        public int PrioridadId { get; set; }
        public int CategoriaId { get; set; }

        // Relaciones
        public Usuario? Usuario { get; set; }
        public Estado? Estado { get; set; }
        public Prioridad? Prioridad { get; set; }
        public Categoria? Categoria { get; set; }
    }
}