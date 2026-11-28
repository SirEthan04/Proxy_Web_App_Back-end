using BodeGo.API.Operations.Domain.Model.Aggregates;
using BodeGo.API.Operations.Domain.Model.Queries;
namespace BodeGo.API.Operations.Application.Services;
public interface IInventoryCountQueryService
{
    Task<InventoryCountPage> Handle(GetInventoryCountsQuery query, CancellationToken ct = default);
    Task<InventoryCount?> Handle(GetInventoryCountByIdQuery query, CancellationToken ct = default);
}
