-- EventSpace table - Event venues and spaces within hotels
CREATE TABLE [Events].[EventSpace] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [HotelId] UNIQUEIDENTIFIER NOT NULL,
    [Name] NVARCHAR(100) NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    [SpaceType] NVARCHAR(50) NOT NULL,
    [MaxCapacity] INT NOT NULL,
    [SetupCapacity] INT NOT NULL,
    [Area] DECIMAL(8,2) NULL,
    [AreaUnit] NVARCHAR(20) NULL DEFAULT 'sqft',
    [Location] NVARCHAR(200) NULL,
    [Floor] INT NULL,
    [Features] NVARCHAR(MAX) NULL,
    [AvailableEquipment] NVARCHAR(MAX) NULL,
    [SetupOptions] NVARCHAR(MAX) NULL,
    [HourlyRate] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [HalfDayRate] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [FullDayRate] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [Currency] NVARCHAR(3) NOT NULL DEFAULT 'USD',
    [IsActive] BIT NOT NULL DEFAULT 1,
    [RequiresApproval] BIT NOT NULL DEFAULT 0,
    [MinBookingHours] INT NOT NULL DEFAULT 1,
    [MaxBookingHours] INT NULL,
    [SetupTime] INT NOT NULL DEFAULT 60,
    [CleanupTime] INT NOT NULL DEFAULT 60,
    [CancellationPolicy] NVARCHAR(1000) NULL,
    [AccessibilityFeatures] NVARCHAR(500) NULL,
    [WiFiAvailable] BIT NOT NULL DEFAULT 1,
    [WiFiPassword] NVARCHAR(100) NULL,
    [PowerOutlets] INT NULL,
    [NaturalLight] BIT NOT NULL DEFAULT 0,
    [ClimateControl] BIT NOT NULL DEFAULT 1,
    [SoundSystem] BIT NOT NULL DEFAULT 0,
    [ProjectionSystem] BIT NOT NULL DEFAULT 0,
    [CateringAllowed] BIT NOT NULL DEFAULT 1,
    [ExternalCateringAllowed] BIT NOT NULL DEFAULT 0,
    [AlcoholAllowed] BIT NOT NULL DEFAULT 1,
    [SmokingAllowed] BIT NOT NULL DEFAULT 0,
    [ParkingSpaces] INT NULL,
    [Images] NVARCHAR(MAX) NULL,
    [FloorPlan] NVARCHAR(500) NULL,
    [VirtualTourUrl] NVARCHAR(500) NULL,
    [ContactPerson] NVARCHAR(200) NULL,
    [ContactPhone] NVARCHAR(50) NULL,
    [ContactEmail] NVARCHAR(320) NULL,
    [OperatingHours] NVARCHAR(500) NULL,
    [SeasonalPricing] NVARCHAR(MAX) NULL,
    [SpecialRates] NVARCHAR(MAX) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_EventSpace_Hotel] FOREIGN KEY ([HotelId]) REFERENCES [Core].[Hotel]([Id]),
    CONSTRAINT [CK_EventSpace_SpaceType] CHECK ([SpaceType] IN ('Conference', 'Meeting', 'Ballroom', 'Banquet', 'Theater', 'Classroom', 'Boardroom', 'Exhibition', 'Outdoor', 'Reception', 'Ceremony', 'Workshop', 'Other')),
    CONSTRAINT [CK_EventSpace_MaxCapacity] CHECK ([MaxCapacity] > 0),
    CONSTRAINT [CK_EventSpace_SetupCapacity] CHECK ([SetupCapacity] > 0 AND [SetupCapacity] <= [MaxCapacity]),
    CONSTRAINT [CK_EventSpace_Area] CHECK ([Area] IS NULL OR [Area] > 0),
    CONSTRAINT [CK_EventSpace_HourlyRate] CHECK ([HourlyRate] >= 0),
    CONSTRAINT [CK_EventSpace_HalfDayRate] CHECK ([HalfDayRate] >= 0),
    CONSTRAINT [CK_EventSpace_FullDayRate] CHECK ([FullDayRate] >= 0),
    CONSTRAINT [CK_EventSpace_MinBookingHours] CHECK ([MinBookingHours] > 0),
    CONSTRAINT [CK_EventSpace_MaxBookingHours] CHECK ([MaxBookingHours] IS NULL OR [MaxBookingHours] >= [MinBookingHours]),
    CONSTRAINT [CK_EventSpace_SetupTime] CHECK ([SetupTime] >= 0),
    CONSTRAINT [CK_EventSpace_CleanupTime] CHECK ([CleanupTime] >= 0),
    CONSTRAINT [CK_EventSpace_PowerOutlets] CHECK ([PowerOutlets] IS NULL OR [PowerOutlets] >= 0),
    CONSTRAINT [CK_EventSpace_ParkingSpaces] CHECK ([ParkingSpaces] IS NULL OR [ParkingSpaces] >= 0),
    CONSTRAINT [CK_EventSpace_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_EventSpace_RequiresApproval] CHECK ([RequiresApproval] IN (0, 1)),
    CONSTRAINT [CK_EventSpace_WiFiAvailable] CHECK ([WiFiAvailable] IN (0, 1)),
    CONSTRAINT [CK_EventSpace_NaturalLight] CHECK ([NaturalLight] IN (0, 1)),
    CONSTRAINT [CK_EventSpace_ClimateControl] CHECK ([ClimateControl] IN (0, 1)),
    CONSTRAINT [CK_EventSpace_SoundSystem] CHECK ([SoundSystem] IN (0, 1)),
    CONSTRAINT [CK_EventSpace_ProjectionSystem] CHECK ([ProjectionSystem] IN (0, 1)),
    CONSTRAINT [CK_EventSpace_CateringAllowed] CHECK ([CateringAllowed] IN (0, 1)),
    CONSTRAINT [CK_EventSpace_ExternalCateringAllowed] CHECK ([ExternalCateringAllowed] IN (0, 1)),
    CONSTRAINT [CK_EventSpace_AlcoholAllowed] CHECK ([AlcoholAllowed] IN (0, 1)),
    CONSTRAINT [CK_EventSpace_SmokingAllowed] CHECK ([SmokingAllowed] IN (0, 1)),
    CONSTRAINT [CK_EventSpace_IsDeleted] CHECK ([IsDeleted] IN (0, 1)),
    );
