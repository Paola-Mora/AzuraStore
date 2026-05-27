CREATE TABLE [dbo].[estados] (
    [id]     INT          IDENTITY (1, 1) NOT NULL,
    [estado] VARCHAR (20) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([estado] ASC)
);
