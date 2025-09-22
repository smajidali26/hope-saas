-- Validate if a room is available for the specified date range
-- Checks for overlapping reservations and room status
CREATE FUNCTION [dbo].[IsRoomAvailable]
    (@RoomId UNIQUEIDENTIFIER, @CheckInDate DATE, @CheckOutDate DATE)
RETURNS BIT
AS
BEGIN
    DECLARE @IsAvailable BIT = 1;
    
    -- Check for overlapping reservations
    IF EXISTS (
        SELECT 1 
        FROM [Core].[Reservation] r
        WHERE r.RoomId = @RoomId
            AND r.Status IN ('Confirmed', 'CheckedIn')
            AND NOT (
                @CheckOutDate <= r.CheckInDate OR 
                @CheckInDate >= r.CheckOutDate
            )
    )
    BEGIN
        SET @IsAvailable = 0;
    END
    
    -- Check for maintenance or out-of-order status
    IF EXISTS (
        SELECT 1 
        FROM [Core].[Room] rm
        WHERE rm.Id = @RoomId
            AND (rm.Status IN ('OutOfOrder', 'Maintenance') OR rm.IsActive = 0)
    )
    BEGIN
        SET @IsAvailable = 0;
    END
    
    RETURN @IsAvailable;
END;
GO