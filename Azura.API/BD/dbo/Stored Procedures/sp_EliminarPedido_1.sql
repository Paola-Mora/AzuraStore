CREATE PROCEDURE sp_EliminarPedido
    @id INT
AS
BEGIN
    DELETE FROM pedidos
    WHERE id = @id
END