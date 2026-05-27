CREATE OR ALTER PROCEDURE [dbo].[sp_ObtenerPedidosPorUsuario]
    @idUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        p.id,
        p.fecha,
        p.total,
        p.idUsuario,
        p.idEstado,
        p.idEstado AS idEstadoPedido,

        u.nombre AS nombreUsuario,
        e.estado,
        e.estado AS estadoPedido

    FROM pedidos p
    LEFT JOIN usuarios u ON p.idUsuario = u.id
    LEFT JOIN estados e ON p.idEstado = e.id
    WHERE p.idUsuario = @idUsuario
    ORDER BY p.fecha DESC;
END
GO
