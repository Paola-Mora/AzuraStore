
CREATE PROCEDURE EliminarDelCarrito
    @id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Carrito WHERE id = @id)
    BEGIN
        RAISERROR('Producto no existe en carrito',16,1)
        RETURN
    END

    DELETE FROM Carrito
    WHERE id = @id

    SELECT @@ROWCOUNT
END