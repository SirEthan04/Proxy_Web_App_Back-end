using BodeGo.API.Operations.Application.Services;
using BodeGo.API.Operations.Domain.Model.Aggregates;
using BodeGo.API.Operations.Domain.Model.Queries;
using BodeGo.API.Operations.Domain.Repositories;
namespace BodeGo.API.Operations.Application.Internal.QueryServices;
public class WasteQueryService(IOperationsRepository repository) : IWasteQueryService
{
    public Task<Waste?> Handle(GetWasteByIdQuery query, CancellationToken ct = default)
    {
        BodeGo.API.Operations.Domain.OperationsRules.Id(query.Id);
        return repository.FindWasteAsync(query.Id, ct);
    }
    public Task<IReadOnlyList<Waste>> Handle(GetWastesQuery query, CancellationToken ct = default) =>
        repository.ListWastesAsync(ct);
}
