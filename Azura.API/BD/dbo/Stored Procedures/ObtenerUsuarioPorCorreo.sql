CREATE PROCEDURE [dbo].[ObtenerUsuarioPorCorreo] @correo VARCHAR(40) AS BEGIN
SET NOCOUNT ON;
SELECT u.id,
    u.nombre,
    u.primerApellido,
    u.segundoApellido,
    u.telefono,
    u.correo,
    u.direccion,
    u.idTipoUsuario,
    u.idEstado,
    tu.tipoUsuario,
    e.estado,
    u.contrasena
FROM usuarios u
    INNER JOIN tipoUsuario tu ON tu.id = u.idTipoUsuario
    INNER JOIN estados e ON e.id = u.idEstado
WHERE u.correo = @correo;
END