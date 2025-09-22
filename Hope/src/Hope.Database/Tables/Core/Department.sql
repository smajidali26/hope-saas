-- Department table - Hotel organizational departments
CREATE TABLE [Core].[Department] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [HotelId] UNIQUEIDENTIFIER NOT NULL,
    [Name] NVARCHAR(100) NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    [ManagerId] UNIQUEIDENTIFIER NULL,
    [ParentDepartmentId] UNIQUEIDENTIFIER NULL,
    [CostCenter] NVARCHAR(50) NULL,
    [Budget] DECIMAL(18,2) NULL,
    [Location] NVARCHAR(200) NULL,
    [Phone] NVARCHAR(50) NULL,
    [Email] NVARCHAR(320) NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [SortOrder] INT NOT NULL DEFAULT 0,
    [OperatingHours] NVARCHAR(500) NULL,
    [ResponsibilityAreas] NVARCHAR(MAX) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_Department_Hotel] FOREIGN KEY ([HotelId]) REFERENCES [Core].[Hotel]([Id]),
    CONSTRAINT [FK_Department_Manager] FOREIGN KEY ([ManagerId]) REFERENCES [Core].[Staff]([Id]),
    CONSTRAINT [FK_Department_ParentDepartment] FOREIGN KEY ([ParentDepartmentId]) REFERENCES [Core].[Department]([Id]),
    CONSTRAINT [CK_Department_Budget] CHECK ([Budget] IS NULL OR [Budget] >= 0),
    CONSTRAINT [CK_Department_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_Department_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Create unique constraint separately to avoid WHERE clause syntax issues
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Department_HotelId_Name] ON [Core].[Department] ([HotelId], [Name]) WHERE [IsDeleted] = 0;
GO

-- Indexes for Department table
CREATE NONCLUSTERED INDEX [IX_Department_HotelId] ON [Core].[Department] ([HotelId]);
GO
CREATE NONCLUSTERED INDEX [IX_Department_ManagerId] ON [Core].[Department] ([ManagerId]);
GO
CREATE NONCLUSTERED INDEX [IX_Department_ParentDepartmentId] ON [Core].[Department] ([ParentDepartmentId]);
GO
CREATE NONCLUSTERED INDEX [IX_Department_IsActive] ON [Core].[Department] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_Department_CostCenter] ON [Core].[Department] ([CostCenter]);
GO
CREATE NONCLUSTERED INDEX [IX_Department_SortOrder] ON [Core].[Department] ([SortOrder]);
GO
CREATE NONCLUSTERED INDEX [IX_Department_HotelId_IsActive_SortOrder] ON [Core].[Department] ([HotelId], [IsActive], [SortOrder]) WHERE [IsDeleted] = 0;
GO
