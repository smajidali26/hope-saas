-- Calculate dynamic event pricing based on space, duration, attendees, and services
-- Implements premium pricing for high-capacity events
CREATE FUNCTION [dbo].[CalculateEventPrice]
    (@EventSpaceId UNIQUEIDENTIFIER, @Duration INT, @AttendeeCount INT, @ServiceCosts DECIMAL(18,2))
RETURNS DECIMAL(18,2)
AS
BEGIN
    DECLARE @BasePrice DECIMAL(18,2) = 0.00;
    DECLARE @CapacityMultiplier DECIMAL(3,2) = 1.00;
    DECLARE @DurationMultiplier DECIMAL(3,2) = 1.00;
    DECLARE @TotalPrice DECIMAL(18,2);
    
    -- Get base pricing from event space
    SELECT @BasePrice = 
        CASE 
            WHEN @Duration <= 4 THEN HourlyRate * @Duration
            WHEN @Duration <= 8 THEN HalfDayRate
            ELSE FullDayRate
        END
    FROM [Events].[EventSpace]
    WHERE Id = @EventSpaceId;
    
    -- Capacity-based multiplier (if near max capacity, premium pricing)
    DECLARE @MaxCapacity INT;
    SELECT @MaxCapacity = MaxCapacity FROM [Events].[EventSpace] WHERE Id = @EventSpaceId;
    
    IF @MaxCapacity > 0
    BEGIN
        DECLARE @CapacityRatio DECIMAL(3,2) = CAST(@AttendeeCount AS DECIMAL(10,2)) / @MaxCapacity;
        IF @CapacityRatio > 0.9
            SET @CapacityMultiplier = 1.2; -- 20% premium for high-capacity events
        ELSE IF @CapacityRatio > 0.7
            SET @CapacityMultiplier = 1.1; -- 10% premium for medium-capacity events
    END
    
    -- Weekend/holiday premium (simplified - would normally check calendar)
    -- This is a placeholder - real implementation would check actual dates
    SET @DurationMultiplier = 1.0;
    
    SET @TotalPrice = (@BasePrice * @CapacityMultiplier * @DurationMultiplier) + ISNULL(@ServiceCosts, 0.00);
    
    RETURN @TotalPrice;
END;
GO