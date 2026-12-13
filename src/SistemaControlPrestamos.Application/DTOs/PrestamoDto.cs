namespace SistemaControlPrestamos.Application.DTOs;

public class PrestamoDto
{
    public int Id { get; set; }
    public string Estudiante { get; set; } = string.Empty;
    public string Libro { get; set; } = string.Empty;
    public DateTime FechaPrestamo { get; set; }
    public DateTime FechaVencimiento { get; set; }
    public DateTime? FechaDevolucion { get; set; }
    public string Estado { get; set; } = string.Empty;
    public int DiasRetraso { get; set; }
    public decimal Mora { get; set; }
}
