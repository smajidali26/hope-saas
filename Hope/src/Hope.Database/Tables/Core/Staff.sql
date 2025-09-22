-- Staff table - Hotel staff members
CREATE TABLE [Core].[Staff] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [OrganizationId] UNIQUEIDENTIFIER NOT NULL,
    [HotelId] UNIQUEIDENTIFIER NOT NULL,
    [DepartmentId] UNIQUEIDENTIFIER NOT NULL,
    [FirstName] NVARCHAR(100) NOT NULL,
    [LastName] NVARCHAR(100) NOT NULL,
    [Email] NVARCHAR(320) NOT NULL,
    [PhoneNumber] NVARCHAR(50) NULL,
    [Role] NVARCHAR(50) NOT NULL,
    [HireDate] DATE NOT NULL,
    [Salary] DECIMAL(18,2) NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [TerminationDate] DATE NULL,
    [TerminationReason] NVARCHAR(500) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    -- FIXED: Updated foreign key references to use singular table names
    CONSTRAINT [FK_Staff_Organization] FOREIGN KEY ([OrganizationId]) REFERENCES [SaaS].[Organization]([Id]),
    CONSTRAINT [FK_Staff_Hotel] FOREIGN KEY ([HotelId]) REFERENCES [Core].[Hotel]([Id]),
    CONSTRAINT [FK_Staff_Department] FOREIGN KEY ([DepartmentId]) REFERENCES [Core].[Department]([Id]),
    CONSTRAINT [CK_Staff_Role] CHECK ([Role] IN ('Manager', 'Receptionist', 'Housekeeper', 'Maintenance', 'Security', 'Concierge')),
    CONSTRAINT [CK_Staff_Salary] CHECK ([Salary] IS NULL OR [Salary] >= 0),
    CONSTRAINT [CK_Staff_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_Staff_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for Staff table
CREATE NONCLUSTERED INDEX [IX_Staff_OrganizationId] ON [Core].[Staff] ([OrganizationId]);
GO
CREATE NONCLUSTERED INDEX [IX_Staff_HotelId] ON [Core].[Staff] ([HotelId]);
GO
CREATE NONCLUSTERED INDEX [IX_Staff_DepartmentId] ON [Core].[Staff] ([DepartmentId]);
GO
CREATE NONCLUSTERED INDEX [IX_Staff_Email] ON [Core].[Staff] ([Email]);
GO
CREATE NONCLUSTERED INDEX [IX_Staff_LastName_FirstName] ON [Core].[Staff] ([LastName], [FirstName]);
GO
CREATE NONCLUSTERED INDEX [IX_Staff_Role] ON [Core].[Staff] ([Role]);
GO
CREATE NONCLUSTERED INDEX [IX_Staff_IsActive] ON [Core].[Staff] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_Staff_HireDate] ON [Core].[Staff] ([HireDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Staff_TerminationDate] ON [Core].[Staff] ([TerminationDate]) WHERE [TerminationDate] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_Staff_HotelId_IsActive] ON [Core].[Staff] ([HotelId], [IsActive]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_Staff_DepartmentId_Role] ON [Core].[Staff] ([DepartmentId], [Role]) WHERE [IsDeleted] = 0;
GO
