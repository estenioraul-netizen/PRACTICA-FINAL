using SistemaControlPrestamos.Domain.Entities;

namespace SistemaControlPrestamos.Application.Interfaces;

public interface IBibliotecaRepository
{
    Task<List<Libro>> ObtenerLibrosAsync();
    Task<Libro?> ObtenerLibroAsync(int id);
    void AgregarLibro(Libro libro);
    void EliminarLibro(Libro libro);

    Task<List<Estudiante>> ObtenerEstudiantesAsync();
    Task<Estudiante?> ObtenerEstudianteAsync(int id);
    void AgregarEstudiante(Estudiante estudiante);
    void EliminarEstudiante(Estudiante estudiante);

    Task<List<Prestamo>> ObtenerPrestamosAsync();
    Task<Prestamo?> ObtenerPrestamoAsync(int id);
    void AgregarPrestamo(Prestamo prestamo);
    void AgregarDevolucion(Devolucion devolucion);

    Task GuardarCambiosAsync();
}
