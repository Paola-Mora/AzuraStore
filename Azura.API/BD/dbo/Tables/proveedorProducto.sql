CREATE TABLE [dbo].[proveedorProducto] (
    [id]          INT IDENTITY (1, 1) NOT NULL,
    [idProveedor] INT NOT NULL,
    [idProducto]  INT NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    FOREIGN KEY ([idProducto]) REFERENCES [dbo].[Producto] ([id]),
    FOREIGN KEY ([idProveedor]) REFERENCES [dbo].[proveedores] ([id])
);

