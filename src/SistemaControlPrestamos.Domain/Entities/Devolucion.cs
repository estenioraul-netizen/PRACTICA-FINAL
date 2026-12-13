namespace SistemaControlPrestamos.Domain.Entities;

public class Devolucion
{
    public int Id { get; set; }
    public int PrestamoId { get; set; }
    public DateTime FechaDevolucion { get; set; }
    public int DiasRetraso { get; set; }
    public decimal Mora { get; set; }
    public Prestamo Prestamo { get; set; } = null!;

    public Devolucion() { }

    public Devolucion(int prestamoId, DateTime fechaDevolucion, DateTime fechaVencimiento, decimal moraPorDia = 25m)
    {
        PrestamoId = prestamoId;
        FechaDevolucion = fechaDevolucion.Date;
        DiasRetraso = Math.Max(0, (FechaDevolucion - fechaVencimiento.Date).Days);
        Mora = DiasRetraso * moraPorDia;
    }
}
