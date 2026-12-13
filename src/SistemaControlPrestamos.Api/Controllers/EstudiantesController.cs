using Microsoft.AspNetCore.Mvc;
using SistemaControlPrestamos.Application.DTOs;
using SistemaControlPrestamos.Application.Interfaces;

namespace SistemaControlPrestamos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstudiantesController(IBibliotecaService servicio) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<EstudianteDto>>> ObtenerTodos() => Ok(await servicio.ObtenerEstudiantesAsync());

    [HttpPost]
    public async Task<ActionResult<EstudianteDto>> Crear(RegistrarEstudianteRequest request)
    {
        try { return Ok(await servicio.CrearEstudianteAsync(request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { mensaje = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<EstudianteDto>> Actualizar(int id, ActualizarEstudianteRequest request)
    {
        try { return Ok(await servicio.ActualizarEstudianteAsync(id, request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { mensaje = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        try { await servicio.EliminarEstudianteAsync(id); return NoContent(); }
        catch (InvalidOperationException ex) { return BadRequest(new { mensaje = ex.Message }); }
    }
}
