using Dapper;
using TelecomVAS.Web.Models.Domain;

namespace TelecomVAS.Web.Data.Repositories;

public sealed class ChargesRepository : RepositoryBase, IChargesRepository
{
    public ChargesRepository(IDbConnectionFactory factory) : base(factory) { }

    public Task<Charge?> GetByIdAsync(long id, CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryFirstOrDefaultAsync<Charge>("SELECT TOP 1 * FROM dbo.Charges WHERE Id=@Id;", new { Id = id }), ct);

    public Task<IEnumerable<Charge>> GetBySubscriptionAsync(long subscriptionId, CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryAsync<Charge>("SELECT * FROM dbo.Charges WHERE SubscriptionId=@SubscriptionId ORDER BY CreatedAt DESC;", new { SubscriptionId = subscriptionId }), ct);

    public Task<IEnumerable<Charge>> GetPendingForDateAsync(DateTime billingDateUtc, CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryAsync<Charge>(
            "SELECT * FROM dbo.Charges WHERE Status=0 AND BillingDate = CAST(@Date AS DATE);", new { Date = billingDateUtc }), ct);

    public async Task<bool> MarkPaidAsync(long chargeId, DateTime paidAtUtc, CancellationToken ct = default)
    {
        var rows = await WithConnectionAsync(conn => conn.ExecuteAsync("UPDATE dbo.Charges SET Status=1, PaidAt=@PaidAt WHERE Id=@Id;", new { Id = chargeId, PaidAt = paidAtUtc }), ct);
        return rows > 0;
    }

    public async Task<bool> MarkFailedAsync(long chargeId, string? reason, CancellationToken ct = default)
    {
        var rows = await WithConnectionAsync(conn => conn.ExecuteAsync("UPDATE dbo.Charges SET Status=2, FailureReason=@Reason WHERE Id=@Id;", new { Id = chargeId, Reason = reason }), ct);
        return rows > 0;
    }

    public async Task<bool> IncrementAttemptAsync(long chargeId, CancellationToken ct = default)
    {
        var rows = await WithConnectionAsync(conn => conn.ExecuteAsync("UPDATE dbo.Charges SET AttemptCount = AttemptCount + 1 WHERE Id=@Id;", new { Id = chargeId }), ct);
        return rows > 0;
    }
}