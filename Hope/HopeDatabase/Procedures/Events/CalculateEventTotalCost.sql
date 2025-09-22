-- Calculate total event cost including space, services, and equipment
-- Updates the event record with calculated total
CREATE PROCEDURE [dbo].[CalculateEventTotalCost]
    @EventId UNIQUEIDENTIFIER,
    @SpaceCost DECIMAL(18,2) OUTPUT,
    @ServiceCost DECIMAL(18,2) OUTPUT,
    @EquipmentCost DECIMAL(18,2) OUTPUT,
    @TotalCost DECIMAL(18,2) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @EventSpaceId UNIQUEIDENTIFIER;
    DECLARE @Duration INT;
    DECLARE @AttendeeCount INT;
    
    -- Get event details
    SELECT 
        @EventSpaceId = EventSpaceId,
        @Duration = DATEDIFF(HOUR, StartDateTime, EndDateTime),
        @AttendeeCount = ExpectedAttendees
    FROM [Events].[Event]
    WHERE Id = @EventId;
    
    -- Calculate service costs
    SELECT @ServiceCost = ISNULL(SUM(TotalPrice), 0.00)
    FROM [Events].[EventService]
    WHERE EventId = @EventId AND Status != 6; -- Not Cancelled
    
    -- Calculate equipment costs
    SELECT @EquipmentCost = ISNULL(SUM(RentalCost), 0.00)
    FROM [Events].[EventEquipment]
    WHERE EventId = @EventId AND Status != 8; -- Not Cancelled
    
    -- Calculate space cost using the function
    SET @SpaceCost = dbo.CalculateEventPrice(@EventSpaceId, @Duration, @AttendeeCount, 0.00);
    
    -- Calculate total
    SET @TotalCost = @SpaceCost + @ServiceCost + @EquipmentCost;
    
    -- Update event record
    UPDATE [Events].[Event]
    SET 
        TotalAmount = @TotalCost,
        UpdatedAt = GETUTCDATE()
    WHERE Id = @EventId;
END;
GO