CREATE PROCEDURE [dbo].[ConfirmarCompraYCrearPedido]
    @idUsuario INT,
    @idEstado INT
AS
BEGIN
    SET NOCOUNT ON
    
    BEGIN TRANSACTION

    BEGIN TRY
        -- Validar que el usuario existe
        IF NOT EXISTS (SELECT 1 FROM usuarios WHERE id = @idUsuario)
        BEGIN
            RAISERROR('El usuario no existe', 16, 1)
            RETURN
        END

        -- Validar que el carrito tiene productos
        IF NOT EXISTS (SELECT 1 FROM Carrito WHERE idUsuario = @idUsuario)
        BEGIN
            RAISERROR('El carrito está vacío', 16, 1)
            RETURN
        END

        -- Validar que hay suficiente stock para todos los productos
        IF EXISTS (
            SELECT 1 
            FROM Carrito c
            INNER JOIN Producto p ON c.idProducto = p.id
            WHERE c.idUsuario = @idUsuario AND c.cantidad > p.stock
        )
        BEGIN
            RAISERROR('Stock insuficiente para uno o más productos', 16, 1)
            RETURN
        END

        -- Calcular el total del pedido
        DECLARE @total DECIMAL(10, 2)
        SELECT @total = SUM(p.precio * c.cantidad)
        FROM Carrito c
        INNER JOIN Producto p ON c.idProducto = p.id
        WHERE c.idUsuario = @idUsuario

        -- Crear el pedido
        INSERT INTO pedidos (idUsuario, fecha, total, idEstado)
        VALUES (@idUsuario, GETDATE(), @total, @idEstado)

        DECLARE @idPedido INT
        SET @idPedido = SCOPE_IDENTITY()

        -- Copiar productos del carrito a detallePedido
        INSERT INTO detallePedido (idPedido, idProducto, cantidad, precioUnitario, subtotal)
        SELECT @idPedido, c.idProducto, c.cantidad, p.precio, (p.precio * c.cantidad)
        FROM Carrito c
        INNER JOIN Producto p ON c.idProducto = p.id
        WHERE c.idUsuario = @idUsuario

        -- Actualizar stock de los productos
        UPDATE Producto
        SET stock = stock - c.cantidad
        FROM Producto p
        INNER JOIN Carrito c ON p.id = c.idProducto
        WHERE c.idUsuario = @idUsuario

        -- Vaciar el carrito del usuario
        DELETE FROM Carrito
        WHERE idUsuario = @idUsuario

        -- Retornar los datos del pedido creado
        SELECT 
            @idPedido AS idPedido,
            @total AS total,
            @idEstado AS idEstado

        COMMIT TRANSACTION

    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE()
        RAISERROR(@ErrorMessage, 16, 1)
    END CATCH
END