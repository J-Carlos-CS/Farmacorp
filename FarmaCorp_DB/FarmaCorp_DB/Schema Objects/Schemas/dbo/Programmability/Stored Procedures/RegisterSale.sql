CREATE PROCEDURE RegisterSale
    @IdProducto INT,
    @Cliente NVARCHAR(250) = NULL,
    @Cantidad INT,
    @OutIdVenta INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Obtener estrategia activa (devuelve una tabla)
        DECLARE @s TABLE (
            IdStrategy INT,
            Name NVARCHAR(100),
            StartDate DATETIME2,
            EndDate DATETIME2,
            Active BIT,
            MarginPercent DECIMAL(5,2),
            SaleDiscountPercent DECIMAL(5,2),
            MinStockAfterSale INT
        );

        INSERT INTO @s
        EXEC GetActiveStrategy;

        DECLARE @Margin DECIMAL(5,2),
                @SaleDiscountPercent DECIMAL(5,2),
                @MinStockAfterSale INT;

        SELECT TOP(1)
            @Margin = MarginPercent,
            @SaleDiscountPercent = SaleDiscountPercent,
            @MinStockAfterSale = MinStockAfterSale
        FROM @s;

        IF @Margin IS NULL SET @Margin = 50.00;
        IF @SaleDiscountPercent IS NULL SET @SaleDiscountPercent = 30.00;

        -- Validar existencia del producto y obtener datos
        DECLARE @UniqueCodigoProd NVARCHAR(100), @Costo DECIMAL(18,4), @Stock INT;

        SELECT @UniqueCodigoProd = p.UniqueCodigo,
               @Costo = p.Costo,
               @Stock = p.Stock
        FROM Productos p
        WHERE p.IdProducto = @IdProducto;

        IF @UniqueCodigoProd IS NULL
            THROW 50004, 'Producto ERP no encontrado.', 1;

        -- Validar stock disponible
        IF @Stock < @Cantidad
            THROW 50005, 'Stock insuficiente.', 1;

        -- Validar stock mínimo si estrategia lo define
        IF @MinStockAfterSale IS NOT NULL AND (@Stock - @Cantidad) <= @MinStockAfterSale
        BEGIN
            DECLARE @Msg NVARCHAR(255);
            SET @Msg = 'No permitido: la venta dejaría stock por debajo o igual a ' + CAST(@MinStockAfterSale AS VARCHAR(10)) + '.';
            THROW 50006, @Msg, 1;
        END
        -- Calcular precio unitario (Regla de Negocio 1)
        DECLARE @PrecioUnit DECIMAL(18,4) = ROUND(@Costo * (1 + @Margin / 100.0), 4);

        -- Verificar categorías del producto
        DECLARE @CategoriasCount INT;
        SELECT @CategoriasCount = COUNT(*) FROM ProductosCategorias WHERE IdProducto = @IdProducto;

        DECLARE @DescuentoMonto DECIMAL(18,4) = 0;
        IF @CategoriasCount = 1
        BEGIN
            SET @DescuentoMonto = ROUND((@PrecioUnit * @Cantidad) * (@SaleDiscountPercent / 100.0), 4);
        END

        DECLARE @Total DECIMAL(18,4) = ROUND((@PrecioUnit * @Cantidad) - @DescuentoMonto, 4);

        -- Registrar venta
        INSERT INTO VentaExpress (Fecha, Cliente, IdProducto, UniqueCodigo, Cantidad, Precio, Descuento, Total)
        VALUES (SYSUTCDATETIME(), @Cliente, @IdProducto, @UniqueCodigoProd, @Cantidad, @PrecioUnit, @DescuentoMonto, @Total);

        SET @OutIdVenta = SCOPE_IDENTITY();

        -- Actualizar stock
        UPDATE Productos
        SET Stock = Stock - @Cantidad
        WHERE IdProducto = @IdProducto;

        COMMIT TRANSACTION;

        SELECT @OutIdVenta AS IdVenta, @PrecioUnit AS PrecioUnit, @DescuentoMonto AS Descuento, @Total AS Total;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
