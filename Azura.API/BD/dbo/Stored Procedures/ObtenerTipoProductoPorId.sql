
-- ==========================================
-- OBTENER TIPO PRODUCTO POR ID
-- ==========================================
CREATE PROCEDURE [dbo].[ObtenerTipoProductoPorId]
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT id, tipoProducto
    FROM [dbo].[tipoProducto]
    WHERE id = @id
END