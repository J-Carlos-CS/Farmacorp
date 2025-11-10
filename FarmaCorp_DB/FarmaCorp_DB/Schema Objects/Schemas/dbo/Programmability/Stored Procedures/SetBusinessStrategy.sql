CREATE PROCEDURE SetBusinessStrategy
    @Name NVARCHAR(100),
    @MarginPercent DECIMAL(5,2),
    @SaleDiscountPercent DECIMAL(5,2),
    @MinStockAfterSale INT = NULL,
    @Activate BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;

        -- Desactivar todas las estrategias activas
        UPDATE BusinessStrategy SET Active = 0 WHERE Active = 1;

        -- Insertar nueva estrategia y activarla si Activate=1
        INSERT INTO BusinessStrategy (Name, Active, MarginPercent, SaleDiscountPercent, MinStockAfterSale)
        VALUES (@Name, @Activate, @MarginPercent, @SaleDiscountPercent, @MinStockAfterSale);

        COMMIT TRAN;

        SELECT SCOPE_IDENTITY() AS NewStrategyId;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO
