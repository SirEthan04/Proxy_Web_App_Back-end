using BodeGo.API.Operations.Domain.Model.Aggregates;
namespace BodeGo.API.Operations.Domain.Repositories;
public interface IReconciliationRepository
{
    Task<InventoryReconciliation?> FindByCount(Guid id, CancellationToken ct);
    void Add(InventoryReconciliation reconciliation);
}