
CREATE PROCEDURE [dbo].[AgregarAlCarrito]
    @idUsuario INT,
    @idProducto INT,
    @cantidad INT
AS
BEGIN
    SET NOCOUNT ON

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM usuarios WHERE id = @idUsuario)
        BEGIN
            RAISERROR('El usuario no existe', 16, 1)
            RETURN
        END

        IF NOT EXISTS (SELECT 1 FROM Producto WHERE id = @idProducto)
        BEGIN
            RAISERROR('El producto no existe', 16, 1)
            RETURN
        END

        DECLARE @stockDisponible INT
        SELECT @stockDisponible = stock FROM Producto WHERE id = @idProducto

        IF @stockDisponible < @cantidad
        BEGIN
            RAISERROR('Stock insuficiente para este producto', 16, 1)
            RETURN
        END

        IF EXISTS (SELECT 1 FROM Carrito WHERE idUsuario = @idUsuario AND idProducto = @idProducto)
        BEGIN
            UPDATE Carrito 
            SET cantidad = cantidad + @cantidad 
            WHERE idUsuario = @idUsuario AND idProducto = @idProducto
        END
        ELSE
        BEGIN
            INSERT INTO Carrito (idUsuario, idProducto, cantidad)
            VALUES (@idUsuario, @idProducto, @cantidad)
        END

        SELECT @@IDENTITY AS id

    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE()
        RAISERROR(@ErrorMessage, 16, 1)
    END CATCH
END