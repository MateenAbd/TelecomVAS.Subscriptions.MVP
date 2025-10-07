using TelecomVAS.Web.Models.Domain;

namespace TelecomVAS.Web.Data.Repositories;

public interface IDeliveryReceiptsRepository
{
    Task<long> UpsertAsync(DeliveryReceipt dr, CancellationToken ct = default);
}