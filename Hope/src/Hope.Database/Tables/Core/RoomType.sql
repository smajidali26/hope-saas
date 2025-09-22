-- RoomType table - Hotel room type definitions
CREATE TABLE [Core].[RoomType] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [HotelId] UNIQUEIDENTIFIER NOT NULL,
    [Name] NVARCHAR(100) NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    [BasePrice] DECIMAL(18,2) NOT NULL,
    [Capacity] INT NOT NULL,
    [Size] DECIMAL(8,2) NULL,
    [SizeUnit] NVARCHAR(20) NULL DEFAULT 'sqft',
    [BedType] NVARCHAR(50) NULL,
    [BedCount] INT NOT NULL DEFAULT 1,
    [BathroomCount] INT NOT NULL DEFAULT 1,
    [Amenities] NVARCHAR(MAX) NULL,
    [Images] NVARCHAR(MAX) NULL,
    [SortOrder] INT NOT NULL DEFAULT 0,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [MaxOccupancy] INT NOT NULL,
    [MinAdvanceBooking] INT NOT NULL DEFAULT 0,
    [MaxAdvanceBooking] INT NULL,
    [CancellationPolicy] NVARCHAR(1000) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_RoomType_Hotel] FOREIGN KEY ([HotelId]) REFERENCES [Core].[Hotel]([Id]),
    CONSTRAINT [CK_RoomType_BasePrice] CHECK ([BasePrice] >= 0),
    CONSTRAINT [CK_RoomType_Capacity] CHECK ([Capacity] > 0),
    CONSTRAINT [CK_RoomType_MaxOccupancy] CHECK ([MaxOccupancy] > 0),
    CONSTRAINT [CK_RoomType_Size] CHECK ([Size] IS NULL OR [Size] > 0),
    CONSTRAINT [CK_RoomType_BedCount] CHECK ([BedCount] >= 0),
    CONSTRAINT [CK_RoomType_BathroomCount] CHECK ([BathroomCount] >= 0),
    CONSTRAINT [CK_RoomType_MinAdvanceBooking] CHECK ([MinAdvanceBooking] >= 0),
    CONSTRAINT [CK_RoomType_MaxAdvanceBooking] CHECK ([MaxAdvanceBooking] IS NULL OR [MaxAdvanceBooking] >= [MinAdvanceBooking]),
    CONSTRAINT [CK_RoomType_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_RoomType_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Create unique constraint separately to avoid WHERE clause syntax issues
CREATE UNIQUE NONCLUSTERED INDEX [UQ_RoomType_HotelId_Name] ON [Core].[RoomType] ([HotelId], [Name]) WHERE [IsDeleted] = 0;
GO

-- Indexes for RoomType table
CREATE NONCLUSTERED INDEX [IX_RoomType_HotelId] ON [Core].[RoomType] ([HotelId]);
GO
CREATE NONCLUSTERED INDEX [IX_RoomType_IsActive] ON [Core].[RoomType] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_RoomType_BasePrice] ON [Core].[RoomType] ([BasePrice]);
GO
CREATE NONCLUSTERED INDEX [IX_RoomType_Capacity] ON [Core].[RoomType] ([Capacity]);
GO
CREATE NONCLUSTERED INDEX [IX_RoomType_SortOrder] ON [Core].[RoomType] ([SortOrder]);
GO
CREATE NONCLUSTERED INDEX [IX_RoomType_HotelId_IsActive_SortOrder] ON [Core].[RoomType] ([HotelId], [IsActive], [SortOrder]) WHERE [IsDeleted] = 0;
GO
