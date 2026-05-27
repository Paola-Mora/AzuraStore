
-- ==========================================
-- EDITAR TIPO PRODUCTO
-- ==========================================
CREATE PROCEDURE [dbo].[EditarTipoProducto]
    @id INT,
    @nombre VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE [dbo].[tipoProducto]
    SET tipoProducto = @nombre
    WHERE id = @id
    
    SELECT @@ROWCOUNT
END