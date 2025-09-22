-- Generate unique invoice number
-- Format: INV + YYYY + MM + 6-digit sequential
CREATE PROCEDURE [dbo].[GenerateInvoiceNumber]
    @InvoiceNumber NVARCHAR(20) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Year NVARCHAR(4) = CAST(YEAR(GETUTCDATE()) AS NVARCHAR(4));
    DECLARE @Month NVARCHAR(2) = RIGHT('0' + CAST(MONTH(GETUTCDATE()) AS NVARCHAR(2)), 2);
    DECLARE @Sequential NVARCHAR(6) = RIGHT('00000' + CAST(ABS(CHECKSUM(NEWID())) % 100000 AS NVARCHAR(6)), 6);
    
    SET @InvoiceNumber = 'INV' + @Year + @Month + @Sequential;
END;
GO