using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
namespace BodeGo.API.Reporting.Application.Services;
public partial interface IAnalyticalReportsRepository
{
    Task<ExpiringLotsReadModel> Expiring(DateTime snapshotUtc, DateOnly businessDate, int days, int limit, CancellationToken ct);
}
public partial interface IAnalyticalReportsQueryService
{
    Task<ExpiringLotsReadModel> Handle(GetExpiringLotsQuery query, CancellationToken ct);
}
