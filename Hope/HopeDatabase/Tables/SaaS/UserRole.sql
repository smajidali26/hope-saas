-- UserRole table - Many-to-many relationship between users and roles
CREATE TABLE [SaaS].[UserRole] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [RoleId] UNIQUEIDENTIFIER NOT NULL,
    [ExpiresAt] DATETIME2 NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_UserRole_User] FOREIGN KEY ([UserId]) REFERENCES [SaaS].[User]([Id]),
    CONSTRAINT [FK_UserRole_Role] FOREIGN KEY ([RoleId]) REFERENCES [SaaS].[Role]([Id]),
    CONSTRAINT [CK_UserRole_IsDeleted] CHECK ([IsDeleted] IN (0, 1)),
    );
GO

-- Indexes for UserRole table
CREATE UNIQUE NONCLUSTERED INDEX [IX_UserRole_UserId_RoleId] ON [SaaS].[UserRole] ([UserId], [RoleId]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_UserRole_UserId] ON [SaaS].[UserRole] ([UserId]);
GO
CREATE NONCLUSTERED INDEX [IX_UserRole_RoleId] ON [SaaS].[UserRole] ([RoleId]);
GO
CREATE NONCLUSTERED INDEX [IX_UserRole_ExpiresAt] ON [SaaS].[UserRole] ([ExpiresAt]);
GO

