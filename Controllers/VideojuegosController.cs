using Microsoft.AspNetCore.Mvc;
using XavierAlcerro_20221930056.Models;
using XavierAlcerro_20221930056.Services.Application;

namespace XavierAlcerro_20221930056.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideojuegosController : ControllerBase
    {
        private readonly IVideojuegoService _videojuegoService;

        public VideojuegosController(IVideojuegoService videojuegoService)
        {
            _videojuegoService = videojuegoService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Videojuego>> GetVideojuegos()
        {
            return Ok(_videojuegoService.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<Videojuego> GetVideojuego(int id)
        {
            var videojuego = _videojuegoService.GetById(id);

            if (videojuego == null)
            {
                return NotFound($"Videojuego con ID {id} no encontrado.");
            }

            return Ok(videojuego);
        }

        [HttpPost]
        public ActionResult<Videojuego> PostVideojuego(Videojuego videojuego)
        {
            if (_videojuegoService.Add(videojuego))
            {
                return CreatedAtAction(nameof(GetVideojuego), new { id = videojuego.Id }, videojuego);
            }

            return BadRequest("Datos del videojuego inválidos o incompletos.");
        }

        [HttpPut("{id}")]
        public IActionResult PutVideojuego(int id, Videojuego videojuego)
        {
            if (_videojuegoService.Update(id, videojuego))
            {
                return Ok($"Videojuego con ID {id} actualizado correctamente.");
            }

            return NotFound($"Videojuego con ID {id} no encontrado o datos inválidos.");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteVideojuego(int id)
        {
            if (_videojuegoService.Delete(id))
            {
                return Ok($"Videojuego con ID {id} eliminado correctamente.");
            }

            return NotFound($"Videojuego con ID {id} no encontrado.");
        }
    }
}