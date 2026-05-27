

CREATE PROCEDURE [dbo].[sp_ObtenerPedidoPorId]
    @id INT
AS
BEGIN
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
    WHERE p.id = @id
END