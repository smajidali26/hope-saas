-- Process guest check-in with validation
-- Validates conditions and updates reservation and room status
CREATE PROCEDURE [dbo].[ProcessGuestCheckIn]
    @ReservationId UNIQUEIDENTIFIER,
    @CheckInDateTime DATETIME = NULL,
    @CheckInBy UNIQUEIDENTIFIER,
    @Success BIT OUTPUT,
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    SET @Success = 0;
    SET @Message = '';
    SET @CheckInDateTime = ISNULL(@CheckInDateTime, GETUTCDATE());
    
    DECLARE @ReservationStatus INT;
    DECLARE @ScheduledCheckIn DATE;
    DECLARE @RoomId UNIQUEIDENTIFIER;
    DECLARE @RoomStatus INT;
    
    -- Get reservation details
    SELECT 
        @ReservationStatus = Status,
        @ScheduledCheckIn = CheckInDate,
        @RoomId = RoomId
    FROM [Core].[Reservation]
    WHERE Id = @ReservationId;
    
    -- Get room status
    SELECT @RoomStatus = Status
    FROM [Core].[Room]
    WHERE Id = @RoomId;
    
    -- Validate check-in conditions
    IF @ReservationStatus IS NULL
    BEGIN
        SET @Message = 'Reservation not found';
        RETURN;
    END;
    
    IF @ReservationStatus != 2 -- Not Confirmed
    BEGIN
        SET @Message = 'Reservation status does not allow check-in: ' + CAST(@ReservationStatus AS NVARCHAR(10));
        RETURN;
    END;
    
    IF @RoomStatus != 1 -- Not Available/Clean
    BEGIN
        SET @Message = 'Room is not ready for check-in. Current status: ' + CAST(@RoomStatus AS NVARCHAR(10));
        RETURN;
    END;
    
    -- Allow early check-in up to 6 hours before scheduled time
    IF CAST(@CheckInDateTime AS DATE) < @ScheduledCheckIn AND 
       @CheckInDateTime < DATEADD(HOUR, -6, CAST(@ScheduledCheckIn AS DATETIME))
    BEGIN
        SET @Message = 'Check-in is too early. Scheduled check-in date: ' + CONVERT(NVARCHAR(10), @ScheduledCheckIn, 120);
        RETURN;
    END;
    
    -- Process check-in
    UPDATE [Core].[Reservation]
    SET 
        Status = 3, -- CheckedIn
        ActualCheckInDate = @CheckInDateTime,
        UpdatedAt = GETUTCDATE(),
        UpdatedBy = @CheckInBy
    WHERE Id = @ReservationId;
    
    -- Update room status to occupied
    UPDATE [Core].[Room]
    SET 
        Status = 2, -- Occupied
        UpdatedAt = GETUTCDATE()
    WHERE Id = @RoomId;
    
    SET @Success = 1;
    SET @Message = 'Check-in completed successfully';
END;
GO