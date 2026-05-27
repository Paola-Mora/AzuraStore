

-- 4. Procedimiento para Editar un Producto
CREATE   PROCEDURE dbo.EditarProducto
    @Id INT,
    @Descripcion VARCHAR(255),
    @Precio DECIMAL(18, 2),
    @Stock INT,
    @IdTipoProducto INT,
    @IdEstado INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Producto
    SET 
        descripcion = @Descripcion,
        precio = @Precio,
        stock = @Stock,
        idTipoProducto = @IdTipoProducto,
        idEstado = @IdEstado
    WHERE 
        id = @Id;
END;