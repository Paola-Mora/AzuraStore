USE [tienda_ropa]
GO

INSERT INTO [dbo].[estados] ([estado])
VALUES 
('Comprado'),
('Cancelado');
GO

USE [tienda_ropa]
GO

INSERT INTO [dbo].[tipoUsuario] ([tipoUsuario])
VALUES 
('cliente'),
('administrador');
GO


USE [tienda_ropa]
GO

INSERT INTO [dbo].[tipoProducto] ([tipoProducto])
VALUES 
('camisa'),
('pantalón'),
('zapatos'),
('accesorios');
GO

INSERT INTO [dbo].[EstadosPedidos] ([id], [nombre]) VALUES (1, 'Pendiente')
INSERT INTO [dbo].[EstadosPedidos] ([id], [nombre]) VALUES (2, 'Procesando')
INSERT INTO [dbo].[EstadosPedidos] ([id], [nombre]) VALUES (3, 'Enviado')
INSERT INTO [dbo].[EstadosPedidos] ([id], [nombre]) VALUES (4, 'Entregado')
INSERT INTO [dbo].[EstadosPedidos] ([id], [nombre]) VALUES (5, 'Cancelado')