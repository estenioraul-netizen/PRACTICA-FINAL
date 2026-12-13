namespace SistemaControlPrestamos.Application.DTOs;

public class LibroDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public int EjemplaresTotales { get; set; }
    public int EjemplaresDisponibles { get; set; }
}
