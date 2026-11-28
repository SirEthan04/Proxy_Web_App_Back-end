using BodeGo.API.Operations.Domain.Model.Aggregates;
using BodeGo.API.Operations.Domain.Model.Entities;
namespace BodeGo.API.Operations.Domain.Repositories;
public interface IOperationsRepository
{
    Task<IReadOnlyList<InventoryMovement>> ListMovementsAsync(CancellationToken ct);
    Task<IReadOnlyList<Waste>> ListWastesAsync(CancellationToken ct);
    Task<InventoryCount?> FindCountAsync(Guid id, CancellationToken ct);
    void Add(Waste waste, IReadOnlyList<InventoryMovement> movements);
    Task<Waste?> FindWasteAsync(Guid id, CancellationToken ct);
    Task<BodeGo.API.Operations.Domain.Model.Queries.InventoryCountPage> ListCountsAsync(BodeGo.API.Operations.Domain.Model.Queries.GetInventoryCountsQuery query, CancellationToken ct);
    Task<InventoryMovement?> FindMovementAsync(Guid id, CancellationToken ct);
    void Add(InventoryCount count);
}
