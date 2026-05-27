CREATE OR ALTER PROCEDURE ObtenerDetallePedido
    @idPedido INT
AS
BEGIN
    SELECT 
        dp.id,
        p.descripcion AS descripcionProducto,
        dp.cantidad,
        dp.precioUnitario,
        dp.subtotal,
        dp.idProducto
    FROM detallePedido dp
    INNER JOIN Producto p ON dp.idProducto = p.id
    WHERE dp.idPedido = @idPedido
END