CREATE TABLE [dbo].[BusinessStrategy]
(
	IdStrategy INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    StartDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    EndDate DATETIME2 NULL,
    Active BIT NOT NULL DEFAULT(0),
    -- Parametrización de reglas:
    MarginPercent DECIMAL(5,2) NOT NULL,       -- e.g. 50.00 or 80.00
    SaleDiscountPercent DECIMAL(5,2) NOT NULL, -- discount when single category (e.g. 30.00 or 10.00)
    MinStockAfterSale INT NULL                 -- null means no extra constraint; otherwise must remain > value
)