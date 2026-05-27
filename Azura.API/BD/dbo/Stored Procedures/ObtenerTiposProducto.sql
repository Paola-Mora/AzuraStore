
-- ==========================================
-- OBTENER TODOS LOS TIPOS DE PRODUCTO
-- ==========================================
CREATE PROCEDURE [dbo].[ObtenerTiposProducto]
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT id, tipoProducto
    FROM [dbo].[tipoProducto]
    ORDER BY id
END