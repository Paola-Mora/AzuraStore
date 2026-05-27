CREATE TABLE [dbo].[tipoProducto] (
    [id]           INT          IDENTITY (1, 1) NOT NULL,
    [tipoProducto] VARCHAR (30) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([tipoProducto] ASC)
);

