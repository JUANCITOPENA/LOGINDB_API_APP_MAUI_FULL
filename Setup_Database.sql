USE LoginDB;
GO

-- 1. Stored Procedure para Login Seguro
IF OBJECT_ID('sp_ValidarUsuario', 'P') IS NOT NULL DROP PROCEDURE sp_ValidarUsuario;
GO
CREATE PROCEDURE sp_ValidarUsuario
    @Usuario VARCHAR(50),
    @Clave VARCHAR(100)
AS
BEGIN
    SELECT U.NombreUsuario, R.NombreRol 
    FROM Usuarios U
    INNER JOIN Roles R ON U.RolId = R.RolId
    WHERE U.NombreUsuario = @Usuario AND U.Clave = @Clave;
END
GO

-- 2. Stored Procedure para Listar Usuarios
IF OBJECT_ID('sp_ListarUsuarios', 'P') IS NOT NULL DROP PROCEDURE sp_ListarUsuarios;
GO
CREATE PROCEDURE sp_ListarUsuarios
AS
BEGIN
    SELECT * FROM Vista_Usuarios_Roles;
END
GO
