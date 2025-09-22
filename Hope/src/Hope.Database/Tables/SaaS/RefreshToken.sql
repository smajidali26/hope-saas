-- RefreshToken table - JWT refresh tokens for authentication
CREATE TABLE [SaaS].[RefreshToken] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [Token] NVARCHAR(255) NOT NULL,
    [ExpiresAt] DATETIME2 NOT NULL,
    [IsRevoked] BIT NOT NULL DEFAULT 0,
    [RevokedReason] NVARCHAR(500) NULL,
    [RevokedAt] DATETIME2 NULL,
    [RevokedByUserId] UNIQUEIDENTIFIER NULL,
    [ReplacedByToken] NVARCHAR(255) NULL,
    [IpAddress] NVARCHAR(45) NOT NULL,
    [UserAgent] NVARCHAR(500) NOT NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_RefreshToken_User] FOREIGN KEY ([UserId]) REFERENCES [SaaS].[User]([Id]),
    CONSTRAINT [FK_RefreshToken_RevokedByUser] FOREIGN KEY ([RevokedByUserId]) REFERENCES [SaaS].[User]([Id]),
    CONSTRAINT [CK_RefreshToken_IsRevoked] CHECK ([IsRevoked] IN (0, 1)),
    CONSTRAINT [CK_RefreshToken_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for RefreshToken table
CREATE UNIQUE NONCLUSTERED INDEX [UQ_RefreshToken_Token] ON [SaaS].[RefreshToken] ([Token]);
GO
CREATE NONCLUSTERED INDEX [IX_RefreshToken_UserId] ON [SaaS].[RefreshToken] ([UserId]);
GO
CREATE NONCLUSTERED INDEX [IX_RefreshToken_ExpiresAt] ON [SaaS].[RefreshToken] ([ExpiresAt]);
GO
CREATE NONCLUSTERED INDEX [IX_RefreshToken_IsRevoked] ON [SaaS].[RefreshToken] ([IsRevoked]);
GO
CREATE NONCLUSTERED INDEX [IX_RefreshToken_RevokedAt] ON [SaaS].[RefreshToken] ([RevokedAt]) WHERE [RevokedAt] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_RefreshToken_RevokedByUserId] ON [SaaS].[RefreshToken] ([RevokedByUserId]) WHERE [RevokedByUserId] IS NOT NULL;
GO

