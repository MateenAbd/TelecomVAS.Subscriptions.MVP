using Dapper;
using Microsoft.Data.SqlClient;
using TelecomVAS.Web.Models.Domain;

namespace TelecomVAS.Web.Data.Repositories;

public sealed class DeliveryReceiptsRepository : RepositoryBase, IDeliveryReceiptsRepository
{
    public DeliveryReceiptsRepository(IDbConnectionFactory factory) : base(factory) { }

    public async Task<long> UpsertAsync(DeliveryReceipt dr, CancellationToken ct = default)
    {
        const string insertSql = @"
INSERT INTO dbo.DeliveryReceipts (ProviderMsgId, Status, DeliveredAt, RawPayload, MessageOutboxId)
VALUES (@ProviderMsgId, @Status, @DeliveredAt, @RawPayload, @MessageOutboxId);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
        try
        {
            return await WithConnectionAsync(conn => conn.ExecuteScalarAsync<long>(insertSql, dr), ct);
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            const string updateSql = @"
UPDATE dbo.DeliveryReceipts
   SET Status=@Status, DeliveredAt=@DeliveredAt, RawPayload=@RawPayload, MessageOutboxId=@MessageOutboxId
 WHERE ProviderMsgId=@ProviderMsgId;
SELECT Id FROM dbo.DeliveryReceipts WHERE ProviderMsgId=@ProviderMsgId;";
            return await WithConnectionAsync(conn => conn.ExecuteScalarAsync<long>(updateSql, dr), ct);
        }
    }
}