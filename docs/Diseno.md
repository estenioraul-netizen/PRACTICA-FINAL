# Diseño preliminar

## Clases principales

- `Persona` (abstracta): contiene Id, Nombre, Apellido y el método abstracto `ObtenerTipo()`.
- `Estudiante` hereda de `Persona`: agrega Matrícula y Curso.
- `Libro`: contiene Título, Autor, ISBN, Categoría, EjemplaresTotales y EjemplaresDisponibles. Incluye sobrecarga del método `EstaDisponible()` para uno o varios ejemplares.
- `Prestamo`: relaciona un estudiante con un libro, guarda las fechas de préstamo y vencimiento y su estado.
- `Devolucion`: registra la fecha de devolución, los días de retraso y la mora calculada.

## Relaciones

- Un estudiante puede tener muchos préstamos.
- Un libro puede aparecer en muchos préstamos a lo largo del tiempo.
- Cada préstamo puede tener cero o una devolución.

## Arquitectura

`Blazor WebAssembly (cliente) → API REST (ASP.NET Core) → Aplicación → Repositorio / Infraestructura → SQL Server`.

La interfaz Blazor y la API se ejecutan como aplicaciones separadas y se comunican mediante HTTP. La capa de aplicación contiene reglas de negocio; la infraestructura implementa el acceso a datos con Entity Framework Core.

## Diagrama de clases (Mermaid)

```mermaid
classDiagram
    class Persona {
      <<abstract>>
      +int Id
      +string Nombre
      +string Apellido
      +ObtenerTipo() string
    }
    class Estudiante {
      +string Matricula
      +string Curso
      +ObtenerTipo() string
    }
    class Libro {
      +string Titulo
      +string Autor
      +string ISBN
      +int EjemplaresTotales
      +int EjemplaresDisponibles
      +EstaDisponible() bool
    }
    class Prestamo {
      +DateTime FechaPrestamo
      +DateTime FechaVencimiento
      +string Estado
      +EstaVencido(fecha) bool
    }
    class Devolucion {
      +DateTime FechaDevolucion
      +int DiasRetraso
      +decimal Mora
    }
    Persona <|-- Estudiante
    Estudiante "1" --> "0..*" Prestamo
    Libro "1" --> "0..*" Prestamo
    Prestamo "1" --> "0..1" Devolucion
```
