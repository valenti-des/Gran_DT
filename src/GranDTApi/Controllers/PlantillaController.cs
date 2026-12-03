using Microsoft.AspNetCore.Mvc;
using Biblio;
using Servicios;
using MySqlConnector;

namespace GranDTApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlantillaController : ControllerBase
{
    private readonly ServiciosPlantilla _serviciosPlantilla;

    public PlantillaController(ServiciosPlantilla serviciosPlantilla)
    {
        _serviciosPlantilla = serviciosPlantilla;
    }

    [HttpPost]
    public ActionResult<PlantillaSalida> Agregar([FromBody] PlantillaCreacion plantilla)
    {
        try
        {
            var nuevoPlantilla = new Plantilla
            {
                nombreP = plantilla.nombreP,
                presupuesto = 90000000m,
                cantFutbolista = 0,
                idUsuario = plantilla.idUsuario
            };

            var creado = _serviciosPlantilla.Agregar(nuevoPlantilla);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { idPlantilla = creado.idPlantilla },
                ConvertirASalida(creado));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet]
    public ActionResult<IEnumerable<PlantillaSalida>> ObtenerTodos()
    {
        try
        {
            return Ok(_serviciosPlantilla.ObtenerTodos().Select(ConvertirASalida));
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("usuario/{idUsuario}")]
    public ActionResult<PlantillaSalida> ObtenerTodoDelUsuario(ushort idUsuario)
    {
        try
        {
            var plantilla = _serviciosPlantilla.ObtenerTodoDelUsuario(idUsuario);
            if (plantilla is null)
            {
                return NotFound(new { error = "El usuario no tiene una plantilla." });
            }

            return Ok(ConvertirASalida(plantilla));
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{idPlantilla}")]
    public ActionResult<PlantillaSalida> ObtenerPorId(uint idPlantilla)
    {
        try
        {
            var plantilla = _serviciosPlantilla.ObtenerPorId(idPlantilla);
            if (plantilla == null)
            {
                return NotFound(new { error = "La plantilla no existe." });
            }

            return Ok(ConvertirASalida(plantilla));
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("~/api/plantillas/{idPlantilla}/validez")]
    public ActionResult<PlantillaValidezSalida> ObtenerValidez(uint idPlantilla)
    {
        try
        {
            var validez = _serviciosPlantilla.ObtenerValidez(idPlantilla);
            if (validez is null)
                return NotFound(new { error = "La plantilla no existe." });

            return Ok(validez);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("~/api/plantillas/{idPlantilla}/puntaje/{fecha}")]
    public ActionResult<decimal> ObtenerPuntajeFecha(uint idPlantilla, byte fecha)
    {
        try
        {
            var puntaje = _serviciosPlantilla.ObtenerPuntajeFecha(idPlantilla, fecha);
            if (puntaje is null)
                return NotFound(new { error = "La plantilla no existe." });

            return Ok(puntaje.Value);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (MySqlException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpDelete("{idPlantilla}")]
    public ActionResult Eliminar(uint idPlantilla)
    {
        try
        {
            var plantilla = _serviciosPlantilla.ObtenerPorId(idPlantilla);
            if (plantilla is null)
                return NotFound(new { error = "La plantilla no existe." });

            var eliminado = _serviciosPlantilla.Eliminar(idPlantilla);
            if (!eliminado)
                return StatusCode(500, new { error = "No se pudo eliminar la plantilla." });

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    private static PlantillaSalida ConvertirASalida(Plantilla plantilla) =>
        new()
        {
            idPlantilla = plantilla.idPlantilla,
            nombreP = plantilla.nombreP,
            presupuesto = plantilla.presupuesto,
            cantFutbolista = plantilla.cantFutbolista,
            maxFutbolistas = plantilla.maxFutbolistas,
            idUsuario = plantilla.idUsuario,
            detalles = plantilla.detalles
                .Select(detalle => new PlantillaFutbolistaSalida
                {
                    idFutbolista = detalle.idFutbolista,
                    futbolistaTitular = detalle.futbolistaTitular,
                    nombreFutbolista = detalle.nombreFutbolista
                })
                .ToList()
        };
}
