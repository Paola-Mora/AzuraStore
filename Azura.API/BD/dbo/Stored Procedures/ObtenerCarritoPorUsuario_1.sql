CREATE PROCEDURE [dbo].[ObtenerCarritoPorUsuario]
    @idUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        c.id,
        c.idUsuario,
        c.idProducto,
        c.cantidad,
        tp.tipoProducto,                -- 👈 AGREGADO
        p.descripcion,                  -- 👈 nombre correcto
        p.precio AS precioUnitario,     -- 👈 alias correcto
        (p.precio * c.cantidad) AS subtotal
    FROM Carrito c
    LEFT JOIN usuarios u ON c.idUsuario = u.id
    LEFT JOIN Producto p ON c.idProducto = p.id
    LEFT JOIN tipoProducto tp ON p.idTipoProducto = tp.id  -- 👈 JOIN CLAVE
    WHERE c.idUsuario = @idUsuario
    ORDER BY c.fechaAgregado DESC;
END