
-- Eliminar un detalle del carrito
CREATE PROCEDURE EliminarDetallePedido
    @id INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @idPedido INT
    SELECT @idPedido = idPedido FROM detallePedido WHERE id = @id

    DELETE FROM detallePedido WHERE id = @id

    -- Actualizar total del pedido
    UPDATE pedidos
    SET total = ISNULL((
        SELECT SUM(subtotal) FROM detallePedido WHERE idPedido = @idPedido
    ), 0)
    WHERE id = @idPedido

    SELECT @id
END