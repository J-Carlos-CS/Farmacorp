CREATE TABLE [dbo].[Productos]
(
	IdProducto INT PRIMARY KEY, -- será FK a ExpProductos.IdProducto (uso shared PK)
    Costo DECIMAL(18,4) NOT NULL,
    UniqueCodigo NVARCHAR(100) NOT NULL UNIQUE,
    Refrescar BIT NOT NULL DEFAULT(0),
    Stock INT NOT NULL DEFAULT(0),
    CONSTRAINT FK_Productos_ExpProductos FOREIGN KEY (IdProducto) REFERENCES ExpProductos(IdProducto)
)