-- Hotel table - Core hotel properties management
CREATE TABLE [Core].[Hotel] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [OrganizationId] UNIQUEIDENTIFIER NOT NULL,
    [Name] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    [Address] NVARCHAR(500) NOT NULL,
    [City] NVARCHAR(100) NOT NULL,
    [State] NVARCHAR(100) NULL,
    [Country] NVARCHAR(100) NOT NULL,
    [PostalCode] NVARCHAR(20) NOT NULL,
    [Phone] NVARCHAR(50) NOT NULL,
    [Email] NVARCHAR(320) NOT NULL,
    [Website] NVARCHAR(500) NULL,
    [StarRating] INT NULL,
    [CheckInTime] TIME NOT NULL DEFAULT '15:00:00',
    [CheckOutTime] TIME NOT NULL DEFAULT '11:00:00',
    [Currency] NVARCHAR(3) NOT NULL DEFAULT 'USD',
    [TimeZone] NVARCHAR(50) NOT NULL DEFAULT 'UTC',
    [Language] NVARCHAR(10) NOT NULL DEFAULT 'en-US',
    [Amenities] NVARCHAR(MAX) NULL,
    [Policies] NVARCHAR(MAX) NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [Settings] NVARCHAR(MAX) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_Hotel_Organization] FOREIGN KEY ([OrganizationId]) REFERENCES [SaaS].[Organization]([Id]),
    CONSTRAINT [CK_Hotel_StarRating] CHECK ([StarRating] IS NULL OR ([StarRating] >= 1 AND [StarRating] <= 5)),
    CONSTRAINT [CK_Hotel_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_Hotel_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for Hotel table
CREATE NONCLUSTERED INDEX [IX_Hotel_OrganizationId] ON [Core].[Hotel] ([OrganizationId]);
GO
CREATE NONCLUSTERED INDEX [IX_Hotel_IsActive] ON [Core].[Hotel] ([IsActive]);
GO
CREATE NONCLUSTERED INDEX [IX_Hotel_City] ON [Core].[Hotel] ([City]);
GO
CREATE NONCLUSTERED INDEX [IX_Hotel_Country] ON [Core].[Hotel] ([Country]);
GO
CREATE NONCLUSTERED INDEX [IX_Hotel_StarRating] ON [Core].[Hotel] ([StarRating]);
GO
CREATE NONCLUSTERED INDEX [IX_Hotel_OrganizationId_IsActive] ON [Core].[Hotel] ([OrganizationId], [IsActive]) WHERE [IsDeleted] = 0;
GO
