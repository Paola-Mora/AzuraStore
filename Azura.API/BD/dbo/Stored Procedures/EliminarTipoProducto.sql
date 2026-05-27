
-- ==========================================
-- ELIMINAR TIPO PRODUCTO
-- ==========================================
CREATE PROCEDURE [dbo].[EliminarTipoProducto]
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM [dbo].[tipoProducto]
    WHERE id = @id
    
    SELECT @@ROWCOUNT
END