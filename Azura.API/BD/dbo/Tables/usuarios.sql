CREATE TABLE [dbo].[usuarios] (
    [id]                 INT              IDENTITY (1, 1) NOT NULL,
    [nombre]             VARCHAR (20)     NOT NULL,
    [primerApellido]     VARCHAR (20)     NOT NULL,
    [segundoApellido]    VARCHAR (20)     NOT NULL,
    [telefono]           VARCHAR (15)     NOT NULL,
    [correo]             VARCHAR (40)     NOT NULL,
    [direccion]          VARCHAR (MAX)    NOT NULL,
    [idTipoUsuario]      INT              NOT NULL,
    [idEstado]           INT              NOT NULL,
    [idUsuarioSeguridad] UNIQUEIDENTIFIER NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    FOREIGN KEY ([idEstado]) REFERENCES [dbo].[estados] ([id]),
    FOREIGN KEY ([idTipoUsuario]) REFERENCES [dbo].[tipoUsuario] ([id]),
    UNIQUE NONCLUSTERED ([correo] ASC)
);

