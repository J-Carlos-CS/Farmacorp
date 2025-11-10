CREATE TABLE [dbo].[Categorias]
(
	IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
    Descripcion NVARCHAR(200) NOT NULL,
    Activo BIT NOT NULL DEFAULT(1),
    IdCategoriaPadre INT NULL,
    CONSTRAINT FK_Categorias_Parent FOREIGN KEY (IdCategoriaPadre) REFERENCES Categorias(IdCategoria)
)
