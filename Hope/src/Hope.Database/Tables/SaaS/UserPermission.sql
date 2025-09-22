-- UserPermission table - Direct permissions assigned to users
CREATE TABLE [SaaS].[UserPermission] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [PermissionId] UNIQUEIDENTIFIER NOT NULL,
    [IsGranted] BIT NOT NULL DEFAULT 1,
    [ExpiresAt] DATETIME2 NULL,
    [Reason] NVARCHAR(500) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_UserPermission_User] FOREIGN KEY ([UserId]) REFERENCES [SaaS].[User]([Id]),
    CONSTRAINT [FK_UserPermission_Permission] FOREIGN KEY ([PermissionId]) REFERENCES [SaaS].[Permission]([Id]),
    CONSTRAINT [CK_UserPermission_IsGranted] CHECK ([IsGranted] IN (0, 1)),
    CONSTRAINT [CK_UserPermission_IsDeleted] CHECK ([IsDeleted] IN (0, 1)),
    );
GO

-- Indexes for UserPermission table
CREATE UNIQUE NONCLUSTERED INDEX [IX_UserPermission_UserId_PermissionId] ON [SaaS].[UserPermission] ([UserId], [PermissionId]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_UserPermission_UserId] ON [SaaS].[UserPermission] ([UserId]);
GO
CREATE NONCLUSTERED INDEX [IX_UserPermission_PermissionId] ON [SaaS].[UserPermission] ([PermissionId]);
GO
CREATE NONCLUSTERED INDEX [IX_UserPermission_IsGranted] ON [SaaS].[UserPermission] ([IsGranted]);
GO
CREATE NONCLUSTERED INDEX [IX_UserPermission_ExpiresAt] ON [SaaS].[UserPermission] ([ExpiresAt]);
GO

