SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Prevent two Active subscriptions for same (SubscriberId, PlanId)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Sub_UniqueActive' AND object_id = OBJECT_ID('dbo.Subscriptions'))
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_Sub_UniqueActive
        ON dbo.Subscriptions(SubscriberId, PlanId)
        WHERE Status = 1; -- Active
END
GO

-- Subscriptions due selection
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Sub_NextBillingDate_Status' AND object_id = OBJECT_ID('dbo.Subscriptions'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Sub_NextBillingDate_Status
        ON dbo.Subscriptions(NextBillingDate, Status);
END
GO

-- Outbox performance
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Outbox_Status_CreatedAt' AND object_id = OBJECT_ID('dbo.MessagesOutbox'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Outbox_Status_CreatedAt
        ON dbo.MessagesOutbox(Status, CreatedAt);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Outbox_ProviderMsgId' AND object_id = OBJECT_ID('dbo.MessagesOutbox'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Outbox_ProviderMsgId
        ON dbo.MessagesOutbox(ProviderMsgId);
END
GO