using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
namespace BodeGo.API.Reporting.Application.Internal.QueryServices;
public sealed partial class AnalyticalReportsQueryService
{
    public Task<InventoryAgingReadModel> Handle(GetInventoryAgingQuery query, CancellationToken ct)
    {
        AnalyticalReportPolicy.Administrator(user); AnalyticalReportPolicy.Limit(query.Limit);
        return repository.Aging(clock.GetUtcNow().UtcDateTime, query.Limit, ct);
    }
}
