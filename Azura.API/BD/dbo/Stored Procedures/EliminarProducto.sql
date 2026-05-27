
-- 5. Procedimiento para Eliminar un Producto (Desactivación lógica)
CREATE   PROCEDURE dbo.EliminarProducto
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Cambiamos el estado a 2 para indicar que está "Inactivo"
    UPDATE dbo.Producto
    SET 
        idEstado = 2
    WHERE 
        id = @Id;
END;