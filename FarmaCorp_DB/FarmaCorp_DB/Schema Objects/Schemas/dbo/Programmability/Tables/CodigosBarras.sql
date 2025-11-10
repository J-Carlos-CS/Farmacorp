CREATE TABLE [dbo].[CodigosBarras]
(
    IdCodigoBarra INT IDENTITY(1,1) PRIMARY KEY,
    UniqueCodigo NVARCHAR(100) NOT NULL,
    IdProducto INT NOT NULL,
    CONSTRAINT FK_CodigosBarras_Producto FOREIGN KEY (IdProducto) REFERENCES Productos(IdProducto),
    CONSTRAINT UQ_CodigosBarras_UniqueCodigo UNIQUE (UniqueCodigo)
)