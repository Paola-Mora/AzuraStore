CREATE PROCEDURE AgregarDetallePedido
    @idPedido INT,
    @idProducto INT,
    @cantidad INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @cantidad <= 0
    BEGIN
        RAISERROR('Cantidad inválida',16,1)
        RETURN
    END

    IF NOT EXISTS (SELECT 1 FROM Producto WHERE id = @idProducto AND idEstado = 1)
    BEGIN
        RAISERROR('Producto no existe o está inactivo',16,1)
        RETURN
    END

    DECLARE @precio DECIMAL(10,2)

    SELECT @precio = precio
    FROM Producto
    WHERE id = @idProducto

    INSERT INTO detallePedido (idPedido, idProducto, cantidad, precioUnitario, subtotal)
    VALUES (@idPedido, @idProducto, @cantidad, @precio, @precio * @cantidad)

    -- actualizar total del pedido
    UPDATE pedidos
    SET total = (
        SELECT SUM(subtotal)
        FROM detallePedido
        WHERE idPedido = @idPedido
    )
    WHERE id = @idPedido
END