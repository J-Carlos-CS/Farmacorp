CREATE TABLE [dbo].[ExpProductos]
(
	IdProducto INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(250) NOT NULL,
    Precio DECIMAL(18,4) NULL,
    Activo BIT NOT NULL DEFAULT(1),
    FechaVencimiento DATE NULL,
    Observaciones NVARCHAR(1000) NULL,
    IdTipoProducto INT NULL,
    CONSTRAINT FK_ExpProductos_Tipo FOREIGN KEY (IdTipoProducto) REFERENCES TiposProducto(IdTipoProducto)
)
