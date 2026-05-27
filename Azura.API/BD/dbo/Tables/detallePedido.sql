CREATE TABLE [dbo].[detallePedido] (
    [id]             INT             IDENTITY (1, 1) NOT NULL,
    [idPedido]       INT             NOT NULL,
    [idProducto]     INT             NOT NULL,
    [cantidad]       INT             NOT NULL,
    [precioUnitario] DECIMAL (10, 2) NOT NULL,
    [subtotal]       DECIMAL (10, 2) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    FOREIGN KEY ([idPedido]) REFERENCES [dbo].[pedidos] ([id]),
    FOREIGN KEY ([idProducto]) REFERENCES [dbo].[Producto] ([id])
);

