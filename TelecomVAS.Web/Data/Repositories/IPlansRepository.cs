using TelecomVAS.Web.Models.Domain;

namespace TelecomVAS.Web.Data.Repositories;

public interface IPlansRepository
{
    Task<int> CreateAsync(Plan plan, CancellationToken ct = default);
    Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Plan?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task<Plan?> GetByNameAsync(string name, CancellationToken ct = default);
    Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
    Task<bool> UpdateAsync(Plan plan, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<bool> SetActiveAsync(int id, bool isActive, CancellationToken ct = default);
}