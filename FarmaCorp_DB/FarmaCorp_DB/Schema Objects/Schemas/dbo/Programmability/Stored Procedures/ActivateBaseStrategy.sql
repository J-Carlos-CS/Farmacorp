-- Procedimiento para reactivar la estrategia Base (busca el registro con Name='Base' y lo activa y cierra otras)
CREATE PROCEDURE ActivateBaseStrategy
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;

        -- Desactivar actuales
        UPDATE BusinessStrategy SET Active = 0 WHERE Active = 1;

        -- Ver si existe Base
        IF EXISTS (SELECT 1 FROM BusinessStrategy WHERE Name = 'Base')
        BEGIN
            UPDATE BusinessStrategy
            SET Active = 1, StartDate = SYSUTCDATETIME(), EndDate = NULL
            WHERE Name = 'Base';
        END
        ELSE
        BEGIN
            INSERT INTO BusinessStrategy (Name, Active, MarginPercent, SaleDiscountPercent, MinStockAfterSale)
            VALUES ('Base', 1, 50.00, 30.00, NULL);
        END

        COMMIT TRAN;

        SELECT 'Base activated' AS Result;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO