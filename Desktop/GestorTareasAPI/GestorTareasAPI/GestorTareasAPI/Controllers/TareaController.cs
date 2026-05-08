using GestorTareasAPI.Data;
using GestorTareasAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestorTareasAPI.Controllers
{
    [ApiController]
    [Route("api/tarea")]
    public class TareaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TareaController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/tarea
        [HttpGet]
        public async Task<IActionResult> GetTodas()
        {
            var tareas = await _context.Tareas
                .Include(t => t.Estado)
                .Include(t => t.Prioridad)
                .Include(t => t.Categoria)
                .ToListAsync();
            return Ok(tareas);
        }

        // GET /api/tarea/usuario/{usuarioId}
        [HttpGet("usuario/{usuarioId}")]
        public async Task<IActionResult> GetPorUsuario(int usuarioId)
        {
            var tareas = await _context.Tareas
                .Include(t => t.Estado)
                .Include(t => t.Prioridad)
                .Include(t => t.Categoria)
                .Where(t => t.UsuarioId == usuarioId)
                .ToListAsync();
            return Ok(tareas);
        }

        // GET /api/tarea/estado/{estadoId}
        [HttpGet("estado/{estadoId}")]
        public async Task<IActionResult> GetPorEstado(int estadoId)
        {
            var tareas = await _context.Tareas
                .Include(t => t.Estado)
                .Include(t => t.Prioridad)
                .Include(t => t.Categoria)
                .Where(t => t.EstadoId == estadoId)
                .ToListAsync();
            return Ok(tareas);
        }

        // POST /api/tarea
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] Tarea tarea)
        {
            tarea.FechaCreacion = DateTime.Now;
            _context.Tareas.Add(tarea);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Tarea creada correctamente", id = tarea.Id });
        }

        // PUT /api/tarea/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] Tarea tareaActualizada)
        {
            var tarea = await _context.Tareas.FindAsync(id);
            if (tarea == null)
                return NotFound(new { mensaje = "Tarea no encontrada" });

            tarea.Titulo = tareaActualizada.Titulo;
            tarea.Descripcion = tareaActualizada.Descripcion;
            tarea.EstadoId = tareaActualizada.EstadoId;
            tarea.PrioridadId = tareaActualizada.PrioridadId;
            tarea.CategoriaId = tareaActualizada.CategoriaId;
            tarea.FechaVencimiento = tareaActualizada.FechaVencimiento;

            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Tarea actualizada correctamente" });
        }

        // DELETE /api/tarea/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var tarea = await _context.Tareas.FindAsync(id);
            if (tarea == null)
                return NotFound(new { mensaje = "Tarea no encontrada" });

            _context.Tareas.Remove(tarea);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Tarea eliminada correctamente" });
        }
    }
}