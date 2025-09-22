-- Service table - Hotel services and amenities
CREATE TABLE [Core].[Service] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [HotelId] UNIQUEIDENTIFIER NOT NULL,
    [Name] NVARCHAR(100) NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    [Category] INT NOT NULL,
    [Price] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [Currency] NVARCHAR(3) NOT NULL DEFAULT 'USD',
    [DurationMinutes] INT NULL,
    [AdvanceBookingRequired] BIT NOT NULL DEFAULT 0,
    [MinAdvanceBookingHours] INT NOT NULL DEFAULT 0,
    [MaxAdvanceBookingDays] INT NULL,
    [RequiresBooking] BIT NOT NULL DEFAULT 0,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [IsAvailable24x7] BIT NOT NULL DEFAULT 0,
    [AvailabilitySchedule] NVARCHAR(MAX) NULL,
    [MaxSimultaneousBookings] INT NULL,
    [CancellationPolicy] NVARCHAR(1000) NULL,
    [Instructions] NVARCHAR(2000) NULL,
    [Location] NVARCHAR(200) NULL,
    [ContactInfo] NVARCHAR(500) NULL,
    [Images] NVARCHAR(MAX) NULL,
    [Tags] NVARCHAR(500) NULL,
    [SortOrder] INT NOT NULL DEFAULT 0,
    [SeasonalPricing] NVARCHAR(MAX) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_Service_Hotel] FOREIGN KEY ([HotelId]) REFERENCES [Core].[Hotel]([Id]),
    CONSTRAINT [CK_Service_Category] CHECK ([Category] IN (1, 2, 3, 4, 5, 6, 7, 8)), -- Dining, Recreation, Business, Transportation, Wellness, Entertainment, Concierge, Other
    CONSTRAINT [CK_Service_Price] CHECK ([Price] >= 0),
    CONSTRAINT [CK_Service_DurationMinutes] CHECK ([DurationMinutes] IS NULL OR [DurationMinutes] > 0),
    CONSTRAINT [CK_Service_MinAdvanceBookingHours] CHECK ([MinAdvanceBookingHours] >= 0),
    CONSTRAINT [CK_Service_MaxAdvanceBookingDays] CHECK ([MaxAdvanceBookingDays] IS NULL OR [MaxAdvanceBookingDays] > 0),
    CONSTRAINT [CK_Service_MaxSimultaneousBookings] CHECK ([MaxSimultaneousBookings] IS NULL OR [MaxSimultaneousBookings] > 0),
    CONSTRAINT [CK_Service_AdvanceBookingRequired] CHECK ([AdvanceBookingRequired] IN (0, 1)),
    CONSTRAINT [CK_Service_RequiresBooking] CHECK ([RequiresBooking] IN (0, 1)),
    CONSTRAINT [CK_Service_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_Service_IsAvailable24x7] CHECK ([IsAvailable24x7] IN (0, 1)),
    CONSTRAINT [CK_Service_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Create unique constraint separately to avoid WHERE clause syntax issues
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Service_HotelId_Name] ON [Core].[Service] ([HotelId], [Name]) WHERE [IsDeleted] = 0;
GO

-- Indexes for Service table
CREATE NONCLUSTERED INDEX [IX_Service_HotelId] ON [Core].[Service] ([HotelId]);
GO
CREATE NONCLUSTERED INDEX [IX_Service_Category] ON [Core].[Service] ([Category]);
GO
CREATE NONCLUSTERED INDEX [IX_Service_Price] ON [Core].[Service] ([Price]);
GO
CREATE NONCLUSTERED INDEX [IX_Service_IsActive] ON [Core].[Service] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_Service_RequiresBooking] ON [Core].[Service] ([RequiresBooking]);
GO
CREATE NONCLUSTERED INDEX [IX_Service_IsAvailable24x7] ON [Core].[Service] ([IsAvailable24x7]);
GO
CREATE NONCLUSTERED INDEX [IX_Service_SortOrder] ON [Core].[Service] ([SortOrder]);
GO
CREATE NONCLUSTERED INDEX [IX_Service_HotelId_Category_IsActive] ON [Core].[Service] ([HotelId], [Category], [IsActive]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_Service_Category_Price] ON [Core].[Service] ([Category], [Price]) WHERE [IsDeleted] = 0 AND [IsActive] = 1;
GO
