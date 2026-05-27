CREATE OR ALTER PROCEDURE dbo.CancelarPedido
    @idPedido INT,
    @idUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        -- Validar que el pedido exista y pertenezca al usuario
        IF NOT EXISTS (SELECT 1 FROM pedidos WHERE id = @idPedido AND idUsuario = @idUsuario)
        BEGIN
            RAISERROR('El pedido no existe o no pertenece al usuario.', 16, 1);
            RETURN;
        END

        -- Validar que el pedido no esté ya cancelado ni completado (asumiendo 2 = Cancelado)
        DECLARE @idEstadoActual INT;
        SELECT @idEstadoActual = idEstado FROM pedidos WHERE id = @idPedido;

        IF @idEstadoActual = 2
        BEGIN
            RAISERROR('El pedido ya se encuentra cancelado.', 16, 1);
            RETURN;
        END

        -- Devolver el stock de los productos del pedido
        UPDATE Producto
        SET stock = stock + dp.cantidad
        FROM Producto p
        INNER JOIN detallePedido dp ON p.id = dp.idProducto
        WHERE dp.idPedido = @idPedido;

        -- Actualizar el estado del pedido a 2 (Cancelado en tabla estados)
        UPDATE pedidos
        SET idEstado = 2
        WHERE id = @idPedido;

        -- Retornar exito (filas afectadas)
        SELECT 1 AS Exito;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END
