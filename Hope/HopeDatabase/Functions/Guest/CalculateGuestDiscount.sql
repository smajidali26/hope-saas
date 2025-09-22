-- Calculate guest discount percentage based on multiple factors
-- Considers tier, stay duration, return guest status, and seasonal multipliers
CREATE FUNCTION [dbo].[CalculateGuestDiscount]
    (@GuestTier NVARCHAR(20), @StayDuration INT, @IsReturnGuest BIT, @SeasonalMultiplier DECIMAL(3,2))
RETURNS DECIMAL(5,2)
AS
BEGIN
    DECLARE @BaseDiscount DECIMAL(5,2) = 0.00;
    DECLARE @DurationBonus DECIMAL(5,2) = 0.00;
    DECLARE @ReturnGuestBonus DECIMAL(5,2) = 0.00;
    DECLARE @TotalDiscount DECIMAL(5,2);
    
    -- Base discount by tier
    SET @BaseDiscount = CASE @GuestTier
        WHEN 'Platinum' THEN 15.00
        WHEN 'Gold' THEN 10.00
        WHEN 'Silver' THEN 5.00
        ELSE 0.00
    END;
    
    -- Duration-based bonus (longer stays get better discounts)
    IF @StayDuration >= 14
        SET @DurationBonus = 10.00;
    ELSE IF @StayDuration >= 7
        SET @DurationBonus = 5.00;
    ELSE IF @StayDuration >= 3
        SET @DurationBonus = 2.00;
    
    -- Return guest bonus
    IF @IsReturnGuest = 1
        SET @ReturnGuestBonus = 3.00;
    
    -- Calculate total discount with seasonal adjustment
    SET @TotalDiscount = (@BaseDiscount + @DurationBonus + @ReturnGuestBonus) * ISNULL(@SeasonalMultiplier, 1.00);
    
    -- Cap maximum discount at 25%
    IF @TotalDiscount > 25.00
        SET @TotalDiscount = 25.00;
    
    RETURN @TotalDiscount;
END;
GO