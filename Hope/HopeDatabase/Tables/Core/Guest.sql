-- Guest table - Guest information and profiles
CREATE TABLE [Core].[Guest] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [OrganizationId] UNIQUEIDENTIFIER NOT NULL,
    [FirstName] NVARCHAR(100) NOT NULL,
    [LastName] NVARCHAR(100) NOT NULL,
    [Email] NVARCHAR(320) NOT NULL,
    [Phone] NVARCHAR(50) NULL,
    [DateOfBirth] DATE NULL,
    [Gender] NVARCHAR(20) NULL,
    [Nationality] NVARCHAR(100) NULL,
    [PassportNumber] NVARCHAR(50) NULL,
    [IdentificationNumber] NVARCHAR(50) NULL,
    [IdentificationType] NVARCHAR(50) NULL,
    [Address] NVARCHAR(500) NULL,
    [City] NVARCHAR(100) NULL,
    [State] NVARCHAR(100) NULL,
    [Country] NVARCHAR(100) NULL,
    [PostalCode] NVARCHAR(20) NULL,
    [EmergencyContactName] NVARCHAR(200) NULL,
    [EmergencyContactPhone] NVARCHAR(50) NULL,
    [LoyaltyLevel] NVARCHAR(20) NOT NULL DEFAULT 'Standard',
    [LoyaltyPoints] INT NOT NULL DEFAULT 0,
    [TotalStays] INT NOT NULL DEFAULT 0,
    [TotalSpent] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [LastStayDate] DATE NULL,
    [PreferredLanguage] NVARCHAR(10) NOT NULL DEFAULT 'en-US',
    [Notes] NVARCHAR(2000) NULL,
    [IsVIP] BIT NOT NULL DEFAULT 0,
    [IsBlacklisted] BIT NOT NULL DEFAULT 0,
    [BlacklistReason] NVARCHAR(500) NULL,
    [MarketingConsent] BIT NOT NULL DEFAULT 1,
    [CommunicationPreferences] NVARCHAR(MAX) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_Guest_Organization] FOREIGN KEY ([OrganizationId]) REFERENCES [SaaS].[Organization]([Id]),
    CONSTRAINT [CK_Guest_Gender] CHECK ([Gender] IS NULL OR [Gender] IN ('Male', 'Female', 'Other', 'PreferNotToSay')),
    CONSTRAINT [CK_Guest_LoyaltyLevel] CHECK ([LoyaltyLevel] IN ('Standard', 'Bronze', 'Silver', 'Gold', 'Platinum')),
    CONSTRAINT [CK_Guest_LoyaltyPoints] CHECK ([LoyaltyPoints] >= 0),
    CONSTRAINT [CK_Guest_TotalStays] CHECK ([TotalStays] >= 0),
    CONSTRAINT [CK_Guest_TotalSpent] CHECK ([TotalSpent] >= 0),
    CONSTRAINT [CK_Guest_IsVIP] CHECK ([IsVIP] IN (0, 1)),
    CONSTRAINT [CK_Guest_IsBlacklisted] CHECK ([IsBlacklisted] IN (0, 1)),
    CONSTRAINT [CK_Guest_MarketingConsent] CHECK ([MarketingConsent] IN (0, 1)),
    CONSTRAINT [CK_Guest_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Create unique constraint separately to avoid WHERE clause syntax issues
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Guest_OrganizationId_Email] ON [Core].[Guest] ([OrganizationId], [Email]) WHERE [IsDeleted] = 0;
GO

-- Indexes for Guest table
CREATE NONCLUSTERED INDEX [IX_Guest_OrganizationId] ON [Core].[Guest] ([OrganizationId]);
GO
CREATE NONCLUSTERED INDEX [IX_Guest_LastName_FirstName] ON [Core].[Guest] ([LastName], [FirstName]);
GO
CREATE NONCLUSTERED INDEX [IX_Guest_Phone] ON [Core].[Guest] ([Phone]);
GO
CREATE NONCLUSTERED INDEX [IX_Guest_LoyaltyLevel] ON [Core].[Guest] ([LoyaltyLevel]);
GO
CREATE NONCLUSTERED INDEX [IX_Guest_LoyaltyPoints] ON [Core].[Guest] ([LoyaltyPoints]);
GO
CREATE NONCLUSTERED INDEX [IX_Guest_TotalStays] ON [Core].[Guest] ([TotalStays]);
GO
CREATE NONCLUSTERED INDEX [IX_Guest_IsVIP] ON [Core].[Guest] ([IsVIP]);
GO
CREATE NONCLUSTERED INDEX [IX_Guest_IsBlacklisted] ON [Core].[Guest] ([IsBlacklisted]);
GO
CREATE NONCLUSTERED INDEX [IX_Guest_LastStayDate] ON [Core].[Guest] ([LastStayDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Guest_PassportNumber] ON [Core].[Guest] ([PassportNumber]) WHERE [PassportNumber] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_Guest_IdentificationNumber] ON [Core].[Guest] ([IdentificationNumber]) WHERE [IdentificationNumber] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_Guest_OrganizationId_LoyaltyLevel] ON [Core].[Guest] ([OrganizationId], [LoyaltyLevel]) WHERE [IsDeleted] = 0;
GO
