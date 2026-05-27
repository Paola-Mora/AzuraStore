CREATE TABLE [dbo].[proveedores] (
    [id]            INT          IDENTITY (1, 1) NOT NULL,
    [idUsuario]     INT          NOT NULL,
    [nombreEmpresa] VARCHAR (50) NOT NULL,
    [contacto]      VARCHAR (50) NOT NULL,
    [idEstado]      INT          NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    FOREIGN KEY ([idEstado]) REFERENCES [dbo].[estados] ([id]),
    FOREIGN KEY ([idUsuario]) REFERENCES [dbo].[usuarios] ([id]),
    UNIQUE NONCLUSTERED ([idUsuario] ASC)
);

