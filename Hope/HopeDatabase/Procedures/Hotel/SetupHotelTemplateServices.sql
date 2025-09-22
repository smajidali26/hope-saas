-- Create procedure to set up template services for a hotel
CREATE PROCEDURE [dbo].[SetupHotelTemplateServices]
    @HotelId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    
    IF NOT EXISTS (SELECT 1 FROM [Core].[Service] WHERE [HotelId] = @HotelId)
    BEGIN
        INSERT INTO [Core].[Service] ([Id], [HotelId], [Name], [Description], [Category], [Price], [IsActive], [RequiresBooking])
        VALUES 
            (NEWID(), @HotelId, 'Room Service', 'In-room dining and beverage service', 1, 15.00, 1, 0),
            (NEWID(), @HotelId, 'Laundry Service', 'Clothing cleaning and pressing service', 8, 25.00, 1, 1),
            (NEWID(), @HotelId, 'Airport Shuttle', 'Transportation to and from airport', 4, 35.00, 1, 1),
            (NEWID(), @HotelId, 'Spa & Wellness', 'Relaxation and wellness treatments', 5, 85.00, 1, 1),
            (NEWID(), @HotelId, 'Business Center', 'Printing, copying, and business services', 3, 20.00, 1, 0),
            (NEWID(), @HotelId, 'Valet Parking', 'Car parking and retrieval service', 8, 30.00, 1, 0),
            (NEWID(), @HotelId, 'Concierge Service', 'Personal assistance and recommendations', 7, 0.00, 1, 0),
            (NEWID(), @HotelId, 'Gym Access', 'Fitness center and equipment usage', 5, 0.00, 1, 0);
    END;
END;
GO