-- Check event space availability for a given time period
-- Returns availability status and lists any conflicts
CREATE PROCEDURE [dbo].[CheckEventSpaceAvailability]
    @EventSpaceId UNIQUEIDENTIFIER,
    @StartDateTime DATETIME,
    @EndDateTime DATETIME,
    @IsAvailable BIT OUTPUT,
    @ConflictingEvents NVARCHAR(MAX) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    SET @IsAvailable = 1;
    SET @ConflictingEvents = '';
    
    -- Check for overlapping events
    IF EXISTS (
        SELECT 1 
        FROM [Events].[Event] e
        WHERE e.EventSpaceId = @EventSpaceId
            AND e.Status IN (3, 4) -- Confirmed, InProgress
            AND NOT (
                @EndDateTime <= e.StartDateTime OR 
                @StartDateTime >= e.EndDateTime
            )
    )
    BEGIN
        SET @IsAvailable = 0;
        
        -- Get conflicting event details
        SELECT @ConflictingEvents = STRING_AGG(
            CONCAT(e.Name, ' (', FORMAT(e.StartDateTime, 'yyyy-MM-dd HH:mm'), ' - ', FORMAT(e.EndDateTime, 'yyyy-MM-dd HH:mm'), ')'),
            '; '
        )
        FROM [Events].[Event] e
        WHERE e.EventSpaceId = @EventSpaceId
            AND e.Status IN (3, 4) -- Confirmed, InProgress
            AND NOT (
                @EndDateTime <= e.StartDateTime OR 
                @StartDateTime >= e.EndDateTime
            );
    END;
    
    -- Check for maintenance/unavailability periods
    IF EXISTS (
        SELECT 1 
        FROM [Events].[EventSpaceUnavailability] esu
        WHERE esu.EventSpaceId = @EventSpaceId
            AND esu.Status IN (1, 2) -- Scheduled, InProgress
            AND NOT (
                @EndDateTime <= esu.StartDateTime OR 
                @StartDateTime >= esu.EndDateTime
            )
    )
    BEGIN
        SET @IsAvailable = 0;
        
        -- Append unavailability information
        DECLARE @UnavailabilityInfo NVARCHAR(MAX);
        SELECT @UnavailabilityInfo = STRING_AGG(
            CONCAT('Maintenance: ', esu.Reason, ' (', FORMAT(esu.StartDateTime, 'yyyy-MM-dd HH:mm'), ' - ', FORMAT(esu.EndDateTime, 'yyyy-MM-dd HH:mm'), ')'),
            '; '
        )
        FROM [Events].[EventSpaceUnavailability] esu
        WHERE esu.EventSpaceId = @EventSpaceId
            AND esu.Status IN (1, 2) -- Scheduled, InProgress
            AND NOT (
                @EndDateTime <= esu.StartDateTime OR 
                @StartDateTime >= esu.EndDateTime
            );
        
        SET @ConflictingEvents = CASE 
            WHEN LEN(@ConflictingEvents) > 0 THEN @ConflictingEvents + '; ' + @UnavailabilityInfo
            ELSE @UnavailabilityInfo
        END;
    END;
END;
GO