-- Generate unique payment reference number
-- Format: PAY + YYYYMMDDHHMMSS + 8-digit random
CREATE PROCEDURE [dbo].[GeneratePaymentReference]
    @PaymentReference NVARCHAR(30) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @DateTime NVARCHAR(14) = CONVERT(NVARCHAR(14), GETUTCDATE(), 112) + REPLACE(CONVERT(NVARCHAR(8), GETUTCDATE(), 108), ':', '');
    DECLARE @Random NVARCHAR(8) = RIGHT('0000000' + CAST(ABS(CHECKSUM(NEWID())) % 100000000 AS NVARCHAR(8)), 8);
    
    SET @PaymentReference = 'PAY' + @DateTime + @Random;
END;
GO