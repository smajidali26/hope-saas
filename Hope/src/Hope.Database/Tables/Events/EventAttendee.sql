-- EventAttendee table - Event attendee information and management
CREATE TABLE [Events].[EventAttendee] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [EventId] UNIQUEIDENTIFIER NOT NULL,
    [AttendeeType] NVARCHAR(50) NOT NULL,
    [FirstName] NVARCHAR(100) NOT NULL,
    [LastName] NVARCHAR(100) NOT NULL,
    [Email] NVARCHAR(320) NOT NULL,
    [Phone] NVARCHAR(50) NULL,
    [Title] NVARCHAR(100) NULL,
    [Company] NVARCHAR(200) NULL,
    [Department] NVARCHAR(100) NULL,
    [RegistrationStatus] INT NOT NULL DEFAULT 1,
    [AttendanceStatus] INT NOT NULL DEFAULT 1,
    [CheckInTime] DATETIME2 NULL,
    [CheckOutTime] DATETIME2 NULL,
    [SpecialRequirements] NVARCHAR(500) NULL,
    [DietaryRestrictions] NVARCHAR(200) NULL,
    [AccessibilityNeeds] NVARCHAR(200) NULL,
    [EmergencyContactName] NVARCHAR(200) NULL,
    [EmergencyContactPhone] NVARCHAR(50) NULL,
    [RegistrationDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [ConfirmationDate] DATETIME2 NULL,
    [CancellationDate] DATETIME2 NULL,
    [CancellationReason] NVARCHAR(500) NULL,
    [InvitationSent] BIT NOT NULL DEFAULT 0,
    [InvitationSentDate] DATETIME2 NULL,
    [ReminderSent] BIT NOT NULL DEFAULT 0,
    [ReminderSentDate] DATETIME2 NULL,
    [FollowUpSent] BIT NOT NULL DEFAULT 0,
    [FollowUpSentDate] DATETIME2 NULL,
    [BadgePrinted] BIT NOT NULL DEFAULT 0,
    [BadgeNumber] NVARCHAR(50) NULL,
    [TableNumber] NVARCHAR(20) NULL,
    [SeatNumber] NVARCHAR(20) NULL,
    [VIPStatus] BIT NOT NULL DEFAULT 0,
    [GroupId] UNIQUEIDENTIFIER NULL,
    [GroupName] NVARCHAR(100) NULL,
    [RegistrationFee] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [PaymentStatus] INT NOT NULL DEFAULT 1,
    [PaymentDate] DATETIME2 NULL,
    [PaymentMethod] NVARCHAR(50) NULL,
    [PaymentReference] NVARCHAR(100) NULL,
    [CertificateRequired] BIT NOT NULL DEFAULT 0,
    [CertificateIssued] BIT NOT NULL DEFAULT 0,
    [CertificateIssuedDate] DATETIME2 NULL,
    [CertificateNumber] NVARCHAR(50) NULL,
    [EventRating] INT NULL,
    [EventFeedback] NVARCHAR(1000) NULL,
    [ContactPreferences] NVARCHAR(200) NULL,
    [MarketingConsent] BIT NOT NULL DEFAULT 0,
    [PhotoConsent] BIT NOT NULL DEFAULT 0,
    [SocialMediaConsent] BIT NOT NULL DEFAULT 0,
    [DataProcessingConsent] BIT NOT NULL DEFAULT 1,
    [Notes] NVARCHAR(1000) NULL,
    [InternalNotes] NVARCHAR(1000) NULL,
    [Source] NVARCHAR(100) NULL,
    [PromoCode] NVARCHAR(50) NULL,
    [ReferredBy] NVARCHAR(200) NULL,
    [CustomFields] NVARCHAR(MAX) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_EventAttendee_Event] FOREIGN KEY ([EventId]) REFERENCES [Events].[Event]([Id]),
    CONSTRAINT [CK_EventAttendee_AttendeeType] CHECK ([AttendeeType] IN ('Attendee', 'Speaker', 'Sponsor', 'Organizer', 'Staff', 'VIP', 'Media', 'Vendor', 'Guest', 'Other')),
    CONSTRAINT [CK_EventAttendee_RegistrationStatus] CHECK ([RegistrationStatus] IN (1, 2, 3, 4, 5)), -- Pending, Confirmed, Waitlisted, Cancelled, Declined
    CONSTRAINT [CK_EventAttendee_AttendanceStatus] CHECK ([AttendanceStatus] IN (1, 2, 3, 4)), -- Registered, CheckedIn, CheckedOut, NoShow
    CONSTRAINT [CK_EventAttendee_PaymentStatus] CHECK ([PaymentStatus] IN (1, 2, 3, 4, 5)), -- NotRequired, Pending, Paid, Refunded, Failed
    CONSTRAINT [CK_EventAttendee_RegistrationFee] CHECK ([RegistrationFee] >= 0),
    CONSTRAINT [CK_EventAttendee_EventRating] CHECK ([EventRating] IS NULL OR ([EventRating] >= 1 AND [EventRating] <= 5)),
    CONSTRAINT [CK_EventAttendee_VIPStatus] CHECK ([VIPStatus] IN (0, 1)),
    CONSTRAINT [CK_EventAttendee_InvitationSent] CHECK ([InvitationSent] IN (0, 1)),
    CONSTRAINT [CK_EventAttendee_ReminderSent] CHECK ([ReminderSent] IN (0, 1)),
    CONSTRAINT [CK_EventAttendee_FollowUpSent] CHECK ([FollowUpSent] IN (0, 1)),
    CONSTRAINT [CK_EventAttendee_BadgePrinted] CHECK ([BadgePrinted] IN (0, 1)),
    CONSTRAINT [CK_EventAttendee_CertificateRequired] CHECK ([CertificateRequired] IN (0, 1)),
    CONSTRAINT [CK_EventAttendee_CertificateIssued] CHECK ([CertificateIssued] IN (0, 1)),
    CONSTRAINT [CK_EventAttendee_MarketingConsent] CHECK ([MarketingConsent] IN (0, 1)),
    CONSTRAINT [CK_EventAttendee_PhotoConsent] CHECK ([PhotoConsent] IN (0, 1)),
    CONSTRAINT [CK_EventAttendee_SocialMediaConsent] CHECK ([SocialMediaConsent] IN (0, 1)),
    CONSTRAINT [CK_EventAttendee_DataProcessingConsent] CHECK ([DataProcessingConsent] IN (0, 1)),
    CONSTRAINT [CK_EventAttendee_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for EventAttendee table
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_EventId] ON [Events].[EventAttendee] ([EventId]);
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_AttendeeType] ON [Events].[EventAttendee] ([AttendeeType]);
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_RegistrationStatus] ON [Events].[EventAttendee] ([RegistrationStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_AttendanceStatus] ON [Events].[EventAttendee] ([AttendanceStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_Email] ON [Events].[EventAttendee] ([Email]);
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_LastName_FirstName] ON [Events].[EventAttendee] ([LastName], [FirstName]);
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_Company] ON [Events].[EventAttendee] ([Company]);
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_RegistrationDate] ON [Events].[EventAttendee] ([RegistrationDate]);
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_CheckInTime] ON [Events].[EventAttendee] ([CheckInTime]);
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_PaymentStatus] ON [Events].[EventAttendee] ([PaymentStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_VIPStatus] ON [Events].[EventAttendee] ([VIPStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_GroupId] ON [Events].[EventAttendee] ([GroupId]);
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_BadgeNumber] ON [Events].[EventAttendee] ([BadgeNumber]) WHERE [BadgeNumber] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_CertificateNumber] ON [Events].[EventAttendee] ([CertificateNumber]) WHERE [CertificateNumber] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_EventRating] ON [Events].[EventAttendee] ([EventRating]);
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_PromoCode] ON [Events].[EventAttendee] ([PromoCode]) WHERE [PromoCode] IS NOT NULL;
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_EventId_RegistrationStatus] ON [Events].[EventAttendee] ([EventId], [RegistrationStatus]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_EventId_AttendanceStatus] ON [Events].[EventAttendee] ([EventId], [AttendanceStatus]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_EventId_AttendeeType] ON [Events].[EventAttendee] ([EventId], [AttendeeType]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_EventAttendee_RegistrationStatus_RegistrationDate] ON [Events].[EventAttendee] ([RegistrationStatus], [RegistrationDate]) WHERE [IsDeleted] = 0;
GO

