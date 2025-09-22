-- Generate unique service order number
-- Format: SRV + YYYYMMDD + HHMMSS + 3-digit random
CREATE PROCEDURE [dbo].[GenerateServiceOrderNumber]
    @OrderNumber NVARCHAR(20) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Date NVARCHAR(8) = CONVERT(NVARCHAR(8), GETUTCDATE(), 112); -- YYYYMMDD format
    DECLARE @Time NVARCHAR(6) = REPLACE(CONVERT(NVARCHAR(8), GETUTCDATE(), 108), ':', ''); -- HHMMSS format without colons
    DECLARE @Random NVARCHAR(3) = RIGHT('00' + CAST(ABS(CHECKSUM(NEWID())) % 1000 AS NVARCHAR(3)), 3);
    
    SET @OrderNumber = 'SRV' + @Date + @Time + @Random;
END;
GO