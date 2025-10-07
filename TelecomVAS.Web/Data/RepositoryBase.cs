using System.Data;

namespace TelecomVAS.Web.Data;

public abstract class RepositoryBase
{
    protected readonly IDbConnectionFactory Factory;

    protected RepositoryBase(IDbConnectionFactory factory) => Factory = factory;

    protected async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> action, CancellationToken ct = default)
    {
        await using var conn = await Factory.CreateOpenConnectionAsync(ct);
        return await action(conn);
    }

    protected async Task WithConnectionAsync(Func<IDbConnection, Task> action, CancellationToken ct = default)
    {
        await using var conn = await Factory.CreateOpenConnectionAsync(ct);
        await action(conn);
    }
}