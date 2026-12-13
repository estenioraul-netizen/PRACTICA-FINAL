# Documento de requerimientos

**Estudiante:** Raúl Estenio Medina Matos  
**Proyecto:** Sistema de Control de Préstamos de Libros Escolares

## 1. Descripción

Aplicación para gestionar libros, estudiantes, préstamos y devoluciones de una biblioteca escolar. El sistema permite consultar la disponibilidad de ejemplares, registrar fechas de préstamo y vencimiento, registrar las devoluciones y calcular una mora cuando el libro se entrega después de la fecha límite.

## 2. Objetivo general

Facilitar el control de los libros escolares prestados a los estudiantes, manteniendo actualizada la disponibilidad y el historial de movimientos.

## 3. Usuarios

- Bibliotecario o encargado: registra libros, estudiantes, préstamos y devoluciones.

## 4. Requerimientos funcionales

- RF01: registrar, consultar, modificar y eliminar libros (no se elimina un libro con historial de préstamos).
- RF02: registrar, consultar, modificar y eliminar estudiantes (no se elimina un estudiante con historial de préstamos).
- RF03: consultar la cantidad total y disponible de cada libro.
- RF04: registrar un préstamo a un estudiante cuando haya ejemplares disponibles.
- RF05: calcular la fecha de vencimiento según la duración indicada.
- RF06: registrar la devolución de un préstamo activo.
- RF07: calcular días de retraso y mora. La tarifa inicial del prototipo es RD$25 por día.
- RF08: consultar el historial de préstamos, su estado y las devoluciones.

## 5. Requerimientos no funcionales

- RNF01: la aplicación tendrá interfaz web desarrollada con Blazor.
- RNF02: el backend expondrá una API REST independiente.
- RNF03: los datos se almacenarán en SQL Server.
- RNF04: el código estará separado en capas de dominio, aplicación, infraestructura, API y cliente.

## 6. Reglas del negocio

- Solo se puede prestar un libro que tenga al menos un ejemplar disponible.
- Al registrar un préstamo, la disponibilidad disminuye en una unidad.
- El préstamo inicial tiene una duración predeterminada de siete días, configurable al registrar.
- Al registrar una devolución, la disponibilidad aumenta en una unidad.
- La mora se calcula a RD$25 por cada día posterior a la fecha de vencimiento. Esta tarifa es un valor académico de ejemplo y puede ajustarse a las reglas de la biblioteca.
- Un préstamo no puede devolverse dos veces.

## 7. Tecnologías

C# / .NET 10, ASP.NET Core Web API, Blazor WebAssembly, Entity Framework Core 10 y SQL Server LocalDB.

## 8. Fuera del alcance inicial

Autenticación de usuarios, notificaciones por correo, pagos de mora y reportes PDF. Pueden agregarse como mejoras futuras.
