using Dapper;
using TelecomVAS.Web.Models.Domain;

namespace TelecomVAS.Web.Data.Repositories;

public sealed class PlansRepository : RepositoryBase, IPlansRepository
{
    public PlansRepository(IDbConnectionFactory factory) : base(factory) { }

    public Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryAsync<Plan>("SELECT * FROM dbo.Plans ORDER BY Name ASC;"), ct);

    public Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryFirstOrDefaultAsync<Plan>("SELECT TOP 1 * FROM dbo.Plans WHERE Id=@Id;", new { Id = id }), ct);

    public Task<Plan?> GetByCodeAsync(string code, CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryFirstOrDefaultAsync<Plan>("SELECT TOP 1 * FROM dbo.Plans WHERE Code=@Code;", new { Code = code }), ct);

    public Task<Plan?> GetByNameAsync(string name, CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryFirstOrDefaultAsync<Plan>("SELECT TOP 1 * FROM dbo.Plans WHERE Name=@Name;", new { Name = name }), ct);

    public async Task<int> CreateAsync(Plan plan, CancellationToken ct = default)
    {
        const string sql = @"
INSERT INTO dbo.Plans (Name, Code, Price, PeriodDays, IsActive)
VALUES (@Name, @Code, @Price, @PeriodDays, @IsActive);
SELECT CAST(SCOPE_IDENTITY() AS INT);";
        return await WithConnectionAsync(conn => conn.ExecuteScalarAsync<int>(sql, plan), ct);
    }

    public async Task<bool> UpdateAsync(Plan plan, CancellationToken ct = default)
    {
        const string sql = @"
UPDATE dbo.Plans SET Name=@Name, Code=@Code, Price=@Price, PeriodDays=@PeriodDays, IsActive=@IsActive
WHERE Id=@Id;";
        var rows = await WithConnectionAsync(conn => conn.ExecuteAsync(sql, plan), ct);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var rows = await WithConnectionAsync(conn => conn.ExecuteAsync("DELETE FROM dbo.Plans WHERE Id=@Id;", new { Id = id }), ct);
        return rows > 0;
    }

    public async Task<bool> SetActiveAsync(int id, bool isActive, CancellationToken ct = default)
    {
        var rows = await WithConnectionAsync(conn => conn.ExecuteAsync("UPDATE dbo.Plans SET IsActive=@IsActive WHERE Id=@Id;", new { Id = id, IsActive = isActive }), ct);
        return rows > 0;
    }
}