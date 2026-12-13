namespace SistemaControlPrestamos.Domain.Entities;

public abstract class Persona
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;

    protected Persona() { }

    protected Persona(string nombre, string apellido)
    {
        Nombre = nombre;
        Apellido = apellido;
    }

    public string ObtenerNombreCompleto() => $"{Nombre} {Apellido}";
    public abstract string ObtenerTipo();
}
