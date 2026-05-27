-- =====================================================
-- STORED PROCEDURES PARA TABLA tipoProducto (EXISTENTE)
-- =====================================================
-- Estructura existente de la tabla:
-- id INT PRIMARY KEY IDENTITY(1,1) - Auto incrementable
-- tipoProducto VARCHAR(n) - Nombre del tipo de producto

-- 1. SP PARA OBTENER TODOS LOS TIPOS DE PRODUCTO
CREATE OR ALTER PROCEDURE ObtenerTipoProductos
AS
BEGIN
    SELECT id, tipoProducto
    FROM tipoProducto
    ORDER BY tipoProducto
END
GO

-- 2. SP PARA OBTENER TIPO DE PRODUCTO POR ID
CREATE OR ALTER PROCEDURE ObtenerTipoProductoPorId
    @id INT
AS
BEGIN
    SELECT id, tipoProducto
    FROM tipoProducto
    WHERE id = @id
END
GO

-- 3. SP PARA AGREGAR TIPO DE PRODUCTO
CREATE OR ALTER PROCEDURE AgregarTipoProducto
    @nombre NVARCHAR(MAX)
AS
BEGIN
    BEGIN TRY
        -- Validar que el nombre no sea nulo o vacío
        IF @nombre IS NULL OR LTRIM(RTRIM(@nombre)) = ''
        BEGIN
            THROW 50000, 'El nombre del tipo de producto es requerido', 1
        END
        
        -- Validar que no exista un tipo de producto con el mismo nombre (case-insensitive)
        IF EXISTS (SELECT 1 FROM tipoProducto WHERE LOWER(tipoProducto) = LOWER(@nombre))
        BEGIN
            THROW 50000, 'El tipo de producto ya existe', 1
        END
        
        -- Insertar el nuevo tipo de producto
        INSERT INTO tipoProducto (tipoProducto)
        VALUES (@nombre)
        
        -- Retornar el ID del nuevo registro
        SELECT SCOPE_IDENTITY() AS id
    END TRY
    BEGIN CATCH
        THROW
    END CATCH
END
GO

-- 4. SP PARA EDITAR TIPO DE PRODUCTO
CREATE OR ALTER PROCEDURE EditarTipoProducto
    @id INT,
    @nombre NVARCHAR(MAX)
AS
BEGIN
    BEGIN TRY
        -- Validar que el registro existe
        IF NOT EXISTS (SELECT 1 FROM tipoProducto WHERE id = @id)
        BEGIN
            THROW 50001, 'El tipo de producto no existe', 1
        END
        
        -- Validar que el nombre no sea nulo o vacío
        IF @nombre IS NULL OR LTRIM(RTRIM(@nombre)) = ''
        BEGIN
            THROW 50000, 'El nombre del tipo de producto es requerido', 1
        END
        
        -- Validar que no exista otro tipo de producto con el mismo nombre
        IF EXISTS (SELECT 1 FROM tipoProducto WHERE LOWER(tipoProducto) = LOWER(@nombre) AND id != @id)
        BEGIN
            THROW 50000, 'El tipo de producto ya existe con ese nombre', 1
        END
        
        -- Actualizar el tipo de producto
        UPDATE tipoProducto
        SET tipoProducto = @nombre
        WHERE id = @id
        
        SELECT @@ROWCOUNT AS rowsAffected
    END TRY
    BEGIN CATCH
        THROW
    END CATCH
END
GO

-- 5. SP PARA ELIMINAR TIPO DE PRODUCTO
CREATE OR ALTER PROCEDURE EliminarTipoProducto
    @id INT
AS
BEGIN
    BEGIN TRY
        -- Validar que el registro existe
        IF NOT EXISTS (SELECT 1 FROM tipoProducto WHERE id = @id)
        BEGIN
            THROW 50001, 'El tipo de producto no existe', 1
        END
        
        -- Eliminar el tipo de producto
        DELETE FROM tipoProducto
        WHERE id = @id
        
        SELECT @@ROWCOUNT AS rowsAffected
    END TRY
    BEGIN CATCH
        THROW
    END CATCH
END
GO

-- =====================================================
-- EJEMPLOS DE USO DE LOS STORED PROCEDURES
-- =====================================================

-- Obtener todos los tipos de producto
-- EXEC ObtenerTipoProductos

-- Obtener un tipo de producto específico
-- EXEC ObtenerTipoProductoPorId @id = 1

-- Agregar un nuevo tipo de producto
-- EXEC AgregarTipoProducto @nombre = 'Camiseta'

-- Editar un tipo de producto
-- EXEC EditarTipoProducto @id = 1, @nombre = 'Camiseta Premium'

-- Eliminar un tipo de producto
-- EXEC EliminarTipoProducto @id = 1
