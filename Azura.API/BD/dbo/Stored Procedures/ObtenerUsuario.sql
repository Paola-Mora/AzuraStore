CREATE PROCEDURE ObtenerUsuario
    @id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        usuarios.id,
        usuarios.nombre,
        usuarios.primerApellido,
        usuarios.segundoApellido,
        usuarios.telefono,
        usuarios.correo,
        usuarios.direccion,
        usuarios.idTipoUsuario,
        usuarios.idEstado,
        tipoUsuario.tipoUsuario AS tipoUsuario,
        estados.estado AS estado
    FROM usuarios
    INNER JOIN tipoUsuario 
        ON usuarios.idTipoUsuario = tipoUsuario.id
    INNER JOIN estados 
        ON usuarios.idEstado = estados.id
    WHERE (usuarios.id = @id)
END