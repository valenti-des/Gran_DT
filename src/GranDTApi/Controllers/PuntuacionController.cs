using Microsoft.AspNetCore.Mvc;
using Biblio;
using Servicios;
using MySqlConnector;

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
        uint idFutbolista,
        [FromBody] PuntuacionCreacion puntuacion)
    {
        try
        {
            if (idFutbolista == 0 || idFutbolista > ushort.MaxValue)
            {
                return NotFound(new { error = "El futbolista no existe." });
            }

            var nuevaPuntuacion = new Puntuacion
            {
                idFutbolista = (ushort)idFutbolista,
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
        catch (MySqlException ex) when (
            ex.SqlState == "45000" ||
            ex.Number is 1062 or 1644 ||
            ex.Message.Contains("ya tiene una puntuacion", StringComparison.OrdinalIgnoreCase) ||
            ex.Message.Contains("ya tiene una puntuación", StringComparison.OrdinalIgnoreCase) ||
            ex.Message.Contains("duplicate", StringComparison.OrdinalIgnoreCase) ||
            ex.Message.Contains("duplicada", StringComparison.OrdinalIgnoreCase))
        {
            return Conflict(new
            {
                error = "El futbolista ya tiene una puntuación registrada para esa fecha."
            });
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
