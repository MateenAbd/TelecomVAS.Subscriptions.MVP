using Dapper;
using TelecomVAS.Web.Models.Domain;

namespace TelecomVAS.Web.Data.Repositories;

public sealed class SubscribersRepository : RepositoryBase, ISubscribersRepository
{
    public SubscribersRepository(IDbConnectionFactory factory) : base(factory) { }

    public async Task<long> CreateAsync(Subscriber s, CancellationToken ct = default)
    {
        const string sql = @"
INSERT INTO dbo.Subscribers (Msisdn, Status, Notes)
VALUES (@Msisdn, @Status, @Notes);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
        return await WithConnectionAsync(conn => conn.ExecuteScalarAsync<long>(sql, s), ct);
    }

    public Task<Subscriber?> GetByIdAsync(long id, CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryFirstOrDefaultAsync<Subscriber>("SELECT TOP 1 * FROM dbo.Subscribers WHERE Id=@Id;", new { Id = id }), ct);

    public Task<Subscriber?> GetByMsisdnAsync(string msisdn, CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryFirstOrDefaultAsync<Subscriber>("SELECT TOP 1 * FROM dbo.Subscribers WHERE Msisdn=@Msisdn;", new { Msisdn = msisdn }), ct);

    public async Task<(IEnumerable<Subscriber> Items, int Total)> SearchAsync(string? msisdnPrefix, int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var offset = (page - 1) * pageSize;

        var where = string.IsNullOrWhiteSpace(msisdnPrefix) ? "" : "WHERE Msisdn LIKE @Like";
        var sql = $@"
SELECT * FROM dbo.Subscribers {where}
ORDER BY CreatedAt DESC
OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

SELECT COUNT(1) FROM dbo.Subscribers {where};";

        return await WithConnectionAsync(async conn =>
        {
            using var multi = await conn.QueryMultipleAsync(sql, new { Like = (msisdnPrefix ?? "") + "%", Offset = offset, PageSize = pageSize });
            var items = await multi.ReadAsync<Subscriber>();
            var total = await multi.ReadSingleAsync<int>();
            return (items, total);
        }, ct);
    }

    public async Task<bool> UpdateAsync(Subscriber s, CancellationToken ct = default)
    {
        const string sql = "UPDATE dbo.Subscribers SET Msisdn=@Msisdn, Status=@Status, Notes=@Notes WHERE Id=@Id;";
        var rows = await WithConnectionAsync(conn => conn.ExecuteAsync(sql, s), ct);
        return rows > 0;
    }
}