using BodeGo.API.Operations.Domain.Model.Aggregates;
using BodeGo.API.Operations.Domain.Model.Queries;
namespace BodeGo.API.Operations.Application.Services;
public interface IWasteQueryService
{
    Task<Waste?> Handle(GetWasteByIdQuery query, CancellationToken ct = default);
    Task<IReadOnlyList<Waste>> Handle(GetWastesQuery query, CancellationToken ct = default);
}
