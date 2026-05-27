
CREATE PROCEDURE EditarCarrito
    @id INT,
    @cantidad INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @cantidad <= 0
    BEGIN
        RAISERROR('Cantidad invalida',16,1)
        RETURN
    END

    IF NOT EXISTS (SELECT 1 FROM Carrito WHERE id = @id)
    BEGIN
        RAISERROR('Producto no existe en carrito',16,1)
        RETURN
    END

    UPDATE Carrito
    SET cantidad = @cantidad
    WHERE id = @id

    SELECT @@ROWCOUNT
END