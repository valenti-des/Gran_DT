using Microsoft.AspNetCore.Mvc;
using Biblio;
using Servicios;

namespace GranDTApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PuntuacionController : ControllerBase
{
    private readonly ServiciosPuntuacion _serviciosPuntuacion;

public PuntuacionController(ServiciosPuntuacion serviciosPuntuacion)
    {
        _serviciosPuntuacion = serviciosPuntuacion;
    }

    [HttpPost("~/api/futbolistas/{idFutbolista}/puntuaciones")]
    public ActionResult<puntuacionSalida> Agregar(
        ushort idFutbolista,
        [FromBody] PuntuacionCreacion puntuacion)
    {
        try
        {
            var nuevaPuntuacion = new Puntuacion
            {
                idFutbolista = idFutbolista,
                puntuacion = puntuacion.puntuacion,
                nroFecha = puntuacion.nroFecha
            };

            var creado = _serviciosPuntuacion.Agregar(nuevaPuntuacion);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { idPuntuacion = creado.idPuntuacion },
                ConvertirASalida(creado));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet]
    public ActionResult<IEnumerable<puntuacionSalida>> ObtenerTodos()
    {
        try
        {
            return Ok(_serviciosPuntuacion.ObtenerTodos().Select(ConvertirASalida));
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("{idPuntuacion}")]
    //[HttpGet]
    public ActionResult<puntuacionSalida> ObtenerPorId(uint idPuntuacion)
    {
        try
        {
            var puntuacion = _serviciosPuntuacion.ObtenerPorId(idPuntuacion);
            if (puntuacion == null)
            {
                return NotFound(new { error = "La puntuación no existe." });
            }

            return Ok(ConvertirASalida(puntuacion));
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    private static puntuacionSalida ConvertirASalida(Puntuacion puntuacion) =>
        new()
        {
            idFutbolista = puntuacion.idFutbolista,
            puntuacion = puntuacion.puntuacion,
            nroFecha = puntuacion.nroFecha
        };

    [HttpDelete("{idPuntuacion}")]
    public ActionResult Eliminar(uint idPuntuacion)
    {
        try
        {
            var puntuacion = _serviciosPuntuacion.ObtenerPorId(idPuntuacion);
            if (puntuacion is null)
                return NotFound(new { error = "La puntuación no existe." });

            var eliminado = _serviciosPuntuacion.Eliminar(idPuntuacion);
            if (!eliminado)
                return StatusCode(500, new { error = "No se pudo eliminar la puntuación." });

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
