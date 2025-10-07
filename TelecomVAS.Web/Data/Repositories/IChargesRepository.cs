using TelecomVAS.Web.Models.Domain;

namespace TelecomVAS.Web.Data.Repositories;

public interface IChargesRepository
{
    Task<Charge?> GetByIdAsync(long id, CancellationToken ct = default);
    Task<IEnumerable<Charge>> GetBySubscriptionAsync(long subscriptionId, CancellationToken ct = default);
    Task<IEnumerable<Charge>> GetPendingForDateAsync(DateTime billingDateUtc, CancellationToken ct = default);
    Task<bool> MarkPaidAsync(long chargeId, DateTime paidAtUtc, CancellationToken ct = default);
    Task<bool> MarkFailedAsync(long chargeId, string? reason, CancellationToken ct = default);
    Task<bool> IncrementAttemptAsync(long chargeId, CancellationToken ct = default);
}