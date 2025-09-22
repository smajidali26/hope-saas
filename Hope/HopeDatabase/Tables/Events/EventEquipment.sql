-- EventEquipment table - Equipment used in events
CREATE TABLE [Events].[EventEquipment] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [EventId] UNIQUEIDENTIFIER NOT NULL,
    [EventSpaceEquipmentId] UNIQUEIDENTIFIER NOT NULL,
    [EquipmentName] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    [Quantity] INT NOT NULL DEFAULT 1,
    [RentalCost] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [Status] NVARCHAR(20) NOT NULL DEFAULT 'Reserved',
    [DeliveredAt] DATETIME2 NULL,
    [PickedUpAt] DATETIME2 NULL,
    [Condition] NVARCHAR(200) NULL,
    [Notes] NVARCHAR(1000) NULL,
    [RequiresSetup] BIT NOT NULL DEFAULT 0,
    [RequiresTechnician] BIT NOT NULL DEFAULT 0,
    [TechnicianNotes] NVARCHAR(1000) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    -- FIXED: Updated foreign key reference to use singular table name
    CONSTRAINT [FK_EventEquipment_Event] FOREIGN KEY ([EventId]) REFERENCES [Events].[Event]([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_EventEquipment_EventSpaceEquipment] FOREIGN KEY ([EventSpaceEquipmentId]) REFERENCES [Events].[EventSpaceEquipment]([Id]),
    CONSTRAINT [CK_EventEquipment_Status] CHECK ([Status] IN ('Reserved', 'Delivered', 'Setup', 'InUse', 'TeardownComplete', 'PickedUp', 'Returned', 'Damaged', 'Lost')),
    CONSTRAINT [CK_EventEquipment_Quantity] CHECK ([Quantity] > 0),
    CONSTRAINT [CK_EventEquipment_RentalCost] CHECK ([RentalCost] >= 0),
    CONSTRAINT [CK_EventEquipment_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for EventEquipment table
GO
CREATE NONCLUSTERED INDEX [IX_EventEquipment_EventId] ON [Events].[EventEquipment] ([EventId]);
GO
CREATE NONCLUSTERED INDEX [IX_EventEquipment_EventSpaceEquipmentId] ON [Events].[EventEquipment] ([EventSpaceEquipmentId]);
GO
CREATE NONCLUSTERED INDEX [IX_EventEquipment_Status] ON [Events].[EventEquipment] ([Status]);
GO
CREATE NONCLUSTERED INDEX [IX_EventEquipment_EquipmentName] ON [Events].[EventEquipment] ([EquipmentName]);
GO
CREATE NONCLUSTERED INDEX [IX_EventEquipment_RentalCost] ON [Events].[EventEquipment] ([RentalCost]);
GO
CREATE NONCLUSTERED INDEX [IX_EventEquipment_EventId_Status] ON [Events].[EventEquipment] ([EventId], [Status]) WHERE [IsDeleted] = 0;
GO

