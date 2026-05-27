-- ==========================================
-- AGREGAR TIPO PRODUCTO
-- ==========================================
CREATE PROCEDURE [dbo].[AgregarTipoProducto]
    @nombre VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO [dbo].[tipoProducto] (tipoProducto)
    VALUES (@nombre)
    
    SELECT CAST(SCOPE_IDENTITY() as int)
END