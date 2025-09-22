-- Organization table - SaaS tenant management
CREATE TABLE [SaaS].[Organization] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [Name] NVARCHAR(100) NOT NULL,
    [DisplayName] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    [ContactEmail] NVARCHAR(320) NOT NULL,
    [ContactPhone] NVARCHAR(50) NULL,
    [BillingEmail] NVARCHAR(320) NULL,
    [Website] NVARCHAR(500) NULL,
    [LogoUrl] NVARCHAR(500) NULL,
    [Address] NVARCHAR(500) NULL,
    [City] NVARCHAR(100) NULL,
    [State] NVARCHAR(100) NULL,
    [Country] NVARCHAR(100) NULL,
    [PostalCode] NVARCHAR(20) NULL,
    [TimeZone] NVARCHAR(50) NOT NULL DEFAULT 'UTC',
    [Currency] NVARCHAR(3) NOT NULL DEFAULT 'USD',
    [Language] NVARCHAR(10) NOT NULL DEFAULT 'en-US',
    [Status] INT NOT NULL DEFAULT 1,
    [SubscriptionId] UNIQUEIDENTIFIER NULL,
    [TrialEndDate] DATETIME2 NULL,
    [Settings] NVARCHAR(MAX) NOT NULL DEFAULT '{}',
    [Features] NVARCHAR(MAX) NOT NULL DEFAULT '{}',
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_Organization_Subscription] FOREIGN KEY ([SubscriptionId]) REFERENCES [SaaS].[Subscription]([Id]),
    CONSTRAINT [CK_Organization_Status] CHECK ([Status] IN (0, 1, 2, 3, 4)),
    CONSTRAINT [CK_Organization_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Create unique constraint separately to avoid WHERE clause syntax issues
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Organization_Name] ON [SaaS].[Organization] ([Name]) WHERE [IsDeleted] = 0;
GO

-- Indexes for Organization table
CREATE NONCLUSTERED INDEX [IX_Organization_Status] ON [SaaS].[Organization] ([Status]);
GO
CREATE NONCLUSTERED INDEX [IX_Organization_SubscriptionId] ON [SaaS].[Organization] ([SubscriptionId]);
GO
CREATE NONCLUSTERED INDEX [IX_Organization_CreatedAt] ON [SaaS].[Organization] ([CreatedAt]);
GO
CREATE NONCLUSTERED INDEX [IX_Organization_ContactEmail] ON [SaaS].[Organization] ([ContactEmail]);
GO
CREATE NONCLUSTERED INDEX [IX_Organization_TrialEndDate] ON [SaaS].[Organization] ([TrialEndDate]) WHERE [TrialEndDate] IS NOT NULL;
GO
