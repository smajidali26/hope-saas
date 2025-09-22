-- Process event attendee check-in with validation
-- Validates attendee status and event conditions before check-in
CREATE PROCEDURE [dbo].[ProcessEventCheckIn]
    @EventId UNIQUEIDENTIFIER,
    @AttendeeId UNIQUEIDENTIFIER,
    @CheckInTime DATETIME = NULL,
    @Success BIT OUTPUT,
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    SET @Success = 0;
    SET @Message = '';
    SET @CheckInTime = ISNULL(@CheckInTime, GETUTCDATE());
    
    DECLARE @AttendeeRegistrationStatus INT;
    DECLARE @AttendeeAttendanceStatus INT;
    DECLARE @EventStatus INT;
    DECLARE @EventStartTime DATETIME;
    
    -- Get attendee and event status
    SELECT 
        @AttendeeRegistrationStatus = ea.RegistrationStatus,
        @AttendeeAttendanceStatus = ea.AttendanceStatus,
        @EventStatus = e.Status,
        @EventStartTime = e.StartDateTime
    FROM [Events].[EventAttendee] ea
    INNER JOIN [Events].[Event] e ON ea.EventId = e.Id
    WHERE ea.Id = @AttendeeId AND ea.EventId = @EventId;
    
    -- Validate check-in conditions
    IF @AttendeeRegistrationStatus IS NULL
    BEGIN
        SET @Message = 'Attendee not found for this event';
        RETURN;
    END;
    
    IF @AttendeeAttendanceStatus = 2 -- CheckedIn status
    BEGIN
        SET @Message = 'Attendee already checked in';
        RETURN;
    END;
    
    IF @AttendeeRegistrationStatus NOT IN (2) -- Confirmed
    BEGIN
        SET @Message = 'Attendee registration status does not allow check-in: ' + CAST(@AttendeeRegistrationStatus AS NVARCHAR(10));
        RETURN;
    END;
    
    IF @EventStatus NOT IN (3, 4) -- Confirmed, InProgress
    BEGIN
        SET @Message = 'Event status does not allow check-in: ' + CAST(@EventStatus AS NVARCHAR(10));
        RETURN;
    END;
    
    -- Allow check-in up to 2 hours before event start
    IF @CheckInTime < DATEADD(HOUR, -2, @EventStartTime)
    BEGIN
        SET @Message = 'Check-in not yet available. Event check-in opens 2 hours before start time.';
        RETURN;
    END;
    
    -- Process check-in
    UPDATE [Events].[EventAttendee]
    SET 
        AttendanceStatus = 2, -- CheckedIn
        CheckInTime = @CheckInTime,
        UpdatedAt = GETUTCDATE()
    WHERE Id = @AttendeeId;
    
    SET @Success = 1;
    SET @Message = 'Check-in successful';
END;
GO