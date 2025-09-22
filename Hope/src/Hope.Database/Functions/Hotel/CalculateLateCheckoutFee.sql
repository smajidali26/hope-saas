-- Calculate late check-out fee based on time exceeded
-- Charges hourly rate for each hour past standard checkout time
CREATE FUNCTION [dbo].[CalculateLateCheckoutFee]
    (@CheckoutTime TIME, @StandardCheckoutTime TIME, @HourlyRate DECIMAL(18,2))
RETURNS DECIMAL(18,2)
AS
BEGIN
    DECLARE @Fee DECIMAL(18,2) = 0.00;
    DECLARE @LateHours INT;
    
    IF @CheckoutTime > @StandardCheckoutTime
    BEGIN
        SET @LateHours = DATEDIFF(HOUR, @StandardCheckoutTime, @CheckoutTime);
        SET @Fee = @LateHours * @HourlyRate;
    END
    
    RETURN @Fee;
END;
GO