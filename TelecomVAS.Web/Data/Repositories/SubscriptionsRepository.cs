using Dapper;
using TelecomVAS.Web.Models.Domain;

namespace TelecomVAS.Web.Data.Repositories;

public sealed class SubscriptionsRepository : RepositoryBase, ISubscriptionsRepository
{
    public SubscriptionsRepository(IDbConnectionFactory factory) : base(factory) { }

    public async Task<long> CreateAsync(Subscription s, CancellationToken ct = default)
    {
        const string sql = @"
INSERT INTO dbo.Subscriptions (SubscriberId, PlanId, Status, StartDate, NextBillingDate, EndDate)
VALUES (@SubscriberId, @PlanId, @Status, CAST(@StartDate AS DATE), CAST(@NextBillingDate AS DATE), CAST(@EndDate AS DATE));
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
        return await WithConnectionAsync(conn => conn.ExecuteScalarAsync<long>(sql, new
        {
            s.SubscriberId,
            s.PlanId,
            s.Status,
            s.StartDate,
            s.NextBillingDate,
            s.EndDate
        }), ct);
    }

    public Task<Subscription?> GetByIdAsync(long id, CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryFirstOrDefaultAsync<Subscription>("SELECT TOP 1 * FROM dbo.Subscriptions WHERE Id=@Id;", new { Id = id }), ct);

    public Task<Subscription?> GetBySubscriberAndPlanAsync(long subscriberId, int planId, CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryFirstOrDefaultAsync<Subscription>(
            "SELECT TOP 1 * FROM dbo.Subscriptions WHERE SubscriberId=@SubscriberId AND PlanId=@PlanId AND Status IN (0,1,2) ORDER BY Id DESC;",
            new { SubscriberId = subscriberId, PlanId = planId }), ct);

    public Task<IEnumerable<Subscription>> GetBySubscriberAsync(long subscriberId, CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryAsync<Subscription>(
            "SELECT * FROM dbo.Subscriptions WHERE SubscriberId=@SubscriberId ORDER BY StartDate DESC, Id DESC;", new { SubscriberId = subscriberId }), ct);

    public async Task<bool> SetStatusAsync(long id, SubscriptionStatus status, DateTime? endDateUtc = null, CancellationToken ct = default)
    {
        const string sql = "UPDATE dbo.Subscriptions SET Status=@Status, EndDate=CAST(@EndDate AS DATE) WHERE Id=@Id;";
        var rows = await WithConnectionAsync(conn => conn.ExecuteAsync(sql, new { Id = id, Status = status, EndDate = endDateUtc }), ct);
        return rows > 0;
    }

    public async Task<bool> UpdateNextBillingDateAsync(long id, DateTime? nextBillingDateUtc, CancellationToken ct = default)
    {
        const string sql = "UPDATE dbo.Subscriptions SET NextBillingDate = CAST(@NextBillingDate AS DATE) WHERE Id=@Id;";
        var rows = await WithConnectionAsync(conn => conn.ExecuteAsync(sql, new { Id = id, NextBillingDate = nextBillingDateUtc }), ct);
        return rows > 0;
    }

    public Task<IEnumerable<Subscription>> GetDueActiveAsync(DateTime runDateUtc, CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryAsync<Subscription>(
            "SELECT * FROM dbo.Subscriptions WHERE Status=1 AND NextBillingDate IS NOT NULL AND NextBillingDate <= CAST(@RunDate AS DATE);",
            new { RunDate = runDateUtc }), ct);
}