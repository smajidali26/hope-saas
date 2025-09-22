-- GuestFeedback table - Guest feedback and review analytics
CREATE TABLE [Analytics].[GuestFeedback] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    [GuestId] UNIQUEIDENTIFIER NOT NULL,
    [ReservationId] UNIQUEIDENTIFIER NULL,
    [FeedbackDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [FeedbackType] NVARCHAR(50) NOT NULL,
    [FeedbackSource] NVARCHAR(50) NOT NULL,
    [OverallRating] INT NOT NULL,
    [ServiceRating] INT NULL,
    [RoomRating] INT NULL,
    [FoodRating] INT NULL,
    [LocationRating] INT NULL,
    [ValueRating] INT NULL,
    [CleanlinessRating] INT NULL,
    [StaffRating] INT NULL,
    [AmenitiesRating] INT NULL,
    [Comments] NVARCHAR(2000) NULL,
    [Sentiment] NVARCHAR(20) NULL,
    [SentimentScore] DECIMAL(5,2) NULL,
    [ResponseRequired] BIT NOT NULL DEFAULT 0,
    [ResponseSent] BIT NOT NULL DEFAULT 0,
    [ResponseDate] DATETIME2 NULL,
    [ResponseBy] UNIQUEIDENTIFIER NULL,
    [PublicResponse] NVARCHAR(1000) NULL,
    [InternalNotes] NVARCHAR(1000) NULL,
    [IsPublic] BIT NOT NULL DEFAULT 1,
    [IsVerified] BIT NOT NULL DEFAULT 0,
    [VerificationDate] DATETIME2 NULL,
    [Language] NVARCHAR(10) NOT NULL DEFAULT 'en-US',
    [Platform] NVARCHAR(50) NULL,
    [RecommendToFriend] BIT NULL,
    [WillReturn] BIT NULL,
    [ComplaintFlag] BIT NOT NULL DEFAULT 0,
    [ComplimentFlag] BIT NOT NULL DEFAULT 0,
    [ActionRequired] BIT NOT NULL DEFAULT 0,
    [ActionTaken] NVARCHAR(500) NULL,
    [FollowUpRequired] BIT NOT NULL DEFAULT 0,
    [FollowUpCompleted] BIT NOT NULL DEFAULT 0,
    [ImprovementAreas] NVARCHAR(500) NULL,
    [StrongPoints] NVARCHAR(500) NULL,
    [CompetitorMentions] NVARCHAR(300) NULL,
    [Keywords] NVARCHAR(500) NULL,
    [Categories] NVARCHAR(300) NULL,
    [PriorityLevel] INT NOT NULL DEFAULT 2,
    [BusinessImpact] NVARCHAR(50) NULL,
    [ReputationImpact] NVARCHAR(50) NULL,
    [TrendingTopic] BIT NOT NULL DEFAULT 0,
    [InfluencerFeedback] BIT NOT NULL DEFAULT 0,
    [MediaAttention] BIT NOT NULL DEFAULT 0,
    [ViralPotential] DECIMAL(5,2) NULL,
    [AnalyticsTags] NVARCHAR(500) NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [Notes] NVARCHAR(1000) NULL,
    
    -- Audit fields
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy] UNIQUEIDENTIFIER NULL,
    [UpdatedBy] UNIQUEIDENTIFIER NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [DeletedAt] DATETIME2 NULL,
    [DeletedBy] UNIQUEIDENTIFIER NULL,
    
    CONSTRAINT [FK_GuestFeedback_Guest] FOREIGN KEY ([GuestId]) REFERENCES [Core].[Guest]([Id]),
    CONSTRAINT [FK_GuestFeedback_Reservation] FOREIGN KEY ([ReservationId]) REFERENCES [Core].[Reservation]([Id]),
    CONSTRAINT [CK_GuestFeedback_FeedbackType] CHECK ([FeedbackType] IN ('Review', 'Survey', 'Complaint', 'Compliment', 'Suggestion', 'Testimonial')),
    CONSTRAINT [CK_GuestFeedback_FeedbackSource] CHECK ([FeedbackSource] IN ('Website', 'Email', 'Phone', 'InPerson', 'SocialMedia', 'ThirdParty', 'Mobile', 'Survey')),
    CONSTRAINT [CK_GuestFeedback_Sentiment] CHECK ([Sentiment] IS NULL OR [Sentiment] IN ('Positive', 'Negative', 'Neutral', 'Mixed')),
    CONSTRAINT [CK_GuestFeedback_BusinessImpact] CHECK ([BusinessImpact] IS NULL OR [BusinessImpact] IN ('High', 'Medium', 'Low', 'Critical')),
    CONSTRAINT [CK_GuestFeedback_ReputationImpact] CHECK ([ReputationImpact] IS NULL OR [ReputationImpact] IN ('High', 'Medium', 'Low', 'Critical')),
    CONSTRAINT [CK_GuestFeedback_OverallRating] CHECK ([OverallRating] >= 1 AND [OverallRating] <= 10),
    CONSTRAINT [CK_GuestFeedback_ServiceRating] CHECK ([ServiceRating] IS NULL OR ([ServiceRating] >= 1 AND [ServiceRating] <= 10)),
    CONSTRAINT [CK_GuestFeedback_RoomRating] CHECK ([RoomRating] IS NULL OR ([RoomRating] >= 1 AND [RoomRating] <= 10)),
    CONSTRAINT [CK_GuestFeedback_FoodRating] CHECK ([FoodRating] IS NULL OR ([FoodRating] >= 1 AND [FoodRating] <= 10)),
    CONSTRAINT [CK_GuestFeedback_LocationRating] CHECK ([LocationRating] IS NULL OR ([LocationRating] >= 1 AND [LocationRating] <= 10)),
    CONSTRAINT [CK_GuestFeedback_ValueRating] CHECK ([ValueRating] IS NULL OR ([ValueRating] >= 1 AND [ValueRating] <= 10)),
    CONSTRAINT [CK_GuestFeedback_CleanlinessRating] CHECK ([CleanlinessRating] IS NULL OR ([CleanlinessRating] >= 1 AND [CleanlinessRating] <= 10)),
    CONSTRAINT [CK_GuestFeedback_StaffRating] CHECK ([StaffRating] IS NULL OR ([StaffRating] >= 1 AND [StaffRating] <= 10)),
    CONSTRAINT [CK_GuestFeedback_AmenitiesRating] CHECK ([AmenitiesRating] IS NULL OR ([AmenitiesRating] >= 1 AND [AmenitiesRating] <= 10)),
    CONSTRAINT [CK_GuestFeedback_SentimentScore] CHECK ([SentimentScore] IS NULL OR ([SentimentScore] >= -100 AND [SentimentScore] <= 100)),
    CONSTRAINT [CK_GuestFeedback_PriorityLevel] CHECK ([PriorityLevel] >= 1 AND [PriorityLevel] <= 5),
    CONSTRAINT [CK_GuestFeedback_ViralPotential] CHECK ([ViralPotential] IS NULL OR ([ViralPotential] >= 0 AND [ViralPotential] <= 100)),
    CONSTRAINT [CK_GuestFeedback_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [CK_GuestFeedback_IsDeleted] CHECK ([IsDeleted] IN (0, 1))
);
GO

-- Indexes for GuestFeedback table
GO
CREATE NONCLUSTERED INDEX [IX_GuestFeedback_GuestId] ON [Analytics].[GuestFeedback] ([GuestId]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestFeedback_ReservationId] ON [Analytics].[GuestFeedback] ([ReservationId]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestFeedback_FeedbackDate] ON [Analytics].[GuestFeedback] ([FeedbackDate]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestFeedback_FeedbackType] ON [Analytics].[GuestFeedback] ([FeedbackType]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestFeedback_FeedbackSource] ON [Analytics].[GuestFeedback] ([FeedbackSource]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestFeedback_OverallRating] ON [Analytics].[GuestFeedback] ([OverallRating]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestFeedback_Sentiment] ON [Analytics].[GuestFeedback] ([Sentiment]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestFeedback_PriorityLevel] ON [Analytics].[GuestFeedback] ([PriorityLevel]);
GO
CREATE NONCLUSTERED INDEX [IX_GuestFeedback_IsActive] ON [Analytics].[GuestFeedback] ([IsActive]);
GO

