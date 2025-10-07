SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Plans
IF NOT EXISTS (SELECT 1 FROM dbo.Plans WHERE Code = 'DAILY')
BEGIN
    INSERT INTO dbo.Plans (Name, Code, Price, PeriodDays, IsActive)
    VALUES (N'DAILY', N'DAILY', 0.50, 1, 1);
END
IF NOT EXISTS (SELECT 1 FROM dbo.Plans WHERE Code = 'WEEKLY')
BEGIN
    INSERT INTO dbo.Plans (Name, Code, Price, PeriodDays, IsActive)
    VALUES (N'WEEKLY', N'WEEKLY', 2.99, 7, 1);
END
GO

-- Admin user (bootstrap; password set on first login to Admin@123)
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'admin')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, Role)
    VALUES (N'admin', CAST(0x AS VARBINARY(100)), CAST(0x AS VARBINARY(16)), 0);
END
GO

-- Demo Subscribers
IF NOT EXISTS (SELECT 1 FROM dbo.Subscribers WHERE Msisdn = N'+233555000111')
    INSERT INTO dbo.Subscribers (Msisdn, Status, Notes) VALUES (N'+233555000111', 1, N'Demo 1');

IF NOT EXISTS (SELECT 1 FROM dbo.Subscribers WHERE Msisdn = N'+233555000222')
    INSERT INTO dbo.Subscribers (Msisdn, Status, Notes) VALUES (N'+233555000222', 1, N'Demo 2');
GO

-- Demo Subscription for DAILY plan (due today)
DECLARE @SubId BIGINT, @PlanDaily INT;
SELECT @SubId = Id FROM dbo.Subscribers WHERE Msisdn = N'+233555000111';
SELECT @PlanDaily = Id FROM dbo.Plans WHERE Code = 'DAILY';

IF @SubId IS NOT NULL AND @PlanDaily IS NOT NULL
AND NOT EXISTS (SELECT 1 FROM dbo.Subscriptions WHERE SubscriberId=@SubId AND PlanId=@PlanDaily AND Status=1)
BEGIN
    INSERT INTO dbo.Subscriptions (SubscriberId, PlanId, Status, StartDate, NextBillingDate)
    VALUES (@SubId, @PlanDaily, 1, CAST(SYSUTCDATETIME() AS DATE), CAST(SYSUTCDATETIME() AS DATE));
END
GO

-- Seed a queued message (welcome)
IF NOT EXISTS (SELECT 1 FROM dbo.MessagesOutbox WHERE ToMsisdn = N'+233555000111' AND Content LIKE N'%Welcome%')
BEGIN
    INSERT INTO dbo.MessagesOutbox (ToMsisdn, Content, Status, Priority, CorrelationId)
    VALUES (N'+233555000111', N'Welcome to DAILY plan!', 0, 5, NEWID());
END
GO