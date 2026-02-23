/* 
   PROYECTO EDUCATIVO: LoginDB
   Este script crea la base de datos, las tablas y carga datos iniciales.
*/

-- 1. Crear la Base de Datos
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'LoginDB')
BEGIN
    CREATE DATABASE LoginDB;
END
GO

USE LoginDB;
GO

-- 2. Crear Tabla de Roles
IF OBJECT_ID('Roles', 'U') IS NULL
BEGIN
    CREATE TABLE Roles (
        RolId INT PRIMARY KEY IDENTITY(1,1),
        NombreRol VARCHAR(50) NOT NULL
    );
END
GO

-- 3. Crear Tabla de Usuarios
IF OBJECT_ID('Usuarios', 'U') IS NULL
BEGIN
    CREATE TABLE Usuarios (
        Id INT PRIMARY KEY IDENTITY(1,1),
        NombreUsuario VARCHAR(50) UNIQUE NOT NULL,
        Clave VARCHAR(100) NOT NULL, -- En un proyecto real, esto debe estar cifrado
        RolId INT NOT NULL,
        FOREIGN KEY (RolId) REFERENCES Roles(RolId)
    );
END
GO

-- 4. Insertar Datos Iniciales (Roles)
INSERT INTO Roles (NombreRol) VALUES ('Administrador');
INSERT INTO Roles (NombreRol) VALUES ('Usuario');
GO

-- 5. Insertar Datos Iniciales (Usuarios)
INSERT INTO Usuarios (NombreUsuario, Clave, RolId) VALUES ('admin', '1234', 1);
INSERT INTO Usuarios (NombreUsuario, Clave, RolId) VALUES ('juan', '4321', 2);
GO

-- 6. Vista para mostrar Usuarios con su Rol (JOIN)
IF OBJECT_ID('Vista_Usuarios_Roles', 'V') IS NOT NULL
    DROP VIEW Vista_Usuarios_Roles;
GO

CREATE VIEW Vista_Usuarios_Roles AS
SELECT 
    U.Id, 
    U.NombreUsuario, 
    U.Clave, 
    R.NombreRol 
FROM Usuarios U
INNER JOIN Roles R ON U.RolId = R.RolId;
GO

-- EXPLICACIÓN DE CONSULTAS BÁSICAS (Para probar en SQL Server Management Studio)
/*
-- SELECT: Listar todo
SELECT * FROM Roles;
SELECT * FROM Vista_Usuarios_Roles;

-- INSERT: Agregar nuevo usuario
INSERT INTO Usuarios (NombreUsuario, Clave, RolId) VALUES ('nuevo_user', 'pass123', 2);

-- UPDATE: Cambiar clave
UPDATE Usuarios SET Clave = 'nueva_pass' WHERE NombreUsuario = 'nuevo_user';

-- DELETE: Eliminar usuario
DELETE FROM Usuarios WHERE NombreUsuario = 'nuevo_user';
*/


USE LoginDB;
GO

-- Limpiar datos previos
DELETE FROM Usuarios;
DELETE FROM Roles;
GO

-- 1. Insertar los 4 Roles
SET IDENTITY_INSERT Roles ON;
INSERT INTO Roles (RolId, NombreRol) VALUES (1, 'Administrador');
INSERT INTO Roles (RolId, NombreRol) VALUES (2, 'Vendedor');
INSERT INTO Roles (RolId, NombreRol) VALUES (3, 'Almacen');
INSERT INTO Roles (RolId, NombreRol) VALUES (4, 'Supervisor');
SET IDENTITY_INSERT Roles OFF;
GO

-- 2. Insertar los 4 Usuarios específicos
INSERT INTO Usuarios (NombreUsuario, Clave, RolId) VALUES ('JUANCITO', '123456', 1); -- Admin
INSERT INTO Usuarios (NombreUsuario, Clave, RolId) VALUES ('DARIEL', '123456', 2);   -- Vendedor
INSERT INTO Usuarios (NombreUsuario, Clave, RolId) VALUES ('LORENA', '123456', 3);   -- Almacen
INSERT INTO Usuarios (NombreUsuario, Clave, RolId) VALUES ('DANIELA', '123456', 4);  -- Supervisor
GO

SELECT * FROM Vista_Usuarios_Roles;
