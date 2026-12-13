using System.ComponentModel.DataAnnotations;

namespace SistemaControlPrestamos.Application.DTOs;

public class RegistrarLibroRequest
{
    [Required, StringLength(150)] public string Titulo { get; set; } = string.Empty;
    [Required, StringLength(120)] public string Autor { get; set; } = string.Empty;
    [StringLength(30)] public string ISBN { get; set; } = string.Empty;
    [StringLength(80)] public string Categoria { get; set; } = string.Empty;
    [Range(1, 10000)] public int EjemplaresTotales { get; set; } = 1;
}

public class ActualizarLibroRequest : RegistrarLibroRequest { }

public class RegistrarEstudianteRequest
{
    [Required, StringLength(80)] public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(80)] public string Apellido { get; set; } = string.Empty;
    [Required, StringLength(30)] public string Matricula { get; set; } = string.Empty;
    [Required, StringLength(40)] public string Curso { get; set; } = string.Empty;
}

public class ActualizarEstudianteRequest : RegistrarEstudianteRequest { }

public class RegistrarPrestamoRequest
{
    [Range(1, int.MaxValue)] public int EstudianteId { get; set; }
    [Range(1, int.MaxValue)] public int LibroId { get; set; }
    [Range(1, 60)] public int DiasPrestamo { get; set; } = 7;
}

public class RegistrarDevolucionRequest
{
    public DateTime? FechaDevolucion { get; set; }
}
