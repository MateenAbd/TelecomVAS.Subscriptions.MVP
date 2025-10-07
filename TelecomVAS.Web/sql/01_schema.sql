SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Drop existing tables (dev convenience)
IF OBJECT_ID('dbo.DeliveryReceipts', 'U') IS NOT NULL DROP TABLE dbo.DeliveryReceipts;
IF OBJECT_ID('dbo.MessagesOutbox', 'U') IS NOT NULL DROP TABLE dbo.MessagesOutbox;
IF OBJECT_ID('dbo.Charges', 'U') IS NOT NULL DROP TABLE dbo.Charges;
IF OBJECT_ID('dbo.Subscriptions', 'U') IS NOT NULL DROP TABLE dbo.Subscriptions;
IF OBJECT_ID('dbo.Plans', 'U') IS NOT NULL DROP TABLE dbo.Plans;
IF OBJECT_ID('dbo.Subscribers', 'U') IS NOT NULL DROP TABLE dbo.Subscribers;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
GO

-- Subscribers
CREATE TABLE dbo.Subscribers
(
    Id         BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Subscribers PRIMARY KEY,
    Msisdn     NVARCHAR(20) NOT NULL,
    Status     TINYINT NOT NULL CONSTRAINT DF_Subscribers_Status DEFAULT (1),  -- 0=Inactive,1=Active,2=Blocked
    CreatedAt  DATETIME2(3) NOT NULL CONSTRAINT DF_Subscribers_CreatedAt DEFAULT (SYSUTCDATETIME()),
    Notes      NVARCHAR(200) NULL
);
GO
ALTER TABLE dbo.Subscribers
  ADD CONSTRAINT UX_Subscribers_Msisdn UNIQUE (Msisdn);
GO

-- Plans
CREATE TABLE dbo.Plans
(
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Plans PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL,
    Code        NVARCHAR(50) NULL,
    Price       DECIMAL(10,2) NOT NULL CONSTRAINT CK_Plans_Price CHECK (Price >= 0),
    PeriodDays  INT NOT NULL CONSTRAINT CK_Plans_Period CHECK (PeriodDays BETWEEN 1 AND 365),
    IsActive    BIT NOT NULL CONSTRAINT DF_Plans_IsActive DEFAULT (1),
    CreatedAt   DATETIME2(3) NOT NULL CONSTRAINT DF_Plans_CreatedAt DEFAULT (SYSUTCDATETIME())
);
GO
ALTER TABLE dbo.Plans ADD CONSTRAINT UX_Plans_Name UNIQUE (Name);
ALTER TABLE dbo.Plans ADD CONSTRAINT UX_Plans_Code UNIQUE (Code);
GO

-- Subscriptions
CREATE TABLE dbo.Subscriptions
(
    Id               BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Subscriptions PRIMARY KEY,
    SubscriberId     BIGINT NOT NULL,
    PlanId           INT NOT NULL,
    Status           TINYINT NOT NULL, -- 0=Pending,1=Active,2=Suspended,3=Cancelled
    StartDate        DATE NOT NULL,
    NextBillingDate  DATE NULL,
    EndDate          DATE NULL
);
GO
ALTER TABLE dbo.Subscriptions WITH CHECK
  ADD CONSTRAINT FK_Subscriptions_Subscribers FOREIGN KEY (SubscriberId) REFERENCES dbo.Subscribers(Id) ON DELETE CASCADE;
ALTER TABLE dbo.Subscriptions WITH CHECK
  ADD CONSTRAINT FK_Subscriptions_Plans FOREIGN KEY (PlanId) REFERENCES dbo.Plans(Id) ON DELETE CASCADE;
ALTER TABLE dbo.Subscriptions
  ADD CONSTRAINT CK_Subscriptions_Status CHECK (Status IN (0,1,2,3));
GO

