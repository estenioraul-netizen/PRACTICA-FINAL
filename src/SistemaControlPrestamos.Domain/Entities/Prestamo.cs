namespace SistemaControlPrestamos.Domain.Entities;

public class Prestamo
{
    public int Id { get; set; }
    public int EstudianteId { get; set; }
    public int LibroId { get; set; }
    public DateTime FechaPrestamo { get; set; }
    public DateTime FechaVencimiento { get; set; }
    public string Estado { get; set; } = "Activo";
    public Estudiante Estudiante { get; set; } = null!;
    public Libro Libro { get; set; } = null!;
    public Devolucion? Devolucion { get; set; }

    public Prestamo() { }

    public Prestamo(int estudianteId, int libroId, DateTime fechaPrestamo, int diasPrestamo = 7)
    {
        if (diasPrestamo < 1) throw new ArgumentException("El préstamo debe durar al menos un día.");
        EstudianteId = estudianteId;
        LibroId = libroId;
        FechaPrestamo = fechaPrestamo.Date;
        FechaVencimiento = fechaPrestamo.Date.AddDays(diasPrestamo);
        Estado = "Activo";
    }

    public bool EstaVencido(DateTime fechaConsulta) =>
        Devolucion is null && fechaConsulta.Date > FechaVencimiento.Date;
}
