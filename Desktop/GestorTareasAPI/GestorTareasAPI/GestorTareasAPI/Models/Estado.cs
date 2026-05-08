namespace GestorTareasAPI.Models
{
    public class Estado
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
    }
}