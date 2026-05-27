CREATE TABLE [dbo].[tipoUsuario] (
    [id]          INT          IDENTITY (1, 1) NOT NULL,
    [tipoUsuario] VARCHAR (30) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([tipoUsuario] ASC)
);