-- Charges
CREATE TABLE dbo.Charges
(
    Id             BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Charges PRIMARY KEY,
    SubscriptionId BIGINT NOT NULL,
    Amount         DECIMAL(10,2) NOT NULL,
    Currency       CHAR(3) NOT NULL CONSTRAINT DF_Charges_Currency DEFAULT ('USD'),
    Status         TINYINT NOT NULL, -- 0=Pending,1=Paid,2=Failed
    AttemptCount   INT NOT NULL CONSTRAINT DF_Charges_AttemptCount DEFAULT (0),
    BillingDate    DATE NOT NULL,
    CreatedAt      DATETIME2(3) NOT NULL CONSTRAINT DF_Charges_CreatedAt DEFAULT (SYSUTCDATETIME()),
    PaidAt         DATETIME2(3) NULL,
    FailureReason  NVARCHAR(200) NULL
);
GO
ALTER TABLE dbo.Charges WITH CHECK
  ADD CONSTRAINT FK_Charges_Subscriptions FOREIGN KEY (SubscriptionId) REFERENCES dbo.Subscriptions(Id) ON DELETE CASCADE;
ALTER TABLE dbo.Charges
  ADD CONSTRAINT CK_Charges_Status CHECK (Status IN (0,1,2));
ALTER TABLE dbo.Charges
  ADD CONSTRAINT UX_Charges_Subscription_BillingDate UNIQUE (SubscriptionId, BillingDate);
GO

-- Messages Outbox
CREATE TABLE dbo.MessagesOutbox
(
    Id             BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MessagesOutbox PRIMARY KEY,
    ToMsisdn       NVARCHAR(20) NOT NULL,
    Content        NVARCHAR(480) NOT NULL,
    Status         TINYINT NOT NULL, -- 0=Queued,1=Sending,2=Sent,3=Failed,4=SentConfirmed
    Priority       TINYINT NOT NULL CONSTRAINT DF_MessagesOutbox_Priority DEFAULT (5),
    ProviderMsgId  NVARCHAR(64) NULL,
    ErrorCode      NVARCHAR(50) NULL,
    CreatedAt      DATETIME2(3) NOT NULL CONSTRAINT DF_MessagesOutbox_CreatedAt DEFAULT (SYSUTCDATETIME()),
    SentAt         DATETIME2(3) NULL,
    LastAttemptAt  DATETIME2(3) NULL,
    AttemptCount   INT NOT NULL CONSTRAINT DF_MessagesOutbox_AttemptCount DEFAULT (0),
    CorrelationId  UNIQUEIDENTIFIER NULL
);
GO
ALTER TABLE dbo.MessagesOutbox
  ADD CONSTRAINT CK_MessagesOutbox_Status CHECK (Status IN (0,1,2,3,4));
GO

-- Delivery Receipts
CREATE TABLE dbo.DeliveryReceipts
(
    Id              BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DeliveryReceipts PRIMARY KEY,
    ProviderMsgId   NVARCHAR(64) NOT NULL,
    Status          NVARCHAR(32) NOT NULL, -- DELIVRD, UNDELIV, etc.
    DeliveredAt     DATETIME2(3) NULL,
    RawPayload      NVARCHAR(MAX) NULL,
    MessageOutboxId BIGINT NULL
);
GO
ALTER TABLE dbo.DeliveryReceipts
  ADD CONSTRAINT FK_DeliveryReceipts_Outbox FOREIGN KEY (MessageOutboxId) REFERENCES dbo.MessagesOutbox(Id) ON DELETE SET NULL;
ALTER TABLE dbo.DeliveryReceipts
  ADD CONSTRAINT UX_DeliveryReceipts_ProviderMsgId UNIQUE (ProviderMsgId);
GO

-- Users (Admin UI)
CREATE TABLE dbo.Users
(
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Username     NVARCHAR(100) NOT NULL,
    PasswordHash VARBINARY(100) NULL,
    PasswordSalt VARBINARY(16) NULL,
    Role         TINYINT NOT NULL, -- 0=Admin,1=Operator
    CreatedAt    DATETIME2(3) NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSUTCDATETIME())
);
GO
ALTER TABLE dbo.Users ADD CONSTRAINT UX_Users_Username UNIQUE (Username);
ALTER TABLE dbo.Users ADD CONSTRAINT CK_Users_Role CHECK (Role IN (0,1));
GO