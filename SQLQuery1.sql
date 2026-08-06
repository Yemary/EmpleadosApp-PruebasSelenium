-- ============================================================
-- EmpleadosApp
-- ============================================================

IF DB_ID('EmpleadosDB') IS NOT NULL
BEGIN
    ALTER DATABASE EmpleadosDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE EmpleadosDB;
END
GO

CREATE DATABASE EmpleadosDB;
GO

USE EmpleadosDB;
GO

-- Tabla de usuarios (para el login que Selenium probará)
CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    NombreUsuario NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL
);
GO

-- Tabla de empleados (vista CRUD que Selenium probará)
CREATE TABLE Empleados (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    Apellido NVARCHAR(50) NOT NULL,
    Cedula NVARCHAR(15) NOT NULL UNIQUE,
    Cargo NVARCHAR(50) NOT NULL,
    Salario DECIMAL(10,2) NOT NULL CHECK (Salario >= 0),
    FechaContratacion DATE NOT NULL,
    Activo BIT NOT NULL DEFAULT 1
);
GO

-- Usuario de prueba para el login (usuario: admin / clave: Admin123!)
-- El hash real lo genera la app automáticamente al arrancar (Program.cs);
-- esta fila solo reserva el registro.
INSERT INTO Usuarios (NombreUsuario, PasswordHash)
VALUES ('admin', 'PENDIENTE_SE_GENERA_AL_CORRER_LA_APP');
GO

-- Datos de ejemplo
INSERT INTO Empleados (Nombre, Apellido, Cedula, Cargo, Salario, FechaContratacion, Activo)
VALUES
('Juan', 'Perez', '001-1234567-8', 'Analista', 35000.00, '2023-01-15', 1),
('Maria', 'Gomez', '001-2345678-9', 'Contadora', 42000.00, '2022-06-10', 1),
('Luis', 'Rodriguez', '001-3456789-0', 'Supervisor', 50000.00, '2021-03-20', 1);
GO