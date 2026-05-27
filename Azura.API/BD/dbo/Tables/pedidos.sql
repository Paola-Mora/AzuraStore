CREATE TABLE [dbo].[pedidos] (
    [id]        INT             IDENTITY (1, 1) NOT NULL,
    [fecha]     DATETIME        DEFAULT (getdate()) NOT NULL,
    [idUsuario] INT             NOT NULL,
    [total]     DECIMAL (10, 2) DEFAULT ((0)) NOT NULL,
    [idEstado]  INT             NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    FOREIGN KEY ([idEstado]) REFERENCES [dbo].[estados] ([id]),
    FOREIGN KEY ([idUsuario]) REFERENCES [dbo].[usuarios] ([id])
);

