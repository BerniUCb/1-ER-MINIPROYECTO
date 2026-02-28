using _1er_proyecto.Services;
using Microsoft.AspNetCore.Mvc;

namespace _1er_proyecto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComentariosController : ControllerBase
    {
        private readonly IComentarioService _service;
        public ComentariosController(IComentarioService service) => _service = service;

        [HttpGet("post/{postId}")]
        public async Task<IActionResult> GetPost(int postId)
        {
            if (postId < 1 || postId > 100) return BadRequest("El ID debe estar entre 1 y 100");
            return Ok(await _service.GetComentariosPorPostAsync(postId));
        }

        [HttpGet("email")]
        public async Task<IActionResult> GetEmail([FromQuery] string dominio)
        {
            if (string.IsNullOrEmpty(dominio)) return BadRequest("Debe especificar un dominio");
            return Ok(await _service.GetByDominioAsync(dominio));
        }

        [HttpGet("post/{postId}/analisis")]
        public async Task<IActionResult> GetAnalisis(int postId)
        {
            var res = await _service.GetAnalisisPostAsync(postId);
            return res == null ? NotFound() : Ok(res);
        }

        [HttpGet("aleatorio")]
        public async Task<IActionResult> GetAleatorio() => Ok(await _service.GetComentarioAleatorioAsync());
    }
}