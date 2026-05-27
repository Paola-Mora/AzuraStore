CREATE PROCEDURE VaciarCarritoPorUsuario
    @idUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Carrito
    WHERE idUsuario = @idUsuario;
END