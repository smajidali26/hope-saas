-- Event table - Event bookings and management
CREATE TABLE [Events].[Event] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [EventSpaceId] UNIQUEIDENTIFIER NOT NULL,
    [EventNumber] NVARCHAR(20) NOT NULL,
    [Name] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(2000) NULL,
    [EventType] NVARCHAR(50) NOT NULL,
    [Status] INT NOT NULL DEFAULT 1,
    [StartDateTime] DATETIME2 NOT NULL,
    [EndDateTime] DATETIME2 NOT NULL,
    [SetupStartTime] DATETIME2 NULL,
    [CleanupEndTime] DATETIME2 NULL,
    [ExpectedAttendees] INT NOT NULL,
    [ActualAttendees] INT NULL,
    [ContactName] NVARCHAR(200) NOT NULL,
    [ContactEmail] NVARCHAR(320) NOT NULL,
    [ContactPhone] NVARCHAR(50) NOT NULL,
    [Organization] NVARCHAR(200) NULL,
    [BookingSource] NVARCHAR(50) NOT NULL DEFAULT 'Direct',
    [BookingReference] NVARCHAR(100) NULL,
    [TotalAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [DepositAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [BalanceAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [Currency] NVARCHAR(3) NOT NULL DEFAULT 'USD',
    [PaymentStatus] INT NOT NULL DEFAULT 1,
    [PaymentTerms] NVARCHAR(500) NULL,
    [CancellationDate] DATETIME2 NULL,
    [CancellationReason] NVARCHAR(500) NULL,
    [CancelledBy] UNIQUEIDENTIFIER NULL,
    [RefundAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [SetupType] NVARCHAR(50) NULL,
    [SetupRequirements] NVARCHAR(2000) NULL,
    [CateringRequired] BIT NOT NULL DEFAULT 0,
    [CateringType] NVARCHAR(50) NULL,
    [MenuRequirements] NVARCHAR(1000) NULL,
    [SpecialDietaryRequirements] NVARCHAR(500) NULL,
    [EquipmentRequired] NVARCHAR(MAX) NULL,
    [TechnicalRequirements] NVARCHAR(2000) NULL,
    [SecurityRequired] BIT NOT NULL DEFAULT 0,
    [SecurityRequirements] NVARCHAR(500) NULL,
    [ParkingRequired] BIT NOT NULL DEFAULT 0,
    [ParkingSpaces] INT NULL,
    [AccessibilityRequirements] NVARCHAR(500) NULL,
    [SpecialInstructions] NVARCHAR(2000) NULL,
    [InternalNotes] NVARCHAR(2000) NULL,
    [RoomLayout] NVARCHAR(50) NULL,
    [DecorRequirements] NVARCHAR(1000) NULL,
    [MusicLicenseRequired] BIT NOT NULL DEFAULT 0,
    [AlcoholLicenseRequired] BIT NOT NULL DEFAULT 0,
    [InsuranceRequired] BIT NOT NULL DEFAULT 0,
    [ContractSigned] BIT NOT NULL DEFAULT 0,
    [ContractSignedDate] DATE NULL,
    [EventCoordinator] UNIQUEIDENTIFIER NULL,
    [AssignedStaff] NVARCHAR(MAX) NULL,
    [VendorContacts] NVARCHAR(MAX) NULL,
    [EmergencyContacts] NVARCHAR(MAX) NULL,
    [PostEventReport] NVARCHAR(MAX) NULL,
    [CustomerFeedback] NVARCHAR(1000) NULL,
    [CustomerRating] INT NULL,
    [InternalRating] INT NULL,
    [PhotosVideos] NVARCHAR(MAX) NULL,
    [MarketingConsent] BIT NOT NULL DEFAULT 0,
    [SocialMediaConsent] BIT NOT NULL DEFAULT 0,
    [IsRecurring] BIT NOT NULL DEFAULT 0,
    [RecurrencePattern] NVARCHAR(200) NULL,
    [SeriesId] UNIQUEIDENTIFIER NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_Event_EventSpace] FOREIGN KEY ([EventSpaceId]) REFERENCES [Events].[EventSpace]([Id]),
    CONSTRAINT [FK_Event_EventCoordinator] FOREIGN KEY ([EventCoordinator]) REFERENCES [Core].[Staff]([Id]),
    CONSTRAINT [FK_Event_Series] FOREIGN KEY ([SeriesId]) REFERENCES [Events].[Event]([Id]),
    CONSTRAINT [CK_Event_EventType] CHECK ([EventType] IN ('Conference', 'Meeting', 'Wedding', 'Reception', 'Birthday', 'Anniversary', 'Corporate', 'Training', 'Workshop', 'Exhibition', 'Gala', 'Fundraiser', 'Launch', 'Ceremony', 'Social', 'Other')),
    CONSTRAINT [CK_Event_Status] CHECK ([Status] IN (1, 2, 3, 4, 5, 6, 7, 8)), -- Inquiry, Tentative, Confirmed, InProgress, Completed, Cancelled, Postponed, NoShow
    CONSTRAINT [CK_Event_PaymentStatus] CHECK ([PaymentStatus] IN (1, 2, 3, 4, 5)), -- Pending, PartialPaid, FullyPaid, Refunded, Overdue
    CONSTRAINT [CK_Event_EndDateTime] CHECK ([EndDateTime] > [StartDateTime]),
    CONSTRAINT [CK_Event_ExpectedAttendees] CHECK ([ExpectedAttendees] > 0),
    CONSTRAINT [CK_Event_ActualAttendees] CHECK ([ActualAttendees] IS NULL OR [ActualAttendees] >= 0),
    CONSTRAINT [CK_Event_TotalAmount] CHECK ([TotalAmount] >= 0),
    CONSTRAINT [CK_Event_DepositAmount] CHECK ([DepositAmount] >= 0),
    CONSTRAINT [CK_Event_BalanceAmount] CHECK ([BalanceAmount] >= 0),
    CONSTRAINT [CK_Event_RefundAmount] CHECK ([RefundAmount] >= 0),
    CONSTRAINT [CK_Event_ParkingSpaces] CHECK ([ParkingSpaces] IS NULL OR [ParkingSpaces] >= 0),
    CONSTRAINT [CK_Event_CustomerRating] CHECK ([CustomerRating] IS NULL OR ([CustomerRating] >= 1 AND [CustomerRating] <= 5)),
    CONSTRAINT [CK_Event_InternalRating] CHECK ([InternalRating] IS NULL OR ([InternalRating] >= 1 AND [InternalRating] <= 5)),
    CONSTRAINT [CK_Event_CateringRequired] CHECK ([CateringRequired] IN (0, 1)),
    CONSTRAINT [CK_Event_SecurityRequired] CHECK ([SecurityRequired] IN (0, 1)),
    CONSTRAINT [CK_Event_ParkingRequired] CHECK ([ParkingRequired] IN (0, 1)),
    CONSTRAINT [CK_Event_MusicLicenseRequired] CHECK ([MusicLicenseRequired] IN (0, 1)),
    CONSTRAINT [CK_Event_AlcoholLicenseRequired] CHECK ([AlcoholLicenseRequired] IN (0, 1)),
    CONSTRAINT [CK_Event_InsuranceRequired] CHECK ([InsuranceRequired] IN (0, 1)),
    CONSTRAINT [CK_Event_ContractSigned] CHECK ([ContractSigned] IN (0, 1)),
    CONSTRAINT [CK_Event_MarketingConsent] CHECK ([MarketingConsent] IN (0, 1)),
    CONSTRAINT [CK_Event_SocialMediaConsent] CHECK ([SocialMediaConsent] IN (0, 1)),
    CONSTRAINT [CK_Event_IsRecurring] CHECK ([IsRecurring] IN (0, 1)),
    CONSTRAINT [CK_Event_IsDeleted] CHECK ([IsDeleted] IN (0, 1)),
    );
GO

-- Indexes for Event table
CREATE UNIQUE NONCLUSTERED INDEX [IX_Event_EventNumber] ON [Events].[Event] ([EventNumber]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_Event_EventSpaceId] ON [Events].[Event] ([EventSpaceId]);
GO
CREATE NONCLUSTERED INDEX [IX_Event_EventType] ON [Events].[Event] ([EventType]);
GO
CREATE NONCLUSTERED INDEX [IX_Event_Status] ON [Events].[Event] ([Status]);
GO
CREATE NONCLUSTERED INDEX [IX_Event_StartDateTime] ON [Events].[Event] ([StartDateTime]);
GO
CREATE NONCLUSTERED INDEX [IX_Event_EndDateTime] ON [Events].[Event] ([EndDateTime]);
GO
CREATE NONCLUSTERED INDEX [IX_Event_PaymentStatus] ON [Events].[Event] ([PaymentStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_Event_ContactEmail] ON [Events].[Event] ([ContactEmail]);
GO
CREATE NONCLUSTERED INDEX [IX_Event_BookingSource] ON [Events].[Event] ([BookingSource]);
GO
CREATE NONCLUSTERED INDEX [IX_Event_EventCoordinator] ON [Events].[Event] ([EventCoordinator]);
GO
CREATE NONCLUSTERED INDEX [IX_Event_CustomerRating] ON [Events].[Event] ([CustomerRating]);
GO
CREATE NONCLUSTERED INDEX [IX_Event_IsRecurring] ON [Events].[Event] ([IsRecurring]);
GO
CREATE NONCLUSTERED INDEX [IX_Event_SeriesId] ON [Events].[Event] ([SeriesId]);
GO
CREATE NONCLUSTERED INDEX [IX_Event_CancellationDate] ON [Events].[Event] ([CancellationDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Event_ContractSignedDate] ON [Events].[Event] ([ContractSignedDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Event_EventSpaceId_StartDateTime] ON [Events].[Event] ([EventSpaceId], [StartDateTime]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_Event_Status_StartDateTime] ON [Events].[Event] ([Status], [StartDateTime]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_Event_StartDateTime_EndDateTime] ON [Events].[Event] ([StartDateTime], [EndDateTime]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_Event_EventType_StartDateTime] ON [Events].[Event] ([EventType], [StartDateTime]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_Event_PaymentStatus_StartDateTime] ON [Events].[Event] ([PaymentStatus], [StartDateTime]) WHERE [IsDeleted] = 0;
GO

