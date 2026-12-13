using Microsoft.EntityFrameworkCore;
using SistemaControlPrestamos.Application.Interfaces;
using SistemaControlPrestamos.Application.Services;
using SistemaControlPrestamos.Infrastructure.Data;
using SistemaControlPrestamos.Infrastructure.Repositories;
using SistemaControlPrestamos.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddCors(options => options.AddPolicy("BlazorClient", policy =>
    policy.WithOrigins("http://localhost:5280", "https://localhost:7280")
          .AllowAnyHeader().AllowAnyMethod()));

var connectionString = builder.Configuration.GetConnectionString("Biblioteca")
    ?? @"Server=(localdb)\MSSQLLocalDB;Database=BibliotecaEscolarDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

builder.Services.AddDbContext<BibliotecaDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<IBibliotecaRepository, BibliotecaRepository>();
builder.Services.AddScoped<IBibliotecaService, BibliotecaService>();

var app = builder.Build();

app.UseCors("BlazorClient");
app.MapControllers();
app.MapGet("/", () => Results.Ok(new { mensaje = "API del Sistema de Control de Préstamos de Libros Escolares", estado = "Funcionando" }));

// Para esta primera versión académica, EF Core crea la base de datos y sus tablas al iniciar.
// Más adelante podemos sustituir EnsureCreated por migraciones de EF Core.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BibliotecaDbContext>();
    await db.Database.EnsureCreatedAsync();

    // Datos de demostración: se insertan solamente cuando las tablas están vacías.
    if (!await db.Libros.AnyAsync())
    {
        db.Libros.AddRange(
            new Libro("Don Quijote de la Mancha", "Miguel de Cervantes", "9788420412146", "Literatura", 4),
            new Libro("Cien años de soledad", "Gabriel García Márquez", "9780307474728", "Literatura", 3),
            new Libro("La Odisea", "Homero", "9788420634891", "Clásico", 2),
            new Libro("Matemática básica", "Equipo editorial", "9780000000001", "Matemáticas", 5)
        );
    }

    if (!await db.Estudiantes.AnyAsync())
    {
        db.Estudiantes.AddRange(
            new Estudiante("Ana", "Pérez", "EST-001", "4to de secundaria"),
            new Estudiante("Luis", "Gómez", "EST-002", "5to de secundaria"),
            new Estudiante("María", "Rodríguez", "EST-003", "3ro de secundaria")
        );
    }

    await db.SaveChangesAsync();
}

app.Run();
