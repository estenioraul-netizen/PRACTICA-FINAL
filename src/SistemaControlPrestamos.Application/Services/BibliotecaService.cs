using SistemaControlPrestamos.Application.DTOs;
using SistemaControlPrestamos.Application.Interfaces;
using SistemaControlPrestamos.Domain.Entities;

namespace SistemaControlPrestamos.Application.Services;

public class BibliotecaService(IBibliotecaRepository repositorio) : IBibliotecaService
{
    private const decimal MoraPorDia = 25m;

    public async Task<List<LibroDto>> ObtenerLibrosAsync() =>
        (await repositorio.ObtenerLibrosAsync()).Select(MapearLibro).ToList();

    public async Task<LibroDto?> ObtenerLibroAsync(int id)
    {
        var libro = await repositorio.ObtenerLibroAsync(id);
        return libro is null ? null : MapearLibro(libro);
    }

    public async Task<LibroDto> CrearLibroAsync(RegistrarLibroRequest request)
    {
        var libro = new Libro(request.Titulo, request.Autor, request.ISBN, request.Categoria, request.EjemplaresTotales);
        repositorio.AgregarLibro(libro);
        await repositorio.GuardarCambiosAsync();
        return MapearLibro(libro);
    }

    public async Task<LibroDto> ActualizarLibroAsync(int id, ActualizarLibroRequest request)
    {
        var libro = await repositorio.ObtenerLibroAsync(id) ?? throw new InvalidOperationException("No se encontró el libro.");
        var prestados = libro.EjemplaresTotales - libro.EjemplaresDisponibles;
        if (request.EjemplaresTotales < prestados)
            throw new InvalidOperationException("La cantidad total no puede ser menor que los ejemplares actualmente prestados.");

        libro.Titulo = request.Titulo.Trim();
        libro.Autor = request.Autor.Trim();
        libro.ISBN = request.ISBN.Trim();
        libro.Categoria = request.Categoria.Trim();
        libro.EjemplaresTotales = request.EjemplaresTotales;
        libro.EjemplaresDisponibles = request.EjemplaresTotales - prestados;
        await repositorio.GuardarCambiosAsync();
        return MapearLibro(libro);
    }

    public async Task EliminarLibroAsync(int id)
    {
        var libro = await repositorio.ObtenerLibroAsync(id) ?? throw new InvalidOperationException("No se encontró el libro.");
        if (libro.Prestamos.Count > 0) throw new InvalidOperationException("No se puede eliminar un libro que tiene historial de préstamos.");
        repositorio.EliminarLibro(libro);
        await repositorio.GuardarCambiosAsync();
    }

    public async Task<List<EstudianteDto>> ObtenerEstudiantesAsync() =>
        (await repositorio.ObtenerEstudiantesAsync()).Select(MapearEstudiante).ToList();

