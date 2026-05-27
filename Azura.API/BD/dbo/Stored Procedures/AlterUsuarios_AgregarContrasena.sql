-- Script para agregar la columna contrasena a la tabla usuarios
-- Ejecutar con sqlcmd o en SSMS contra la base de datos 'tienda_ropa'

USE tienda_ropa;
GO

IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[usuarios]') 
    AND name = 'contrasena'
)
BEGIN
    ALTER TABLE [dbo].[usuarios]
    ADD [contrasena] VARCHAR(256) NULL;
    
    PRINT 'Columna contrasena agregada correctamente.';
END
ELSE
BEGIN
    PRINT 'La columna contrasena ya existe.';
END
GO
