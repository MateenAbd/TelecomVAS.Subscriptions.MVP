using TelecomVAS.Web.Models.Domain;

namespace TelecomVAS.Web.Data.Repositories;

public interface IOutboxRepository
{
    Task<long> EnqueueAsync(MessageOutbox msg, CancellationToken ct = default);
    Task<IEnumerable<MessageOutbox>> DequeueAsync(int batchSize, DateTime nowUtc, CancellationToken ct = default);
    Task<MessageOutbox?> GetByIdAsync(long id, CancellationToken ct = default);
    Task<MessageOutbox?> GetByProviderMsgIdAsync(string providerMsgId, CancellationToken ct = default);
    Task<bool> MarkSentAsync(long id, string providerMsgId, DateTime sentAtUtc, CancellationToken ct = default);
    Task<bool> MarkFailedAsync(long id, string? errorCode, CancellationToken ct = default);
    Task<bool> MarkSentConfirmedByProviderIdAsync(string providerMsgId, DateTime deliveredAtUtc, CancellationToken ct = default);
    Task<bool> RequeueAsync(long id, CancellationToken ct = default);
    Task<(IEnumerable<MessageOutbox> Items, int Total)> QueryAsync(int page, int pageSize, int? status = null, CancellationToken ct = default);
}