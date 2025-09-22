-- Generate unique maintenance request number
-- Format: MNT + YYYYMMDD + 4-digit random
CREATE PROCEDURE [dbo].[GenerateMaintenanceRequestNumber]
    @RequestNumber NVARCHAR(20) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Date NVARCHAR(8) = CONVERT(NVARCHAR(8), GETUTCDATE(), 112); -- YYYYMMDD format
    DECLARE @Random NVARCHAR(4) = RIGHT('000' + CAST(ABS(CHECKSUM(NEWID())) % 10000 AS NVARCHAR(4)), 4);
    
    SET @RequestNumber = 'MNT' + @Date + @Random;
END;
GO