using Microsoft.EntityFrameworkCore;
using SistemaControlPrestamos.Application.Interfaces;
using SistemaControlPrestamos.Domain.Entities;
using SistemaControlPrestamos.Infrastructure.Data;

namespace SistemaControlPrestamos.Infrastructure.Repositories;

public class BibliotecaRepository(BibliotecaDbContext db) : IBibliotecaRepository
{
    public Task<List<Libro>> ObtenerLibrosAsync() => db.Libros.AsNoTracking().OrderBy(x => x.Titulo).ToListAsync();
    public Task<Libro?> ObtenerLibroAsync(int id) => db.Libros.Include(x => x.Prestamos).FirstOrDefaultAsync(x => x.Id == id);
    public void AgregarLibro(Libro libro) => db.Libros.Add(libro);
    public void EliminarLibro(Libro libro) => db.Libros.Remove(libro);

    public Task<List<Estudiante>> ObtenerEstudiantesAsync() => db.Estudiantes.AsNoTracking().OrderBy(x => x.Apellido).ThenBy(x => x.Nombre).ToListAsync();
    public Task<Estudiante?> ObtenerEstudianteAsync(int id) => db.Estudiantes.Include(x => x.Prestamos).FirstOrDefaultAsync(x => x.Id == id);
    public void AgregarEstudiante(Estudiante estudiante) => db.Estudiantes.Add(estudiante);
    public void EliminarEstudiante(Estudiante estudiante) => db.Estudiantes.Remove(estudiante);

    public Task<List<Prestamo>> ObtenerPrestamosAsync() => db.Prestamos
        .Include(x => x.Estudiante).Include(x => x.Libro).Include(x => x.Devolucion)
        .OrderByDescending(x => x.FechaPrestamo).ToListAsync();

    public Task<Prestamo?> ObtenerPrestamoAsync(int id) => db.Prestamos
        .Include(x => x.Estudiante).Include(x => x.Libro).Include(x => x.Devolucion)
        .FirstOrDefaultAsync(x => x.Id == id);

    public void AgregarPrestamo(Prestamo prestamo) => db.Prestamos.Add(prestamo);
    public void AgregarDevolucion(Devolucion devolucion) => db.Devoluciones.Add(devolucion);
    public Task GuardarCambiosAsync() => db.SaveChangesAsync();
}
