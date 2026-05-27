CREATE TABLE [dbo].[Producto] (
    [id]             INT             IDENTITY (1, 1) NOT NULL,
    [descripcion]    VARCHAR (255)   NOT NULL,
    [precio]         DECIMAL (10, 2) NOT NULL,
    [stock]          INT             DEFAULT ((0)) NOT NULL,
    [idTipoProducto] INT             NOT NULL,
    [idEstado]       INT             NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    FOREIGN KEY ([idEstado]) REFERENCES [dbo].[estados] ([id]),
    FOREIGN KEY ([idTipoProducto]) REFERENCES [dbo].[tipoProducto] ([id])
);

