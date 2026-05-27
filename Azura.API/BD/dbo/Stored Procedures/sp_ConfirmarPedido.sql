CREATE PROCEDURE sp_ConfirmarPedido
    @idPedido INT,
    @idEstadoConfirmado INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (
            SELECT 1
            FROM pedidos
            WHERE id = @idPedido
              AND idEstado = 1
        )
        BEGIN
            RAISERROR('El pedido no existe o no está en estado carrito.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        IF NOT EXISTS (
            SELECT 1
            FROM detallePedido
            WHERE idPedido = @idPedido
        )
        BEGIN
            RAISERROR('El pedido no tiene productos.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        IF EXISTS (
            SELECT 1
            FROM detallePedido dp
            INNER JOIN Producto p ON p.id = dp.idProducto
            WHERE dp.idPedido = @idPedido
              AND (p.idEstado <> 1 OR p.stock < dp.cantidad)
        )
        BEGIN
            RAISERROR('Uno o más productos están inactivos o no tienen stock suficiente.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        UPDATE p
        SET p.stock = p.stock - dp.cantidad
        FROM Producto p
        INNER JOIN detallePedido dp ON dp.idProducto = p.id
        WHERE dp.idPedido = @idPedido;
        UPDATE p
        SET p.idEstado = 2
        FROM Producto p
        INNER JOIN detallePedido dp ON dp.idProducto = p.id
        WHERE dp.idPedido = @idPedido
          AND p.stock <= 0;
        UPDATE pedidos
        SET total = ISNULL((
                SELECT SUM(precioUnitario * cantidad)
                FROM detallePedido
                WHERE idPedido = @idPedido
            ), 0),
            idEstado = @idEstadoConfirmado
        WHERE id = @idPedido;

        COMMIT TRANSACTION;

        SELECT @idPedido AS idPedido;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO