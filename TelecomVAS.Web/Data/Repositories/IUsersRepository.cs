using TelecomVAS.Web.Models.Domain;

namespace TelecomVAS.Web.Data.Repositories;

public interface IUsersRepository
{
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<bool> UpdatePasswordAsync(int id, byte[] hash, byte[] salt, CancellationToken ct = default);
}