
-- Editar cantidad de un detalle
CREATE PROCEDURE EditarDetallePedido
    @id INT,
    @cantidad INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @precio DECIMAL(10,2)
    SELECT @precio = precioUnitario FROM detallePedido WHERE id = @id

    UPDATE detallePedido
    SET cantidad = @cantidad,
        subtotal = @precio * @cantidad
    WHERE id = @id

    -- Actualizar total del pedido
    UPDATE pedidos
    SET total = (
        SELECT SUM(subtotal) FROM detallePedido WHERE idPedido = (
            SELECT idPedido FROM detallePedido WHERE id = @id
        )
    )
    WHERE id = (SELECT idPedido FROM detallePedido WHERE id = @id)

    SELECT @id
END