namespace SistemaControlPrestamos.Domain.Entities;

public class Estudiante : Persona
{
    public string Matricula { get; set; } = string.Empty;
    public string Curso { get; set; } = string.Empty;
    public ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();

    public Estudiante() { }

    public Estudiante(string nombre, string apellido, string matricula, string curso)
        : base(nombre, apellido)
    {
        Matricula = matricula;
        Curso = curso;
    }

    public override string ObtenerTipo() => "Estudiante";
}
