using BodeGo.API.Operations.Domain.Model.Aggregates;
using BodeGo.API.Operations.Domain.Model.Commands;
using BodeGo.API.Inventory.Domain.Model.Aggregates;
using BodeGo.API.Operations.Domain.Model.Entities;
namespace BodeGo.API.Operations.Application.Services;
public interface IReconciliationService
{
    Task<ReconciliationRegistration> Handle(ReconcileInventoryCountCommand command, CancellationToken ct);
}
public record ReconciliationRegistration(InventoryReconciliation Reconciliation, bool Replayed);
public interface IReconciliationSession
{
    Task<T> Execute<T>(Func<Task<T>> action, CancellationToken ct);
    Task<InventoryCount?> LockCount(Guid id, CancellationToken ct);
    Task<Product?> LockProduct(Guid id, CancellationToken ct);
    Task<bool> IsActiveUser(Guid id, CancellationToken ct);
    void AddMovements(IReadOnlyList<InventoryMovement> movements);
}