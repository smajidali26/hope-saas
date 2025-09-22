-- Create procedure to set up template departments for a hotel
CREATE PROCEDURE [dbo].[SetupHotelTemplateDepartments]
    @HotelId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    
    IF NOT EXISTS (SELECT 1 FROM [Core].[Department] WHERE [HotelId] = @HotelId)
    BEGIN
        INSERT INTO [Core].[Department] ([Id], [HotelId], [Name], [Description])
        VALUES 
            (NEWID(), @HotelId, 'Front Office', 'Guest reception, check-in/check-out, and customer service'),
            (NEWID(), @HotelId, 'Housekeeping', 'Room cleaning, maintenance, and guest comfort services'),
            (NEWID(), @HotelId, 'Food & Beverage', 'Restaurant, bar, room service, and catering operations'),
            (NEWID(), @HotelId, 'Maintenance', 'Facility maintenance, repairs, and technical services'),
            (NEWID(), @HotelId, 'Security', 'Guest and property safety, access control, and emergency response'),
            (NEWID(), @HotelId, 'Management', 'Hotel administration, operations oversight, and strategic planning'),
            (NEWID(), @HotelId, 'Events & Banquets', 'Event planning, coordination, and banquet services'),
            (NEWID(), @HotelId, 'Concierge', 'Guest assistance, recommendations, and special services');
    END;
END;
GO