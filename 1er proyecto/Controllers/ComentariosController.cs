using _1er_proyecto.Services;
using Microsoft.AspNetCore.Mvc;

namespace _1er_proyecto.Controllers
{
    [ApiController]
    [Route("api/comentarios")]
    public class ComentariosController : ControllerBase
    {
        private readonly IComentarioService _service;
        public ComentariosController(IComentarioService service) => _service = service;

        [HttpGet("post/{postId}")]
        public async Task<IActionResult> GetPorPost(int postId)
        {
            if (postId < 1 || postId > 100) return BadRequest("El ID debe estar entre 1 y 100");
            return Ok(await _service.GetComentariosPorPostAsync(postId));
        }

        
        [HttpGet("email")]
        public async Task<IActionResult> BuscarEmail([FromQuery] string dominio)
        {
            if (string.IsNullOrEmpty(dominio)) return BadRequest("Falta el parámetro 'dominio'");
            return Ok(await _service.GetByDominioAsync(dominio));
        }

        [HttpGet("post/{postId}/analisis")]
        public async Task<IActionResult> Analizar(int postId)
        {
            var res = await _service.GetAnalisisPostAsync(postId);
            return res == null ? NotFound("No se encontró el post") : Ok(res);
        }

        [HttpGet("aleatorio")]
        public async Task<IActionResult> Aleatorio() => Ok(await _service.GetComentarioAleatorioAsync());
    }
}