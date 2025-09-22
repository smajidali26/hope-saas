-- Reservation table - Hotel room reservations
CREATE TABLE [Core].[Reservation] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [OrganizationId] UNIQUEIDENTIFIER NOT NULL,
    [ReservationNumber] NVARCHAR(20) NOT NULL,
    [GuestId] UNIQUEIDENTIFIER NOT NULL,
    [RoomId] UNIQUEIDENTIFIER NOT NULL,
    [CheckInDate] DATE NOT NULL,
    [CheckOutDate] DATE NOT NULL,
    [Adults] INT NOT NULL DEFAULT 1,
    [Children] INT NOT NULL DEFAULT 0,
    [Status] INT NOT NULL DEFAULT 1,
    [RoomRate] DECIMAL(18,2) NOT NULL,
    [TotalAmount] DECIMAL(18,2) NOT NULL,
    [DepositAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [BalanceAmount] DECIMAL(18,2) NOT NULL,
    [Currency] NVARCHAR(3) NOT NULL DEFAULT 'USD',
    [BookingSource] NVARCHAR(50) NOT NULL DEFAULT 'Direct',
    [BookingReference] NVARCHAR(100) NULL,
    [SpecialRequests] NVARCHAR(1000) NULL,
    [CheckInTime] DATETIME2 NULL,
    [CheckOutTime] DATETIME2 NULL,
    [ActualCheckInDate] DATE NULL,
    [ActualCheckOutDate] DATE NULL,
    [CancellationDate] DATETIME2 NULL,
    [CancellationReason] NVARCHAR(500) NULL,
    [CancelledBy] UNIQUEIDENTIFIER NULL,
    [NoShowDate] DATETIME2 NULL,
    [CompanyName] NVARCHAR(200) NULL,
    [CorporateRate] BIT NOT NULL DEFAULT 0,
    [DiscountPercentage] DECIMAL(5,2) NOT NULL DEFAULT 0,
    [DiscountAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [TaxAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [TaxRate] DECIMAL(5,2) NOT NULL DEFAULT 0,
    [Notes] NVARCHAR(2000) NULL,
    [GuestNotes] NVARCHAR(1000) NULL,
    [InternalNotes] NVARCHAR(1000) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_Reservation_Organization] FOREIGN KEY ([OrganizationId]) REFERENCES [SaaS].[Organization]([Id]),
    CONSTRAINT [FK_Reservation_Guest] FOREIGN KEY ([GuestId]) REFERENCES [Core].[Guest]([Id]),
    CONSTRAINT [FK_Reservation_Room] FOREIGN KEY ([RoomId]) REFERENCES [Core].[Room]([Id]),
    CONSTRAINT [CK_Reservation_Status] CHECK ([Status] IN (1, 2, 3, 4, 5, 6, 7)), -- Pending, Confirmed, CheckedIn, CheckedOut, Cancelled, NoShow, Modified
    CONSTRAINT [CK_Reservation_CheckOutDate] CHECK ([CheckOutDate] > [CheckInDate]),
    CONSTRAINT [CK_Reservation_Adults] CHECK ([Adults] > 0),
    CONSTRAINT [CK_Reservation_Children] CHECK ([Children] >= 0),
    CONSTRAINT [CK_Reservation_RoomRate] CHECK ([RoomRate] >= 0),
    CONSTRAINT [CK_Reservation_TotalAmount] CHECK ([TotalAmount] >= 0),
    CONSTRAINT [CK_Reservation_DepositAmount] CHECK ([DepositAmount] >= 0),
    CONSTRAINT [CK_Reservation_BalanceAmount] CHECK ([BalanceAmount] >= 0),
    CONSTRAINT [CK_Reservation_DiscountPercentage] CHECK ([DiscountPercentage] >= 0 AND [DiscountPercentage] <= 100),
    CONSTRAINT [CK_Reservation_DiscountAmount] CHECK ([DiscountAmount] >= 0),
    CONSTRAINT [CK_Reservation_TaxAmount] CHECK ([TaxAmount] >= 0),
    CONSTRAINT [CK_Reservation_TaxRate] CHECK ([TaxRate] >= 0 AND [TaxRate] <= 100),
    CONSTRAINT [CK_Reservation_CorporateRate] CHECK ([CorporateRate] IN (0, 1)),
    CONSTRAINT [CK_Reservation_IsDeleted] CHECK ([IsDeleted] IN (0, 1)),
    );
GO

-- Indexes for Reservation table
CREATE UNIQUE NONCLUSTERED INDEX [IX_Reservation_ReservationNumber] ON [Core].[Reservation] ([ReservationNumber]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_Reservation_OrganizationId] ON [Core].[Reservation] ([OrganizationId]);
GO
CREATE NONCLUSTERED INDEX [IX_Reservation_GuestId] ON [Core].[Reservation] ([GuestId]);
GO
CREATE NONCLUSTERED INDEX [IX_Reservation_RoomId] ON [Core].[Reservation] ([RoomId]);
GO
CREATE NONCLUSTERED INDEX [IX_Reservation_Status] ON [Core].[Reservation] ([Status]);
GO
CREATE NONCLUSTERED INDEX [IX_Reservation_CheckInDate] ON [Core].[Reservation] ([CheckInDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Reservation_CheckOutDate] ON [Core].[Reservation] ([CheckOutDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Reservation_BookingSource] ON [Core].[Reservation] ([BookingSource]);
GO
CREATE NONCLUSTERED INDEX [IX_Reservation_ActualCheckInDate] ON [Core].[Reservation] ([ActualCheckInDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Reservation_ActualCheckOutDate] ON [Core].[Reservation] ([ActualCheckOutDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Reservation_CancellationDate] ON [Core].[Reservation] ([CancellationDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Reservation_CheckInDate_CheckOutDate] ON [Core].[Reservation] ([CheckInDate], [CheckOutDate]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_Reservation_RoomId_CheckInDate_CheckOutDate] ON [Core].[Reservation] ([RoomId], [CheckInDate], [CheckOutDate]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_Reservation_Status_CheckInDate] ON [Core].[Reservation] ([Status], [CheckInDate]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_Reservation_GuestId_CheckInDate] ON [Core].[Reservation] ([GuestId], [CheckInDate]) WHERE [IsDeleted] = 0;
GO

