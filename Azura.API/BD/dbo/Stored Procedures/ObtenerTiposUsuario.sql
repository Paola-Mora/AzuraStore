CREATE PROCEDURE ObtenerTiposUsuario
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        id,
        tipoUsuario
    FROM dbo.tipoUsuario;
END