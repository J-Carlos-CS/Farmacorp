CREATE PROCEDURE AssignBarcode
    @IdProducto INT,
    @OutIdCodigoBarra INT OUTPUT,
    @OutUniqueCodigo NVARCHAR(100) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM Productos WHERE IdProducto = @IdProducto)
        BEGIN
            RAISERROR('Producto ERP no encontrado.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        SET @OutUniqueCodigo = 'B' 
            + CONVERT(VARCHAR(8), GETDATE(), 112)
            + REPLACE(CONVERT(VARCHAR(8), GETDATE(), 108), ':', '')
            + RIGHT('00000' + CAST(@IdProducto AS VARCHAR(10)), 5);

        INSERT INTO CodigosBarras (UniqueCodigo, IdProducto)
        VALUES (@OutUniqueCodigo, @IdProducto);

        SET @OutIdCodigoBarra = SCOPE_IDENTITY();

        COMMIT TRANSACTION;

        SELECT @OutIdCodigoBarra AS IdCodigoBarra, @OutUniqueCodigo AS UniqueCodigo;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        DECLARE @Msg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@Msg, 16, 1);
    END CATCH
END
GO
