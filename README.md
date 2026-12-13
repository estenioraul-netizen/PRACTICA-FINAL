# Sistema de Control de Préstamos de Libros Escolares

**Estudiante:** Raúl Estenio Medina Matos

Proyecto académico de gestión de libros, estudiantes, préstamos y devoluciones.

## La forma más sencilla de ejecutarlo

1. Extrae el ZIP completo en una carpeta de Windows.
2. Asegúrate de tener Visual Studio Community con la carga de trabajo **Desarrollo de ASP.NET y web**, .NET 10 SDK y **SQL Server Express LocalDB**.
3. Haz doble clic en `INICIAR.bat`.
4. El archivo inicia primero la API, espera a que responda, inicia Blazor y abre el navegador en `http://localhost:5280`.
5. No cierres las dos ventanas de consola mientras uses el sistema.

El primer inicio puede tardar porque .NET restaura los paquetes NuGet y crea la base de datos. La API usa SQL Server LocalDB y crea automáticamente `BibliotecaEscolarDB` al iniciarse. También agrega algunos datos de demostración si la base de datos está vacía.

Si aparece un error de .NET 10 o LocalDB, abre **Visual Studio Installer > Modificar** y agrega los componentes indicados. El proyecto no puede instalar componentes de Windows por sí solo.

## Abrir el código

- Doble clic en `ABRIR_EN_VISUAL_STUDIO.bat`, o
- Abre `SistemaControlPrestamos.sln` desde Visual Studio Community.

## Arquitectura

```text
Blazor WebAssembly (cliente)
          |
          | HTTP / API REST
          v
ASP.NET Core Web API
          |
          v
Application (reglas de negocio y DTO)
          |
          v
Infrastructure (Entity Framework Core / Repository)
          |
          v
SQL Server LocalDB

Domain: entidades y conceptos de POO
```

## Estructura

```text
src/
  SistemaControlPrestamos.Domain/         Entidades y reglas básicas de POO
  SistemaControlPrestamos.Application/    DTO, interfaces y lógica de negocio
  SistemaControlPrestamos.Infrastructure/ Entity Framework Core y repositorio
  SistemaControlPrestamos.Api/            API REST
  SistemaControlPrestamos.Client/         Interfaz Blazor WebAssembly
```

## Funcionalidades

- Crear, consultar, editar y eliminar libros.
- Crear, consultar, editar y eliminar estudiantes.
- Registrar préstamos y disminuir disponibilidad.
- Registrar devoluciones y restaurar disponibilidad.
- Calcular días de retraso y mora de ejemplo de RD$25 por día.
- Consultar el resumen y el historial de préstamos.
- Evitar eliminar libros o estudiantes con historial de préstamos.

## Conceptos de POO

- Clases normales: `Libro`, `Estudiante`, `Prestamo`, `Devolucion`.
- Clase abstracta: `Persona`.
- Herencia y polimorfismo: `Estudiante` hereda de `Persona` e implementa `ObtenerTipo()`.
- Constructores: disponibles en las entidades.
- Sobrecarga: `Libro.EstaDisponible()` y `Libro.EstaDisponible(int cantidadSolicitada)`.
- Encapsulamiento y reglas de negocio: validaciones en las clases y en `BibliotecaService`.

## Direcciones locales

- Cliente Blazor: `http://localhost:5280`
- API: `http://localhost:5260`
- Estado de API: `http://localhost:5260/`

## Notas

Esta versión es una base académica avanzada. Fue preparada para ejecutarse localmente, pero necesita que Visual Studio/.NET 10 y SQL Server LocalDB estén instalados en la computadora. No se puede garantizar la ejecución en una computadora ajena sin probarla allí. La tarifa de mora RD$25/día es un valor de demostración que debe confirmarse con el profesor o la biblioteca.
