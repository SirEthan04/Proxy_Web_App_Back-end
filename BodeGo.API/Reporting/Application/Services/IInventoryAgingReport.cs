using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
namespace BodeGo.API.Reporting.Application.Services;
public partial interface IAnalyticalReportsRepository
{
    Task<InventoryAgingReadModel> Aging(DateTime snapshotUtc, int limit, CancellationToken ct);
}
public partial interface IAnalyticalReportsQueryService
{
    Task<InventoryAgingReadModel> Handle(GetInventoryAgingQuery query, CancellationToken ct);
}
