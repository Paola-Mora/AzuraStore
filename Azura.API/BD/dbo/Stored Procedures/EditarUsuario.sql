CREATE PROCEDURE EditarUsuario
    @id INT,
    @nombre VARCHAR(20),
    @primerApellido VARCHAR(20),
    @segundoApellido VARCHAR(20),
    @telefono VARCHAR(15),
    @correo VARCHAR(40),
    @direccion VARCHAR(MAX),
    @idTipoUsuario INT,
    @idEstado INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRANSACTION

        UPDATE [dbo].[usuarios]
        SET 
            [nombre] = @nombre,
            [primerApellido] = @primerApellido,
            [segundoApellido] = @segundoApellido,
            [telefono] = @telefono,
            [correo] = @correo,
            [direccion] = @direccion,
            [idTipoUsuario] = @idTipoUsuario,
            [idEstado] = @idEstado
        WHERE [id] = @id

        SELECT @id

    COMMIT TRANSACTION
END