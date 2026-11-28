using BodeGo.API.Operations.Domain.Model.Aggregates;
using BodeGo.API.Operations.Domain.Model.Queries;
namespace BodeGo.API.Operations.Application.Services;
public interface IReconciliationQueryService
{
    Task<IReadOnlyList<InventoryReconciliation>> Handle(GetCountReconciliationsQuery query, CancellationToken ct);
}