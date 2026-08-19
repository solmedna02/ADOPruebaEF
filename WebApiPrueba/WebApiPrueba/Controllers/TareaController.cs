using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading;
using WebApiPrueba.Dtos;
using WebApiPrueba.Entities;
using WebApiPrueba.Services;

namespace WebApiPrueba.Controllers
{
    [Route("api/tareas")]
    [ApiController]
    public class TareaController : ControllerBase
    {
        private readonly ITareasService _tareaService;

        public TareaController(ITareasService tareaService)
        {
            _tareaService = tareaService;
        }

        // GET: api/producto
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ListarTareas()
        {
            var tareas = await _tareaService.GetAllAsync();

            return Ok(tareas);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            try
            {
                var tarea = await _tareaService.GetPorIdAsync(id);

                return Ok(tarea);
            }
            catch (Exception ex)
            {
                return NotFound(new
                {
                    mensaje = ex.Message
                });
            }
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> GuardarTarea([FromBody] Tareas tareas)
        {
            var usuarioId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value
            );

            tareas.UsuarioId = usuarioId;

            var tareaGuardado =
                await _tareaService.CrearTareaAsync(tareas);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = tareaGuardado.Id },
                tareaGuardado
            );
        }

        [HttpPut("update/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ActualizarTarea(
            int id,
            [FromBody] TareaDto tareas)
        {
            try
            {
                var tareaActualizado =
                    await _tareaService.UpdateAsync(id, tareas);

                return Ok(tareaActualizado);
            }
            catch (Exception ex)
            {
                return NotFound(new
                {
                    mensaje = ex.Message
                });
            }
        }

        [HttpPatch("partialupdate/{id}")]
        [Authorize]
        public async Task<IActionResult> ActualizarParcial(
            int id,
            [FromBody] TareaDto tarea)
        {
            var tareas = await _tareaService
                .UpdatePartialAsync(id, tarea);

            if (tareas == null)
                return NotFound("El producto no existe");

            return Ok(tareas);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EliminarTarea(int id)
        {
            var eliminado =
                await _tareaService.DeleteAsync(id);

            if (eliminado!=null)
            {
                return NotFound(new
                {
                    mensaje = "El producto no existe"
                });
            }

            return Ok(new
            {
                mensaje = "Producto eliminado correctamente"
            });
        }

        [HttpDelete("elimlogico/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EliminarTareaLogico(int id)
        {
            var eliminado = await _tareaService.DeleteLogicAsync(id);

            if (!eliminado)
                return NotFound("El producto no existe");

            return Ok("Producto eliminado correctamente");
        }
    }
}
