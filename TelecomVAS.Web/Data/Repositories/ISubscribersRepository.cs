using TelecomVAS.Web.Models.Domain;

namespace TelecomVAS.Web.Data.Repositories;

public interface ISubscribersRepository
{
    Task<long> CreateAsync(Subscriber s, CancellationToken ct = default);
    Task<Subscriber?> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Subscriber?> GetByMsisdnAsync(string msisdn, CancellationToken ct = default);
    Task<(IEnumerable<Subscriber> Items, int Total)> SearchAsync(string? msisdnPrefix, int page, int pageSize, CancellationToken ct = default);
    Task<bool> UpdateAsync(Subscriber s, CancellationToken ct = default);
}