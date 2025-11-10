CREATE TABLE [dbo].[ProductosCategorias]
(
	IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
    FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    IdProducto INT NOT NULL,
    IdCategoria INT NOT NULL,
    CONSTRAINT FK_ProdCat_Producto FOREIGN KEY (IdProducto) REFERENCES ExpProductos(IdProducto),
    CONSTRAINT FK_ProdCat_Categoria FOREIGN KEY (IdCategoria) REFERENCES Categorias(IdCategoria),
    CONSTRAINT UQ_ProdCat UNIQUE (IdProducto, IdCategoria)
)