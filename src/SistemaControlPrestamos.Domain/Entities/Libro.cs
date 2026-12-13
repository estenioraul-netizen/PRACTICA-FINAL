namespace SistemaControlPrestamos.Domain.Entities;

public class Libro
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public int EjemplaresTotales { get; set; }
    public int EjemplaresDisponibles { get; set; }
    public ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();

    // Sobrecarga de métodos: permite consultar disponibilidad de uno o de varios ejemplares.
    public bool EstaDisponible() => EstaDisponible(1);

    public bool EstaDisponible(int cantidadSolicitada) =>
        cantidadSolicitada > 0 && EjemplaresDisponibles >= cantidadSolicitada;

    public Libro() { }

    public Libro(string titulo, string autor, string isbn, string categoria, int ejemplaresTotales)
    {
        if (string.IsNullOrWhiteSpace(titulo)) throw new ArgumentException("El título es obligatorio.");
        if (ejemplaresTotales < 1) throw new ArgumentException("Debe existir al menos un ejemplar.");

        Titulo = titulo.Trim();
        Autor = autor.Trim();
        ISBN = isbn.Trim();
        Categoria = categoria.Trim();
        EjemplaresTotales = ejemplaresTotales;
        EjemplaresDisponibles = ejemplaresTotales;
    }
}
