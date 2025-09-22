-- Room table - Individual hotel rooms
CREATE TABLE [Core].[Room] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [HotelId] UNIQUEIDENTIFIER NOT NULL,
    [RoomTypeId] UNIQUEIDENTIFIER NOT NULL,
    [RoomNumber] NVARCHAR(20) NOT NULL,
    [Floor] INT NULL,
    [Building] NVARCHAR(50) NULL,
    [Status] INT NOT NULL DEFAULT 1,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [Notes] NVARCHAR(1000) NULL,
    [LastCleanedAt] DATETIME2 NULL,
    [LastMaintenanceAt] DATETIME2 NULL,
    [NextMaintenanceAt] DATETIME2 NULL,
    [Features] NVARCHAR(MAX) NULL,
    [Condition] NVARCHAR(50) NOT NULL DEFAULT 'Good',
    [AccessibilityFeatures] NVARCHAR(500) NULL,
    [ConnectingRooms] NVARCHAR(200) NULL,
    [ViewType] NVARCHAR(100) NULL,
    [IsSmokingAllowed] BIT NOT NULL DEFAULT 0,
    [WifiPassword] NVARCHAR(100) NULL,
    [SafeCode] NVARCHAR(20) NULL,
    [KeyCardNumber] NVARCHAR(50) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_Room_Hotel] FOREIGN KEY ([HotelId]) REFERENCES [Core].[Hotel]([Id]),
    CONSTRAINT [FK_Room_RoomType] FOREIGN KEY ([RoomTypeId]) REFERENCES [Core].[RoomType]([Id]),
    CONSTRAINT [CK_Room_Status] CHECK ([Status] IN (1, 2, 3, 4, 5)), -- Available, Occupied, OutOfOrder, Maintenance, Dirty
    CONSTRAINT [CK_Room_Condition] CHECK ([Condition] IN ('Excellent', 'Good', 'Fair', 'Poor', 'NeedsRenovation')),
    CONSTRAINT [CK_Room_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_Room_IsSmokingAllowed] CHECK ([IsSmokingAllowed] IN (0, 1)),
    CONSTRAINT [CK_Room_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Create unique constraint separately to avoid WHERE clause syntax issues
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Room_HotelId_RoomNumber] ON [Core].[Room] ([HotelId], [RoomNumber]) WHERE [IsDeleted] = 0;
GO

-- Indexes for Room table
CREATE NONCLUSTERED INDEX [IX_Room_HotelId] ON [Core].[Room] ([HotelId]);
GO
CREATE NONCLUSTERED INDEX [IX_Room_RoomTypeId] ON [Core].[Room] ([RoomTypeId]);
GO
CREATE NONCLUSTERED INDEX [IX_Room_Status] ON [Core].[Room] ([Status]);
GO
CREATE NONCLUSTERED INDEX [IX_Room_IsActive] ON [Core].[Room] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_Room_Floor] ON [Core].[Room] ([Floor]);
GO
CREATE NONCLUSTERED INDEX [IX_Room_Building] ON [Core].[Room] ([Building]);
GO
CREATE NONCLUSTERED INDEX [IX_Room_Condition] ON [Core].[Room] ([Condition]);
GO
CREATE NONCLUSTERED INDEX [IX_Room_LastCleanedAt] ON [Core].[Room] ([LastCleanedAt]);
GO
CREATE NONCLUSTERED INDEX [IX_Room_HotelId_Status_IsActive] ON [Core].[Room] ([HotelId], [Status], [IsActive]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_Room_RoomTypeId_Status] ON [Core].[Room] ([RoomTypeId], [Status]) WHERE [IsDeleted] = 0;
GO