GO

-- Indexes for EventSpace table
CREATE UNIQUE NONCLUSTERED INDEX [IX_EventSpace_HotelId_Name] ON [Events].[EventSpace] ([HotelId], [Name]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_EventSpace_HotelId] ON [Events].[EventSpace] ([HotelId]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpace_SpaceType] ON [Events].[EventSpace] ([SpaceType]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpace_MaxCapacity] ON [Events].[EventSpace] ([MaxCapacity]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpace_IsActive] ON [Events].[EventSpace] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpace_HourlyRate] ON [Events].[EventSpace] ([HourlyRate]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpace_FullDayRate] ON [Events].[EventSpace] ([FullDayRate]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpace_RequiresApproval] ON [Events].[EventSpace] ([RequiresApproval]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpace_Floor] ON [Events].[EventSpace] ([Floor]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpace_Area] ON [Events].[EventSpace] ([Area]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpace_HotelId_SpaceType_IsActive] ON [Events].[EventSpace] ([HotelId], [SpaceType], [IsActive]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_EventSpace_MaxCapacity_HourlyRate] ON [Events].[EventSpace] ([MaxCapacity], [HourlyRate]) WHERE [IsDeleted] = 0 AND [IsActive] = 1;
GO
CREATE NONCLUSTERED INDEX [IX_EventSpace_SpaceType_MaxCapacity] ON [Events].[EventSpace] ([SpaceType], [MaxCapacity]) WHERE [IsDeleted] = 0 AND [IsActive] = 1;
GO

