-- Calculate staff overtime pay based on regular and overtime rates
-- Handles both regular pay calculation and overtime premium
CREATE FUNCTION [dbo].[CalculateOvertimePay]
    (@RegularHours DECIMAL(5,2), @TotalHours DECIMAL(5,2), @HourlyRate DECIMAL(10,2), @OvertimeRate DECIMAL(10,2))
RETURNS DECIMAL(18,2)
AS
BEGIN
    DECLARE @OvertimeHours DECIMAL(5,2) = 0.00;
    DECLARE @RegularPay DECIMAL(18,2);
    DECLARE @OvertimePay DECIMAL(18,2) = 0.00;
    
    -- Calculate overtime hours (anything over regular hours)
    IF @TotalHours > @RegularHours
        SET @OvertimeHours = @TotalHours - @RegularHours;
    
    -- Calculate regular pay (up to regular hours limit)
    DECLARE @RegularHoursWorked DECIMAL(5,2) = CASE WHEN @TotalHours < @RegularHours THEN @TotalHours ELSE @RegularHours END;
    SET @RegularPay = @RegularHoursWorked * @HourlyRate;
    
    -- Calculate overtime pay
    IF @OvertimeHours > 0
        SET @OvertimePay = @OvertimeHours * @OvertimeRate;
    
    RETURN @RegularPay + @OvertimePay;
END;
GO