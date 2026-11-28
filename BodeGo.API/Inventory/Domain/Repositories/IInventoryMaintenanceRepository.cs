using BodeGo.API.Inventory.Domain.Model.Entities;
namespace BodeGo.API.Inventory.Domain.Repositories;
public interface IInventoryMaintenanceRepository
{
    Task<Category?> LoadCategory(Guid id, CancellationToken ct);
    Task<bool> DuplicateCategory(Guid id, string name, CancellationToken ct);
    Task Save(CancellationToken ct);
}
