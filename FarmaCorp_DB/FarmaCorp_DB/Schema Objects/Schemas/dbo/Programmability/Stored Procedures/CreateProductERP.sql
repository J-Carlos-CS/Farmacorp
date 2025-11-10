CREATE PROCEDURE CreateProductERP
    @Nombre NVARCHAR(250),
    @Costo DECIMAL(18,4),
    @IdTipoProducto INT = NULL,
    @FechaVencimiento DATE = NULL,
    @Observaciones NVARCHAR(1000) = NULL,
    @InitialStock INT = 0,
    @OutIdProducto INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @StrategyMargin DECIMAL(5,2);

    BEGIN TRY
        BEGIN TRAN;

        -- obtener estrategia activa
        DECLARE @s TABLE (IdStrategy INT, Name NVARCHAR(100), StartDate DATETIME2, EndDate DATETIME2, Active BIT, MarginPercent DECIMAL(5,2), SaleDiscountPercent DECIMAL(5,2), MinStockAfterSale INT);
        INSERT INTO @s
        EXEC GetActiveStrategy;

        SELECT @StrategyMargin = MarginPercent FROM @s;

        IF @StrategyMargin IS NULL SET @StrategyMargin = 50.00; -- fallback

        -- Insertar en ExpProductos (si no existe un producto con mismo nombre; puede ajustarse)
        INSERT INTO ExpProductos (Nombre, Activo, FechaVencimiento, Observaciones, IdTipoProducto)
        VALUES (@Nombre, 1, @FechaVencimiento, @Observaciones, @IdTipoProducto);

        SET @OutIdProducto = SCOPE_IDENTITY();

        -- Generar UniqueCodigo automático (ejemplo: 'P' + yyyyMMddHHmmss + Id)
        DECLARE @UniqueCodigo NVARCHAR(100) = 'P' + FORMAT(SYSUTCDATETIME(), 'yyyyMMddHHmmss') + RIGHT('00000' + CAST(@OutIdProducto AS VARCHAR(10)),5);

        -- Insertar en Productos (ERP) con stock y unique codigo
        INSERT INTO Productos (IdProducto, Costo, UniqueCodigo, Refrescar, Stock)
        VALUES (@OutIdProducto, @Costo, @UniqueCodigo, 0, @InitialStock);

        -- Calcular precio según margen de estrategia y actualizar ExpProductos.Precio
        DECLARE @Precio DECIMAL(18,4) = ROUND(@Costo * (1 + @StrategyMargin / 100.0), 4);

        UPDATE ExpProductos SET Precio = @Precio WHERE IdProducto = @OutIdProducto;

        COMMIT TRAN;

        SELECT @OutIdProducto AS IdProducto, @UniqueCodigo AS UniqueCodigo, @Precio AS Precio;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRAN;
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrNum INT = ERROR_NUMBER();
        THROW @ErrNum, @ErrMsg, 1;
    END CATCH
END
GO
