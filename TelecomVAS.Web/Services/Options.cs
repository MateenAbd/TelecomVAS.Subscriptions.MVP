namespace TelecomVAS.Web.Services;

public sealed class OutboxOptions
{
    public int RatePerMinute { get; set; } = 60;
    public int MaxAttempts { get; set; } = 3;
}

public sealed class BillingOptions
{
    public int IntervalSeconds { get; set; } = 60;
    public int MaxAttempts { get; set; } = 3;
}