-- Generate unique event number
-- Format: EVT + YYYYMMDD + 6-digit random
CREATE PROCEDURE [dbo].[GenerateEventNumber]
    @EventNumber NVARCHAR(20) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Date NVARCHAR(8) = CONVERT(NVARCHAR(8), GETUTCDATE(), 112); -- YYYYMMDD format
    DECLARE @Random NVARCHAR(6) = RIGHT('00000' + CAST(ABS(CHECKSUM(NEWID())) % 100000 AS NVARCHAR(6)), 6);
    
    SET @EventNumber = 'EVT' + @Date + @Random;
END;
GO