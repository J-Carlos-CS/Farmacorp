CREATE PROCEDURE AssignProductCategory
    @IdProducto INT,
    @IdCategoria INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;

        IF NOT EXISTS (SELECT 1 FROM ExpProductos WHERE IdProducto = @IdProducto)
            THROW 50002, 'Producto Express no encontrado.', 1;

        IF NOT EXISTS (SELECT 1 FROM Categorias WHERE IdCategoria = @IdCategoria)
            THROW 50003, 'Categoría no encontrada.', 1;

        -- Evitar duplicados por la restricción UNIQUE
        IF NOT EXISTS (SELECT 1 FROM ProductosCategorias WHERE IdProducto = @IdProducto AND IdCategoria = @IdCategoria)
        BEGIN
            INSERT INTO ProductosCategorias (IdProducto, IdCategoria) VALUES (@IdProducto, @IdCategoria);
        END

        COMMIT TRAN;

        SELECT 'OK' AS Result;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO
