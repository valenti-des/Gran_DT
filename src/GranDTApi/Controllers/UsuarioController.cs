using Microsoft.AspNetCore.Mvc;
using Biblio;
using Servicios;

namespace GranDTApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly ServiciosUsuario _serviciosUsuario;
    private readonly ServiciosPlantilla _serviciosPlantilla;

    public UsuarioController(ServiciosUsuario serviciosUsuario, ServiciosPlantilla serviciosPlantilla)
    {
        _serviciosUsuario = serviciosUsuario;
        _serviciosPlantilla = serviciosPlantilla;
    }

    [HttpPost]
    public ActionResult<UsuarioSalida> Agregar([FromBody] UsuarioCreacion usuario)
    {
        try
        {
            var nuevoUsuario = new Usuario
            {
                nombre = usuario.nombre,
                apellido = usuario.apellido,
                fechaNac = usuario.fechaNac,
                contrasena = usuario.contrasena,
                email = usuario.email
            };

            var creado = _serviciosUsuario.Agregar(nuevoUsuario);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = creado.idUsuario },
                ConvertirASalida(creado));
        }
        catch (ArgumentException ex) when (ex.Message.StartsWith("El email ya está registrado."))
        {
            return Conflict(new { error = ex.Message });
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
    public ActionResult<IEnumerable<UsuarioSalida>> ObtenerTodos()
    {
        try
        {
            return Ok(_serviciosUsuario.ObtenerTodos().Select(ConvertirASalida));
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public ActionResult<UsuarioSalida> ObtenerPorId(byte idUsuario)
    {
        try
        {
            var usuario = _serviciosUsuario.ObtenerPorId(idUsuario);
            if (usuario == null)
            {
                return NotFound(new { error = "El usuario no existe." });
            }

            return Ok(ConvertirASalida(usuario));
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    private static UsuarioSalida ConvertirASalida(Usuario usuario) =>
        new()
        {
            idUsuario = usuario.idUsuario,
            nombre = usuario.nombre,
            apellido = usuario.apellido,
            email = usuario.email,
            fechaNac = usuario.fechaNac
        };

    [HttpGet("~/api/usuarios/{id}/plantillas")]
    public ActionResult<List<Plantilla>> ObtenerPlantillasPorIdUsuario(uint id)
    {
        if (id == 0 || id > ushort.MaxValue)
        {
            return NotFound(new { error = "El usuario no existe." });
        }

        try
        {
            var plantillas = _serviciosUsuario.ObtenerPlantillasPorIdUsuario((ushort)id);
            return Ok(plantillas);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("~/api/usuarios/{usuarioId:int}/plantillas")]
    public ActionResult<Plantilla> CrearPlantilla(int usuarioId, [FromBody] PlantillaCreacionUsuario plantilla)
    {
        if (usuarioId < 1 || usuarioId > ushort.MaxValue ||
            _serviciosUsuario.ObtenerPorId((ushort)usuarioId) is null)
        {
            return NotFound(new { error = "El usuario no existe." });
        }

        try
        {
            var nuevaPlantilla = new Plantilla
            {
                nombreP = plantilla.nombreP,
                presupuesto = 90000000m,
                cantFutbolista = 0,
                idUsuario = (ushort)usuarioId
            };

            var creada = _serviciosPlantilla.Agregar(nuevaPlantilla);
            return CreatedAtAction(
                nameof(PlantillaController.ObtenerPorId),
                "Plantilla",
                new { idPlantilla = creada.idPlantilla },
                creada);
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

    [HttpDelete("{id}")]
    public ActionResult Eliminar(ushort idUsuario)
    {
        try
        {
            var usuario = _serviciosUsuario.ObtenerPorId(idUsuario);
            if (usuario is null)
                return NotFound(new { error = "El usuario no existe." });

            var eliminado = _serviciosUsuario.Eliminar(idUsuario);
            if (!eliminado)
                return StatusCode(500, new { error = "No se pudo eliminar el usuario." });

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
