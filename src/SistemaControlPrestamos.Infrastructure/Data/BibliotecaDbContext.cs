using Microsoft.EntityFrameworkCore;
using SistemaControlPrestamos.Domain.Entities;

namespace SistemaControlPrestamos.Infrastructure.Data;

public class BibliotecaDbContext(DbContextOptions<BibliotecaDbContext> options) : DbContext(options)
{
    public DbSet<Libro> Libros => Set<Libro>();
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    public DbSet<Prestamo> Prestamos => Set<Prestamo>();
    public DbSet<Devolucion> Devoluciones => Set<Devolucion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Libro>(entity =>
        {
            entity.ToTable("Libros");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Titulo).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Autor).HasMaxLength(120).IsRequired();
            entity.Property(x => x.ISBN).HasMaxLength(30);
            entity.Property(x => x.Categoria).HasMaxLength(80);
        });

        // EF Core guarda la clase base abstracta Persona y Estudiante en una tabla (TPH).
        modelBuilder.Entity<Estudiante>(entity =>
        {
            entity.ToTable("Estudiantes");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Nombre).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Apellido).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Matricula).HasMaxLength(30).IsRequired();
            entity.HasIndex(x => x.Matricula).IsUnique();
            entity.Property(x => x.Curso).HasMaxLength(40).IsRequired();
        });

        modelBuilder.Entity<Prestamo>(entity =>
        {
            entity.ToTable("Prestamos");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Estado).HasMaxLength(20).IsRequired();
            entity.HasOne(x => x.Libro).WithMany(x => x.Prestamos)
                .HasForeignKey(x => x.LibroId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Estudiante).WithMany(x => x.Prestamos)
                .HasForeignKey(x => x.EstudianteId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Devolucion>(entity =>
        {
            entity.ToTable("Devoluciones");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Mora).HasPrecision(10, 2);
            entity.HasOne(x => x.Prestamo).WithOne(x => x.Devolucion)
                .HasForeignKey<Devolucion>(x => x.PrestamoId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.PrestamoId).IsUnique();
        });
    }
}
