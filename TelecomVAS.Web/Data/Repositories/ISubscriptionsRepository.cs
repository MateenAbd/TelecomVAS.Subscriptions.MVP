using TelecomVAS.Web.Models.Domain;

namespace TelecomVAS.Web.Data.Repositories;

public interface ISubscriptionsRepository
{
    Task<long> CreateAsync(Subscription s, CancellationToken ct = default);
    Task<Subscription?> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Subscription?> GetBySubscriberAndPlanAsync(long subscriberId, int planId, CancellationToken ct = default);
    Task<IEnumerable<Subscription>> GetBySubscriberAsync(long subscriberId, CancellationToken ct = default);
    Task<bool> SetStatusAsync(long id, SubscriptionStatus status, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<bool> UpdateNextBillingDateAsync(long id, DateTime? nextBillingDateUtc, CancellationToken ct = default);
    Task<IEnumerable<Subscription>> GetDueActiveAsync(DateTime runDateUtc, CancellationToken ct = default);
}