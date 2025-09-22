-- GuestPreference table - Guest preferences and special requirements
CREATE TABLE [Core].[GuestPreference] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [GuestId] UNIQUEIDENTIFIER NOT NULL,
    [PreferenceType] NVARCHAR(50) NOT NULL,
    [PreferenceValue] NVARCHAR(500) NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    [Priority] INT NOT NULL DEFAULT 1,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [DateAdded] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [LastUsed] DATETIME2 NULL,
    [UsageCount] INT NOT NULL DEFAULT 0,
    [Notes] NVARCHAR(500) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_GuestPreference_Guest] FOREIGN KEY ([GuestId]) REFERENCES [Core].[Guest]([Id]),
    CONSTRAINT [CK_GuestPreference_PreferenceType] CHECK ([PreferenceType] IN ('RoomType', 'BedType', 'Floor', 'View', 'Smoking', 'Accessibility', 'Temperature', 'Amenities', 'DietaryRestrictions', 'ServicePreferences', 'CommunicationMethod', 'Other')),
    CONSTRAINT [CK_GuestPreference_Priority] CHECK ([Priority] >= 1 AND [Priority] <= 5),
    CONSTRAINT [CK_GuestPreference_UsageCount] CHECK ([UsageCount] >= 0),
    CONSTRAINT [CK_GuestPreference_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_GuestPreference_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for GuestPreference table
GO
CREATE NONCLUSTERED INDEX [IX_GuestPreference_GuestId] ON [Core].[GuestPreference] ([GuestId]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestPreference_PreferenceType] ON [Core].[GuestPreference] ([PreferenceType]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestPreference_IsActive] ON [Core].[GuestPreference] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestPreference_Priority] ON [Core].[GuestPreference] ([Priority]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestPreference_LastUsed] ON [Core].[GuestPreference] ([LastUsed]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestPreference_UsageCount] ON [Core].[GuestPreference] ([UsageCount]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestPreference_GuestId_PreferenceType] ON [Core].[GuestPreference] ([GuestId], [PreferenceType]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_GuestPreference_GuestId_IsActive_Priority] ON [Core].[GuestPreference] ([GuestId], [IsActive], [Priority]) WHERE [IsDeleted] = 0;
GO

