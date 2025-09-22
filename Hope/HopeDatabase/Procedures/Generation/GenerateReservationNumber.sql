-- Generate unique reservation number
-- Format: RSV + YYYYMMDD + HHMMSS + 4-digit random
CREATE PROCEDURE [dbo].[GenerateReservationNumber]
    @ReservationNumber NVARCHAR(20) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Date NVARCHAR(8) = CONVERT(NVARCHAR(8), GETUTCDATE(), 112); -- YYYYMMDD format
    DECLARE @Time NVARCHAR(6) = REPLACE(CONVERT(NVARCHAR(8), GETUTCDATE(), 108), ':', ''); -- HHMMSS format
    DECLARE @Random NVARCHAR(4) = RIGHT('000' + CAST(ABS(CHECKSUM(NEWID())) % 10000 AS NVARCHAR(4)), 4);
    
    SET @ReservationNumber = 'RSV' + @Date + @Time + @Random;
END;
GO