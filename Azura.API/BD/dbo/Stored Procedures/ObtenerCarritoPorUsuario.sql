CREATE PROCEDURE ObtenerCarritoPorUsuario
    @idUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        c.id,
        c.idUsuario,
        c.idProducto,
        c.cantidad,
        u.nombre AS nombreUsuario,
        p.descripcion AS nombreProducto,
        p.precio,
        (p.precio * c.cantidad) AS subtotal
    FROM Carrito c
    LEFT JOIN usuarios u ON c.idUsuario = u.id
    LEFT JOIN Producto p ON c.idProducto = p.id
    WHERE c.idUsuario = @idUsuario
    ORDER BY c.fechaAgregado DESC;
END