namespace SistemaControlPrestamos.Application.DTOs;

public class EstudianteDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string NombreCompleto => $"{Nombre} {Apellido}";
    public string Matricula { get; set; } = string.Empty;
    public string Curso { get; set; } = string.Empty;
}
