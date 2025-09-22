-- WorkShift table - Staff work schedules and shifts
CREATE TABLE [Core].[WorkShift] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [StaffId] UNIQUEIDENTIFIER NOT NULL,
    [DepartmentId] UNIQUEIDENTIFIER NOT NULL,
    [ShiftDate] DATE NOT NULL,
    [ShiftType] NVARCHAR(50) NOT NULL,
    [StartTime] TIME NOT NULL,
    [EndTime] TIME NOT NULL,
    [BreakDuration] INT NOT NULL DEFAULT 0,
    [Status] INT NOT NULL DEFAULT 1,
    [ActualStartTime] TIME NULL,
    [ActualEndTime] TIME NULL,
    [ActualBreakDuration] INT NULL,
    [HoursWorked] DECIMAL(4,2) NULL,
    [OvertimeHours] DECIMAL(4,2) NOT NULL DEFAULT 0,
    [HourlyRate] DECIMAL(10,2) NOT NULL DEFAULT 0,
    [OvertimeRate] DECIMAL(10,2) NOT NULL DEFAULT 0,
    [TotalPay] DECIMAL(12,2) NOT NULL DEFAULT 0,
    [Location] NVARCHAR(100) NULL,
    [Position] NVARCHAR(100) NULL,
    [SupervisorId] UNIQUEIDENTIFIER NULL,
    [Notes] NVARCHAR(1000) NULL,
    [CheckInTime] DATETIME2 NULL,
    [CheckOutTime] DATETIME2 NULL,
    [CheckInLocation] NVARCHAR(100) NULL,
    [CheckOutLocation] NVARCHAR(100) NULL,
    [IsHoliday] BIT NOT NULL DEFAULT 0,
    [HolidayMultiplier] DECIMAL(3,2) NOT NULL DEFAULT 1.0,
    [AbsenceReason] NVARCHAR(200) NULL,
    [ApprovedBy] UNIQUEIDENTIFIER NULL,
    [ApprovedAt] DATETIME2 NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_WorkShift_Staff] FOREIGN KEY ([StaffId]) REFERENCES [Core].[Staff]([Id]),
    CONSTRAINT [FK_WorkShift_Department] FOREIGN KEY ([DepartmentId]) REFERENCES [Core].[Department]([Id]),
    CONSTRAINT [FK_WorkShift_Supervisor] FOREIGN KEY ([SupervisorId]) REFERENCES [Core].[Staff]([Id]),
    CONSTRAINT [CK_WorkShift_ShiftType] CHECK ([ShiftType] IN ('Morning', 'Afternoon', 'Evening', 'Night', 'Split', 'OnCall', 'Overtime', 'Holiday')),
    CONSTRAINT [CK_WorkShift_Status] CHECK ([Status] IN (1, 2, 3, 4, 5, 6)), -- Scheduled, Started, Completed, Cancelled, NoShow, LateStart
    CONSTRAINT [CK_WorkShift_EndTime] CHECK ([EndTime] != [StartTime]),
    CONSTRAINT [CK_WorkShift_BreakDuration] CHECK ([BreakDuration] >= 0),
    CONSTRAINT [CK_WorkShift_ActualBreakDuration] CHECK ([ActualBreakDuration] IS NULL OR [ActualBreakDuration] >= 0),
    CONSTRAINT [CK_WorkShift_HoursWorked] CHECK ([HoursWorked] IS NULL OR [HoursWorked] >= 0),
    CONSTRAINT [CK_WorkShift_OvertimeHours] CHECK ([OvertimeHours] >= 0),
    CONSTRAINT [CK_WorkShift_HourlyRate] CHECK ([HourlyRate] >= 0),
    CONSTRAINT [CK_WorkShift_OvertimeRate] CHECK ([OvertimeRate] >= 0),
    CONSTRAINT [CK_WorkShift_TotalPay] CHECK ([TotalPay] >= 0),
    CONSTRAINT [CK_WorkShift_IsHoliday] CHECK ([IsHoliday] IN (0, 1)),
    CONSTRAINT [CK_WorkShift_HolidayMultiplier] CHECK ([HolidayMultiplier] >= 1.0),
    CONSTRAINT [CK_WorkShift_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for WorkShift table
GO
CREATE NONCLUSTERED INDEX [IX_WorkShift_StaffId] ON [Core].[WorkShift] ([StaffId]);
GO
CREATE NONCLUSTERED INDEX [IX_WorkShift_DepartmentId] ON [Core].[WorkShift] ([DepartmentId]);
GO
CREATE NONCLUSTERED INDEX [IX_WorkShift_ShiftDate] ON [Core].[WorkShift] ([ShiftDate]);
GO
CREATE NONCLUSTERED INDEX [IX_WorkShift_ShiftType] ON [Core].[WorkShift] ([ShiftType]);
GO
CREATE NONCLUSTERED INDEX [IX_WorkShift_Status] ON [Core].[WorkShift] ([Status]);
GO
CREATE NONCLUSTERED INDEX [IX_WorkShift_SupervisorId] ON [Core].[WorkShift] ([SupervisorId]);
GO
CREATE NONCLUSTERED INDEX [IX_WorkShift_CheckInTime] ON [Core].[WorkShift] ([CheckInTime]);
GO
CREATE NONCLUSTERED INDEX [IX_WorkShift_CheckOutTime] ON [Core].[WorkShift] ([CheckOutTime]);
GO
CREATE NONCLUSTERED INDEX [IX_WorkShift_IsHoliday] ON [Core].[WorkShift] ([IsHoliday]);
GO
CREATE NONCLUSTERED INDEX [IX_WorkShift_StaffId_ShiftDate] ON [Core].[WorkShift] ([StaffId], [ShiftDate]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_WorkShift_DepartmentId_ShiftDate] ON [Core].[WorkShift] ([DepartmentId], [ShiftDate]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_WorkShift_ShiftDate_Status] ON [Core].[WorkShift] ([ShiftDate], [Status]) WHERE [IsDeleted] = 0;
GO
CREATE NONCLUSTERED INDEX [IX_WorkShift_StaffId_Status_ShiftDate] ON [Core].[WorkShift] ([StaffId], [Status], [ShiftDate]) WHERE [IsDeleted] = 0;
GO

