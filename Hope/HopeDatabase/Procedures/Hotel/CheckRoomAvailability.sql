-- Check room availability for a date range
-- Returns JSON array of available rooms with details
CREATE PROCEDURE [dbo].[CheckRoomAvailability]
    @HotelId UNIQUEIDENTIFIER,
    @CheckInDate DATE,
    @CheckOutDate DATE,
    @RoomTypeId UNIQUEIDENTIFIER = NULL,
    @AvailableRooms NVARCHAR(MAX) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Get available rooms
    SELECT @AvailableRooms = 
        '[' + STRING_AGG(
            CONCAT(
                '{"roomId":"', r.Id, '",',
                '"roomNumber":"', r.RoomNumber, '",',
                '"roomType":"', rt.Name, '",',
                '"basePrice":', rt.BasePrice, ',',
                '"floor":', ISNULL(r.Floor, 1), ',',
                '"status":"', r.Status, '"}'
            ), ','
        ) + ']'
    FROM [Core].[Room] r
    INNER JOIN [Core].[RoomType] rt ON r.RoomTypeId = rt.Id
    WHERE r.HotelId = @HotelId
        AND r.IsActive = 1
        AND r.Status = 1 -- Available
        AND (@RoomTypeId IS NULL OR rt.Id = @RoomTypeId)
        AND dbo.IsRoomAvailable(r.Id, @CheckInDate, @CheckOutDate) = 1;
    
    -- Return empty array if no rooms found
    SET @AvailableRooms = ISNULL(@AvailableRooms, '[]');
END;
GO