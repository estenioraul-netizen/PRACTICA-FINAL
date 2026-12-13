using Microsoft.AspNetCore.Mvc;
using SistemaControlPrestamos.Application.DTOs;
using SistemaControlPrestamos.Application.Interfaces;

namespace SistemaControlPrestamos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrestamosController(IBibliotecaService servicio) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PrestamoDto>>> ObtenerTodos() => Ok(await servicio.ObtenerPrestamosAsync());

    [HttpPost]
    public async Task<ActionResult<PrestamoDto>> Crear(RegistrarPrestamoRequest request)
    {
        try { return Ok(await servicio.CrearPrestamoAsync(request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { mensaje = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
    }

    [HttpPost("{id:int}/devolucion")]
    public async Task<ActionResult<PrestamoDto>> RegistrarDevolucion(int id, RegistrarDevolucionRequest request)
    {
        try { return Ok(await servicio.RegistrarDevolucionAsync(id, request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { mensaje = ex.Message }); }
    }
}
