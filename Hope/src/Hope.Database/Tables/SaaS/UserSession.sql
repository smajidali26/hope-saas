-- UserSession table - User login sessions tracking
CREATE TABLE [SaaS].[UserSession] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [SessionToken] NVARCHAR(MAX) NOT NULL,
    [IpAddress] NVARCHAR(45) NOT NULL,
    [UserAgent] NVARCHAR(1000) NULL,
    [StartedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [LastActivityAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [ExpiresAt] DATETIME2 NOT NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [EndedAt] DATETIME2 NULL,
    [EndReason] NVARCHAR(100) NULL,
    [Location] NVARCHAR(200) NULL,
    [DeviceType] NVARCHAR(50) NULL,
    [RefreshTokenId] UNIQUEIDENTIFIER NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_UserSession_User] FOREIGN KEY ([UserId]) REFERENCES [SaaS].[User]([Id]),
    CONSTRAINT [FK_UserSession_RefreshToken] FOREIGN KEY ([RefreshTokenId]) REFERENCES [SaaS].[RefreshToken]([Id]),
    CONSTRAINT [CK_UserSession_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_UserSession_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for UserSession table
CREATE NONCLUSTERED INDEX [IX_UserSession_UserId] ON [SaaS].[UserSession] ([UserId]);
GO
CREATE NONCLUSTERED INDEX [IX_UserSession_IsActive] ON [SaaS].[UserSession] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_UserSession_ExpiresAt] ON [SaaS].[UserSession] ([ExpiresAt]);
GO
CREATE NONCLUSTERED INDEX [IX_UserSession_LastActivityAt] ON [SaaS].[UserSession] ([LastActivityAt]);
GO
CREATE NONCLUSTERED INDEX [IX_UserSession_UserId_IsActive] ON [SaaS].[UserSession] ([UserId], [IsActive]) WHERE [IsDeleted] = 0;
GO
