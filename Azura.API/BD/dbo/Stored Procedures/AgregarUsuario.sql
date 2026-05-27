CREATE OR ALTER PROCEDURE AgregarUsuario
    @nombre VARCHAR(20),
    @primerApellido VARCHAR(20),
    @segundoApellido VARCHAR(20),
    @telefono VARCHAR(15),
    @correo VARCHAR(40),
    @direccion VARCHAR(MAX),
    @idTipoUsuario INT,
    @idEstado INT,
    @idUsuarioSeguridad UNIQUEIDENTIFIER,
    @contrasena VARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRANSACTION

        INSERT INTO [dbo].[usuarios]
        (
            nombre,
            primerApellido,
            segundoApellido,
            telefono,
            correo,
            direccion,
            idTipoUsuario,
            idEstado,
            idUsuarioSeguridad,
            contrasena
        )
        VALUES
        (
            @nombre,
            @primerApellido,
            @segundoApellido,
            @telefono,
            @correo,
            @direccion,
            @idTipoUsuario,
            @idEstado,
            @idUsuarioSeguridad,
            @contrasena
        )
        SELECT CAST(SCOPE_IDENTITY() AS INT);

    COMMIT TRANSACTION
END