using BodeGo.API.Operations.Application.Services;
using BodeGo.API.Operations.Domain;
using BodeGo.API.Operations.Domain.Exceptions;
using BodeGo.API.Operations.Domain.Model.Aggregates;
using BodeGo.API.Operations.Domain.Model.Queries;
using BodeGo.API.Operations.Domain.Repositories;
namespace BodeGo.API.Operations.Application.Internal.QueryServices;
public class ReconciliationQueryService(IOperationsRepository counts, IReconciliationRepository reconciliations) : IReconciliationQueryService
{
    public async Task<IReadOnlyList<InventoryReconciliation>> Handle(GetCountReconciliationsQuery query, CancellationToken ct)
    {
        OperationsRules.Id(query.CountId);
        if (await counts.FindCountAsync(query.CountId, ct) is null) throw new OperationNotFoundException("No se encontro el conteo.");
        var result = await reconciliations.FindByCount(query.CountId, ct);
        return result is null ? [] : [result];
    }
}