using Microsoft.AspNetCore.Mvc;
using SistemaControlPrestamos.Application.DTOs;
using SistemaControlPrestamos.Application.Interfaces;

namespace SistemaControlPrestamos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LibrosController(IBibliotecaService servicio) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<LibroDto>>> ObtenerTodos() => Ok(await servicio.ObtenerLibrosAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LibroDto>> ObtenerPorId(int id)
    {
        var libro = await servicio.ObtenerLibroAsync(id);
        return libro is null ? NotFound(new { mensaje = "Libro no encontrado." }) : Ok(libro);
    }

    [HttpPost]
    public async Task<ActionResult<LibroDto>> Crear(RegistrarLibroRequest request)
    {
        try { var libro = await servicio.CrearLibroAsync(request); return CreatedAtAction(nameof(ObtenerPorId), new { id = libro.Id }, libro); }
        catch (InvalidOperationException ex) { return BadRequest(new { mensaje = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<LibroDto>> Actualizar(int id, ActualizarLibroRequest request)
    {
        try { return Ok(await servicio.ActualizarLibroAsync(id, request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { mensaje = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        try { await servicio.EliminarLibroAsync(id); return NoContent(); }
        catch (InvalidOperationException ex) { return BadRequest(new { mensaje = ex.Message }); }
    }
}
