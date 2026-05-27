CREATE OR ALTER PROCEDURE EliminarUsuario
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @EstadoActual INT;
    
    SELECT @EstadoActual = idEstado FROM dbo.usuarios WHERE id = @id;

    BEGIN TRANSACTION
        UPDATE dbo.usuarios
        SET idEstado = CASE WHEN @EstadoActual = 1 THEN 2 ELSE 1 END
        WHERE id = @id

        SELECT @id
    COMMIT TRANSACTION
END