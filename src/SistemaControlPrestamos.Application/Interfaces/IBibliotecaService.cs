using SistemaControlPrestamos.Application.DTOs;

namespace SistemaControlPrestamos.Application.Interfaces;

public interface IBibliotecaService
{
    Task<List<LibroDto>> ObtenerLibrosAsync();
    Task<LibroDto?> ObtenerLibroAsync(int id);
    Task<LibroDto> CrearLibroAsync(RegistrarLibroRequest request);
    Task<LibroDto> ActualizarLibroAsync(int id, ActualizarLibroRequest request);
    Task EliminarLibroAsync(int id);

    Task<List<EstudianteDto>> ObtenerEstudiantesAsync();
    Task<EstudianteDto> CrearEstudianteAsync(RegistrarEstudianteRequest request);
    Task<EstudianteDto> ActualizarEstudianteAsync(int id, ActualizarEstudianteRequest request);
    Task EliminarEstudianteAsync(int id);

    Task<List<PrestamoDto>> ObtenerPrestamosAsync();
    Task<PrestamoDto> CrearPrestamoAsync(RegistrarPrestamoRequest request);
    Task<PrestamoDto> RegistrarDevolucionAsync(int prestamoId, RegistrarDevolucionRequest request);
}
