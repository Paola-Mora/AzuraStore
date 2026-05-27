CREATE PROCEDURE sp_ActualizarPedido
    @id INT,
    @idUsuario INT,
    @idEstado INT
AS
BEGIN
    UPDATE pedidos
    SET 
        idUsuario = @idUsuario,
        idEstado = @idEstado
    WHERE id = @id
END