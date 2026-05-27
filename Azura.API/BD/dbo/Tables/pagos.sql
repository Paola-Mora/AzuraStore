CREATE TABLE [dbo].[pagos] (
    [id]         INT             IDENTITY (1, 1) NOT NULL,
    [idPedido]   INT             NOT NULL,
    [fechaPago]  DATETIME        DEFAULT (getdate()) NOT NULL,
    [monto]      DECIMAL (10, 2) NOT NULL,
    [metodoPago] VARCHAR (30)    NOT NULL,
    [idEstado]   INT             NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    FOREIGN KEY ([idEstado]) REFERENCES [dbo].[estados] ([id]),
    FOREIGN KEY ([idPedido]) REFERENCES [dbo].[pedidos] ([id])
);

