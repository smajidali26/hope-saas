-- RolePermission table - Many-to-many relationship between roles and permissions
CREATE TABLE [SaaS].[RolePermission] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [RoleId] UNIQUEIDENTIFIER NOT NULL,
    [PermissionId] UNIQUEIDENTIFIER NOT NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_RolePermission_Role] FOREIGN KEY ([RoleId]) REFERENCES [SaaS].[Role]([Id]),
    CONSTRAINT [FK_RolePermission_Permission] FOREIGN KEY ([PermissionId]) REFERENCES [SaaS].[Permission]([Id]),
    CONSTRAINT [CK_RolePermission_IsDeleted] CHECK ([IsDeleted] IN (0, 1)),
    );
GO

-- Indexes for RolePermission table
CREATE UNIQUE NONCLUSTERED INDEX [IX_RolePermission_RoleId_PermissionId] ON [SaaS].[RolePermission] ([RoleId], [PermissionId]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_RolePermission_RoleId] ON [SaaS].[RolePermission] ([RoleId]);
GO
CREATE NONCLUSTERED INDEX [IX_RolePermission_PermissionId] ON [SaaS].[RolePermission] ([PermissionId]);
GO

