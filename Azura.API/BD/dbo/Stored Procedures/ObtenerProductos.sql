CREATE   PROCEDURE [dbo].[ObtenerProductos]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        p.id,
        p.descripcion,
        p.precio,
        p.stock,
        p.idTipoProducto,
        p.idEstado,
        tp.tipoProducto AS tipoProducto,
        e.estado AS estado
    FROM 
        dbo.Producto p
    LEFT JOIN dbo.TipoProducto tp ON p.idTipoProducto = tp.id
    LEFT JOIN dbo.estados e ON p.idEstado = e.id
    WHERE 
        p.idEstado = 1; -- 1 corresponde a "Activo"
END;