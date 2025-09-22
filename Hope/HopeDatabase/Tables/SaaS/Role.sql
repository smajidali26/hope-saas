-- Role table - Security roles for RBAC
CREATE TABLE [SaaS].[Role] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [Name] NVARCHAR(100) NOT NULL,
    [DisplayName] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    [IsSystemRole] BIT NOT NULL DEFAULT 0,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [SortOrder] INT NOT NULL DEFAULT 0,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [CK_Role_IsSystemRole] CHECK ([IsSystemRole] IN (0, 1)),
    CONSTRAINT [CK_Role_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_Role_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Create unique constraint separately to avoid WHERE clause syntax issues
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Role_Name] ON [SaaS].[Role] ([Name]) WHERE [IsDeleted] = 0;
GO

-- Indexes for Role table
CREATE NONCLUSTERED INDEX [IX_Role_IsSystemRole] ON [SaaS].[Role] ([IsSystemRole]);
GO
CREATE NONCLUSTERED INDEX [IX_Role_IsActive] ON [SaaS].[Role] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_Role_SortOrder] ON [SaaS].[Role] ([SortOrder]);
GO
