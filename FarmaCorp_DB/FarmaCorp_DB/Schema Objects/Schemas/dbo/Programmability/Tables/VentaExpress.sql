CREATE TABLE [dbo].[VentaExpress]
(
	Id INT IDENTITY(1,1) PRIMARY KEY,
    Fecha DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Cliente NVARCHAR(250) NULL,
    IdProducto INT NOT NULL,
    UniqueCodigo NVARCHAR(100) NOT NULL, -- se registra UniqueCodigo por regla de negocio
    Cantidad INT NOT NULL,
    Precio DECIMAL(18,4) NOT NULL, -- precio unitario aplicado en la venta (después de margen)
    Descuento DECIMAL(18,4) NOT NULL DEFAULT(0), -- monto total de descuento (no porcentaje)
    Total DECIMAL(18,4) NOT NULL, -- (Precio * Cantidad) - Descuento
    CONSTRAINT FK_VentaExp_Producto FOREIGN KEY (IdProducto) REFERENCES Productos(IdProducto)
)
