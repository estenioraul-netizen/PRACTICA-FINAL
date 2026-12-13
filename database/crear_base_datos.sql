-- Ejecuta este script en SQL Server Management Studio si deseas crear primero la base de datos vacía.
-- Al iniciar la API, Entity Framework Core creará las tablas automáticamente dentro de ella.
IF DB_ID(N'BibliotecaEscolarDB') IS NULL
BEGIN
    CREATE DATABASE BibliotecaEscolarDB;
END;
GO
