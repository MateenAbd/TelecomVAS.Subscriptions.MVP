namespace TelecomVAS.Web.Models.Domain;

public enum SubscriptionStatus : byte
{
    Pending = 0,
    Active = 1,
    Suspended = 2,
    Cancelled = 3
}

public enum ChargeStatus : byte
{
    Pending = 0,
    Paid = 1,
    Failed = 2
}

public enum MessageStatus : byte
{
    Queued = 0,
    Sending = 1,
    Sent = 2,
    Failed = 3,
    SentConfirmed = 4
}

public enum SubscriberStatus : byte
{
    Inactive = 0,
    Active = 1,
    Blocked = 2
}

public enum UserRole : byte
{
    Admin = 0,
    Operator = 1
}