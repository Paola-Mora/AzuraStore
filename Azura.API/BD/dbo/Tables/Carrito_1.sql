CREATE TABLE [dbo].[Carrito] (
    [id]            INT      IDENTITY (1, 1) NOT NULL,
    [idUsuario]     INT      NOT NULL,
    [idProducto]    INT      NOT NULL,
    [cantidad]      INT      DEFAULT ((1)) NOT NULL,
    [fechaAgregado] DATETIME DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    FOREIGN KEY ([idProducto]) REFERENCES [dbo].[Producto] ([id]),
    FOREIGN KEY ([idUsuario]) REFERENCES [dbo].[usuarios] ([id]),
    UNIQUE NONCLUSTERED ([idUsuario] ASC, [idProducto] ASC)
);

