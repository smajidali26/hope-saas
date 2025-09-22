-- User table - User accounts within organizations
CREATE TABLE [SaaS].[User] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [OrganizationId] UNIQUEIDENTIFIER NOT NULL,
    [Email] NVARCHAR(320) NOT NULL,
    [PasswordHash] NVARCHAR(255) NOT NULL,
    [FirstName] NVARCHAR(100) NOT NULL,
    [LastName] NVARCHAR(100) NOT NULL,
    [PhoneNumber] NVARCHAR(50) NULL,
    [Status] INT NOT NULL DEFAULT 1,
    [EmailConfirmed] BIT NOT NULL DEFAULT 0,
    [EmailConfirmationToken] NVARCHAR(255) NULL,
    [PasswordResetToken] NVARCHAR(255) NULL,
    [PasswordResetTokenExpires] DATETIME2 NULL,
    [LastLoginAt] DATETIME2 NULL,
    [LoginAttempts] INT NOT NULL DEFAULT 0,
    [LockedOutUntil] DATETIME2 NULL,
    [TwoFactorEnabled] BIT NOT NULL DEFAULT 0,
    [TwoFactorSecret] NVARCHAR(255) NULL,
    [TimeZone] NVARCHAR(50) NOT NULL DEFAULT 'UTC',
    [Language] NVARCHAR(10) NOT NULL DEFAULT 'en-US',
    [Avatar] NVARCHAR(500) NULL,
    [Preferences] NVARCHAR(MAX) NULL,
    [PasswordChangedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_User_Organization] FOREIGN KEY ([OrganizationId]) REFERENCES [SaaS].[Organization]([Id]),
    CONSTRAINT [CK_User_Status] CHECK ([Status] IN (0, 1, 2, 3)),
    CONSTRAINT [CK_User_EmailConfirmed] CHECK ([EmailConfirmed] IN (0, 1)),
    CONSTRAINT [CK_User_TwoFactorEnabled] CHECK ([TwoFactorEnabled] IN (0, 1)),
    CONSTRAINT [CK_User_LoginAttempts] CHECK ([LoginAttempts] >= 0),
    CONSTRAINT [CK_User_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Create unique constraint separately to avoid WHERE clause syntax issues
CREATE UNIQUE NONCLUSTERED INDEX [UQ_User_Email] ON [SaaS].[User] ([Email]) WHERE [IsDeleted] = 0;
GO

-- Indexes for User table
CREATE NONCLUSTERED INDEX [IX_User_OrganizationId] ON [SaaS].[User] ([OrganizationId]);
GO
CREATE NONCLUSTERED INDEX [IX_User_Status] ON [SaaS].[User] ([Status]);
GO
CREATE NONCLUSTERED INDEX [IX_User_LastLoginAt] ON [SaaS].[User] ([LastLoginAt]);
GO
CREATE NONCLUSTERED INDEX [IX_User_EmailConfirmed] ON [SaaS].[User] ([EmailConfirmed]);
GO
CREATE NONCLUSTERED INDEX [IX_User_OrganizationId_Status] ON [SaaS].[User] ([OrganizationId], [Status]) WHERE [IsDeleted] = 0;
GO