    public async Task<EstudianteDto> CrearEstudianteAsync(RegistrarEstudianteRequest request)
    {
        var estudiantes = await repositorio.ObtenerEstudiantesAsync();
        if (estudiantes.Any(e => e.Matricula.Equals(request.Matricula.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Ya existe un estudiante con esa matrícula.");

        var estudiante = new Estudiante(request.Nombre.Trim(), request.Apellido.Trim(), request.Matricula.Trim(), request.Curso.Trim());
        repositorio.AgregarEstudiante(estudiante);
        await repositorio.GuardarCambiosAsync();
        return MapearEstudiante(estudiante);
    }

    public async Task<EstudianteDto> ActualizarEstudianteAsync(int id, ActualizarEstudianteRequest request)
    {
        var estudiante = await repositorio.ObtenerEstudianteAsync(id) ?? throw new InvalidOperationException("No se encontró el estudiante.");
        var estudiantes = await repositorio.ObtenerEstudiantesAsync();
        if (estudiantes.Any(e => e.Id != id && e.Matricula.Equals(request.Matricula.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Otro estudiante ya utiliza esa matrícula.");

        estudiante.Nombre = request.Nombre.Trim();
        estudiante.Apellido = request.Apellido.Trim();
        estudiante.Matricula = request.Matricula.Trim();
        estudiante.Curso = request.Curso.Trim();
        await repositorio.GuardarCambiosAsync();
        return MapearEstudiante(estudiante);
    }

    public async Task EliminarEstudianteAsync(int id)
    {
        var estudiante = await repositorio.ObtenerEstudianteAsync(id) ?? throw new InvalidOperationException("No se encontró el estudiante.");
        if (estudiante.Prestamos.Count > 0) throw new InvalidOperationException("No se puede eliminar un estudiante que tiene historial de préstamos.");
        repositorio.EliminarEstudiante(estudiante);
        await repositorio.GuardarCambiosAsync();
    }

    public async Task<List<PrestamoDto>> ObtenerPrestamosAsync() =>
        (await repositorio.ObtenerPrestamosAsync()).Select(MapearPrestamo).ToList();

    public async Task<PrestamoDto> CrearPrestamoAsync(RegistrarPrestamoRequest request)
    {
        var estudiante = await repositorio.ObtenerEstudianteAsync(request.EstudianteId)
            ?? throw new InvalidOperationException("Debes seleccionar un estudiante válido.");
        var libro = await repositorio.ObtenerLibroAsync(request.LibroId)
            ?? throw new InvalidOperationException("Debes seleccionar un libro válido.");
        if (!libro.EstaDisponible()) throw new InvalidOperationException("No hay ejemplares disponibles de ese libro.");

        var prestamo = new Prestamo(estudiante.Id, libro.Id, DateTime.Today, request.DiasPrestamo)
        {
            Estudiante = estudiante,
            Libro = libro
        };
        libro.EjemplaresDisponibles--;
        repositorio.AgregarPrestamo(prestamo);
        await repositorio.GuardarCambiosAsync();
        return MapearPrestamo(prestamo);
    }

    public async Task<PrestamoDto> RegistrarDevolucionAsync(int prestamoId, RegistrarDevolucionRequest request)
    {
        var prestamo = await repositorio.ObtenerPrestamoAsync(prestamoId)
            ?? throw new InvalidOperationException("No se encontró el préstamo.");
        if (prestamo.Devolucion is not null) throw new InvalidOperationException("Este préstamo ya fue devuelto.");

        var fecha = (request.FechaDevolucion ?? DateTime.Today).Date;
        if (fecha < prestamo.FechaPrestamo.Date) throw new InvalidOperationException("La fecha de devolución no puede ser anterior al préstamo.");

        var devolucion = new Devolucion(prestamo.Id, fecha, prestamo.FechaVencimiento, MoraPorDia)
        {
            Prestamo = prestamo
        };
        prestamo.Devolucion = devolucion;
        prestamo.Estado = "Devuelto";
        prestamo.Libro.EjemplaresDisponibles++;
        repositorio.AgregarDevolucion(devolucion);
        await repositorio.GuardarCambiosAsync();
        return MapearPrestamo(prestamo);
    }

    private static LibroDto MapearLibro(Libro libro) => new()
    {
        Id = libro.Id, Titulo = libro.Titulo, Autor = libro.Autor, ISBN = libro.ISBN,
        Categoria = libro.Categoria, EjemplaresTotales = libro.EjemplaresTotales,
        EjemplaresDisponibles = libro.EjemplaresDisponibles
    };

    private static EstudianteDto MapearEstudiante(Estudiante estudiante) => new()
    {
        Id = estudiante.Id, Nombre = estudiante.Nombre, Apellido = estudiante.Apellido,
        Matricula = estudiante.Matricula, Curso = estudiante.Curso
    };

    private static PrestamoDto MapearPrestamo(Prestamo prestamo) => new()
    {
        Id = prestamo.Id,
        Estudiante = prestamo.Estudiante?.ObtenerNombreCompleto() ?? "Estudiante",
        Libro = prestamo.Libro?.Titulo ?? "Libro",
        FechaPrestamo = prestamo.FechaPrestamo,
        FechaVencimiento = prestamo.FechaVencimiento,
        FechaDevolucion = prestamo.Devolucion?.FechaDevolucion,
        Estado = prestamo.Estado,
        DiasRetraso = prestamo.Devolucion?.DiasRetraso ?? (prestamo.EstaVencido(DateTime.Today) ? (DateTime.Today - prestamo.FechaVencimiento.Date).Days : 0),
        Mora = prestamo.Devolucion?.Mora ?? 0m
    };
}
