
-- 3. Procedimiento para Agregar un Producto
CREATE   PROCEDURE dbo.AgregarProducto
    @Descripcion VARCHAR(255),
    @Precio DECIMAL(18, 2),
    @Stock INT = 0,
    @IdTipoProducto INT,
    @IdEstado INT = 1 -- Estado es FK, el valor por defecto es 1 (Activo)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Producto (descripcion, precio, stock, idTipoProducto, idEstado)
    VALUES (@Descripcion, @Precio, @Stock, @IdTipoProducto, @IdEstado);

    -- Devuelve el Id del registro recién insertado
    SELECT SCOPE_IDENTITY() AS NuevoId;
END;