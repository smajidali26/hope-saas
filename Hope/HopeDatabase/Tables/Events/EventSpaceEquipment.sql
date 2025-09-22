-- EventSpaceEquipment table - Equipment available in event spaces
CREATE TABLE [Events].[EventSpaceEquipment] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [EventSpaceId] UNIQUEIDENTIFIER NOT NULL,
    [Name] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    [Category] NVARCHAR(100) NOT NULL,
    [QuantityAvailable] INT NOT NULL,
    [DailyRentalRate] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [HourlyRentalRate] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [IsIncludedInBasePrice] BIT NOT NULL DEFAULT 0,
    [RequiresSetup] BIT NOT NULL DEFAULT 0,
    [RequiresTechnician] BIT NOT NULL DEFAULT 0,
    [SetupInstructions] NVARCHAR(2000) NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [Specifications] NVARCHAR(2000) NULL,
    [MaintenanceNotes] NVARCHAR(1000) NULL,
    [LastMaintenanceDate] DATETIME2 NULL,
    [NextMaintenanceDate] DATETIME2 NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    -- FIXED: Updated foreign key reference to use singular table name
    CONSTRAINT [FK_EventSpaceEquipment_EventSpace] FOREIGN KEY ([EventSpaceId]) REFERENCES [Events].[EventSpace]([Id]) ON DELETE CASCADE,
    CONSTRAINT [CK_EventSpaceEquipment_QuantityAvailable] CHECK ([QuantityAvailable] >= 0),
    CONSTRAINT [CK_EventSpaceEquipment_DailyRentalRate] CHECK ([DailyRentalRate] >= 0),
    CONSTRAINT [CK_EventSpaceEquipment_HourlyRentalRate] CHECK ([HourlyRentalRate] >= 0),
    CONSTRAINT [CK_EventSpaceEquipment_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for EventSpaceEquipment table
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceEquipment_EventSpaceId] ON [Events].[EventSpaceEquipment] ([EventSpaceId]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceEquipment_Category] ON [Events].[EventSpaceEquipment] ([Category]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceEquipment_IsActive] ON [Events].[EventSpaceEquipment] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceEquipment_Name] ON [Events].[EventSpaceEquipment] ([Name]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceEquipment_DailyRentalRate] ON [Events].[EventSpaceEquipment] ([DailyRentalRate]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceEquipment_IsIncludedInBasePrice] ON [Events].[EventSpaceEquipment] ([IsIncludedInBasePrice]);
GO
CREATE NONCLUSTERED INDEX [IX_EventSpaceEquipment_EventSpaceId_IsActive] ON [Events].[EventSpaceEquipment] ([EventSpaceId], [IsActive]) WHERE [IsDeleted] = 0;
GO

