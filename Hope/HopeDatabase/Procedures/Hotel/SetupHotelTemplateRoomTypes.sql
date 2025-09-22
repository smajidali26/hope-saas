-- Create procedure to set up template room types for a hotel
CREATE PROCEDURE [dbo].[SetupHotelTemplateRoomTypes]
    @HotelId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    
    IF NOT EXISTS (SELECT 1 FROM [Core].[RoomType] WHERE [HotelId] = @HotelId)
    BEGIN
        INSERT INTO [Core].[RoomType] (
            [Id], [HotelId], [Name], [Description], [BasePrice], [Capacity], [MaxOccupancy], 
            [Amenities], [BedType], [BedCount], [BathroomCount], [IsActive], [SortOrder]
        )
        VALUES 
            (NEWID(), @HotelId, 'Standard Single', 'Comfortable single occupancy room with essential amenities', 89.00, 1, 1, 'Wi-Fi, TV, Mini-fridge, Air Conditioning', 'Single', 1, 1, 1, 1),
            (NEWID(), @HotelId, 'Standard Double', 'Spacious double occupancy room with modern amenities', 129.00, 2, 2, 'Wi-Fi, TV, Mini-fridge, Air Conditioning, Work Desk', 'Double', 1, 1, 1, 2),
            (NEWID(), @HotelId, 'Deluxe Room', 'Premium room with enhanced amenities and city view', 189.00, 2, 3, 'Wi-Fi, TV, Mini-fridge, Air Conditioning, Work Desk, Coffee Machine, City View', 'Queen', 1, 1, 1, 3),
            (NEWID(), @HotelId, 'Executive Suite', 'Luxury suite with separate living area and premium amenities', 299.00, 4, 4, 'Wi-Fi, TV, Mini-fridge, Air Conditioning, Work Desk, Coffee Machine, City View, Separate Living Area, Premium Bathroom', 'King', 1, 1, 1, 4),
            (NEWID(), @HotelId, 'Presidential Suite', 'Ultimate luxury accommodation with panoramic views', 599.00, 6, 6, 'Wi-Fi, TV, Mini-fridge, Air Conditioning, Work Desk, Coffee Machine, Panoramic View, Separate Living Area, Premium Bathroom, Jacuzzi, Butler Service', 'King', 2, 2, 1, 5);
    END;
END;
GO