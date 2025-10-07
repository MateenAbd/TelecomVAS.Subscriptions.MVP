using Dapper;
using TelecomVAS.Web.Models.Domain;

namespace TelecomVAS.Web.Data.Repositories;

public sealed class UsersRepository : RepositoryBase, IUsersRepository
{
    public UsersRepository(IDbConnectionFactory factory) : base(factory) { }

    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
        => WithConnectionAsync(conn => conn.QueryFirstOrDefaultAsync<User>("SELECT TOP 1 * FROM dbo.Users WHERE Username=@Username;", new { Username = username }), ct);

    public async Task<bool> UpdatePasswordAsync(int id, byte[] hash, byte[] salt, CancellationToken ct = default)
    {
        var rows = await WithConnectionAsync(conn => conn.ExecuteAsync("UPDATE dbo.Users SET PasswordHash=@Hash, PasswordSalt=@Salt WHERE Id=@Id;", new { Id = id, Hash = hash, Salt = salt }), ct);
        return rows > 0;
    }
}