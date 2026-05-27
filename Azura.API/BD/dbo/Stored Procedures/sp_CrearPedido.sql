CREATE PROCEDURE sp_CrearPedido
    @idUsuario INT,
    @idEstado INT
AS
BEGIN
    DECLARE @total DECIMAL(10,2)
    
    SELECT @total = SUM(p.precio * c.cantidad)
    FROM Carrito c
    JOIN Producto p ON c.idProducto = p.id
    WHERE c.idUsuario = @idUsuario

    INSERT INTO pedidos (idUsuario, total, idEstado)
    VALUES (@idUsuario, @total, @idEstado)
    
    SELECT SCOPE_IDENTITY()
END
GO