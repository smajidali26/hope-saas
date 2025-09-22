-- Permission table - Security permissions for RBAC
CREATE TABLE [SaaS].[Permission] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [Name] NVARCHAR(100) NOT NULL,
    [DisplayName] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    [Category] NVARCHAR(50) NOT NULL,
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
    
    CONSTRAINT [CK_Permission_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_Permission_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Create unique constraint separately to avoid WHERE clause syntax issues
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Permission_Name] ON [SaaS].[Permission] ([Name]) WHERE [IsDeleted] = 0;
GO

-- Indexes for Permission table
CREATE NONCLUSTERED INDEX [IX_Permission_Category] ON [SaaS].[Permission] ([Category]);
GO
CREATE NONCLUSTERED INDEX [IX_Permission_IsActive] ON [SaaS].[Permission] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_Permission_SortOrder] ON [SaaS].[Permission] ([SortOrder]);
GO
CREATE NONCLUSTERED INDEX [IX_Permission_Category_SortOrder] ON [SaaS].[Permission] ([Category], [SortOrder]) WHERE [IsDeleted] = 0;
GO
