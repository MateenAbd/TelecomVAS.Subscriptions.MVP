using Dapper;
using TelecomVAS.Web.Models.Domain;

namespace TelecomVAS.Web.Data.Repositories;

public sealed class OutboxRepository : RepositoryBase, IOutboxRepository
{
    public OutboxRepository(IDbConnectionFactory factory) : base(factory) { }

    public async Task<long> EnqueueAsync(MessageOutbox msg, CancellationToken ct = default)
    {
        const string sql = @"
INSERT INTO dbo.MessagesOutbox (ToMsisdn, Content, Status, Priority, CorrelationId)
VALUES (@ToMsisdn, @Content, @Status, @Priority, @CorrelationId);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
        return await WithConnectionAsync(conn => conn.ExecuteScalarAsync<long>(sql, new
        {
            msg.ToMsisdn,
            msg.Content,
            msg.Status,
            msg.Priority,
            msg.CorrelationId
        }), ct);
    }

    public Task<IEnumerable<MessageOutbox>> DequeueAsync(int batchSize, DateTime nowUtc, CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryAsync<MessageOutbox>(
            "dbo.usp_Outbox_Dequeue",
            new { BatchSize = batchSize, Now = nowUtc },
            commandType: System.Data.CommandType.StoredProcedure), ct);

    public Task<MessageOutbox?> GetByIdAsync(long id, CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryFirstOrDefaultAsync<MessageOutbox>("SELECT TOP 1 * FROM dbo.MessagesOutbox WHERE Id=@Id;", new { Id = id }), ct);

    public Task<MessageOutbox?> GetByProviderMsgIdAsync(string providerMsgId, CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryFirstOrDefaultAsync<MessageOutbox>("SELECT TOP 1 * FROM dbo.MessagesOutbox WHERE ProviderMsgId=@ProviderMsgId;", new { ProviderMsgId = providerMsgId }), ct);

    public async Task<bool> MarkSentAsync(long id, string providerMsgId, DateTime sentAtUtc, CancellationToken ct = default)
    {
        const string sql = @"
UPDATE dbo.MessagesOutbox
   SET Status=2, ProviderMsgId=@ProviderMsgId, SentAt=@SentAt
 WHERE Id=@Id AND Status=1;";
        var rows = await WithConnectionAsync(conn => conn.ExecuteAsync(sql, new { Id = id, ProviderMsgId = providerMsgId, SentAt = sentAtUtc }), ct);
        return rows > 0;
    }

    public async Task<bool> MarkFailedAsync(long id, string? errorCode, CancellationToken ct = default)
    {
        const string sql = @"
UPDATE dbo.MessagesOutbox
   SET Status=3, ErrorCode=@ErrorCode, AttemptCount = AttemptCount + 1, LastAttemptAt = SYSUTCDATETIME()
 WHERE Id=@Id;";
        var rows = await WithConnectionAsync(conn => conn.ExecuteAsync(sql, new { Id = id, ErrorCode = errorCode }), ct);
        return rows > 0;
    }

    public async Task<bool> RequeueAsync(long id, CancellationToken ct = default)
    {
        const string sql = @"
UPDATE dbo.MessagesOutbox
   SET Status=0, LastAttemptAt = SYSUTCDATETIME(), AttemptCount = AttemptCount + 1
 WHERE Id=@Id;";
        var rows = await WithConnectionAsync(conn => conn.ExecuteAsync(sql, new { Id = id }), ct);
        return rows > 0;
    }

    public async Task<bool> MarkSentConfirmedByProviderIdAsync(string providerMsgId, DateTime deliveredAtUtc, CancellationToken ct = default)
    {
        // We don't store DeliveredAt in outbox for MVP; just set status
        const string sql = @"UPDATE dbo.MessagesOutbox SET Status=4 WHERE ProviderMsgId=@ProviderMsgId AND Status IN (2,4);";
        var rows = await WithConnectionAsync(conn => conn.ExecuteAsync(sql, new { ProviderMsgId = providerMsgId }), ct);
        return rows > 0;
    }

    public async Task<(IEnumerable<MessageOutbox> Items, int Total)> QueryAsync(int page, int pageSize, int? status = null, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var offset = (page - 1) * pageSize;

        var where = status.HasValue ? "WHERE Status=@Status" : "";

        var sql = $@"
SELECT * FROM dbo.MessagesOutbox {where}
ORDER BY CreatedAt DESC
OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

SELECT COUNT(1) FROM dbo.MessagesOutbox {where};";

        return await WithConnectionAsync(async conn =>
        {
            using var multi = await conn.QueryMultipleAsync(sql, new { Status = status, Offset = offset, PageSize = pageSize });
            var items = await multi.ReadAsync<MessageOutbox>();
            var total = await multi.ReadSingleAsync<int>();
            return (items, total);
        }, ct);
    }
}