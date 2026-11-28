using BodeGo.API.Operations.Domain.Model.Queries;
using BodeGo.API.Operations.Domain.Model.Entities;
namespace BodeGo.API.Operations.Application.Services;
public interface IInventoryMovementQueryService
{
    Task<InventoryMovement?> Handle(GetInventoryMovementByIdQuery query, CancellationToken ct = default);
    Task<IReadOnlyList<InventoryMovement>> Handle(GetInventoryMovementsQuery query, CancellationToken ct = default);
}
