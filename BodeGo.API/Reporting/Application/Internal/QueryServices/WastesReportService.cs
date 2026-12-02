using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
namespace BodeGo.API.Reporting.Application.Internal.QueryServices;
public sealed partial class AnalyticalReportsQueryService
{
    public Task<WastesSummaryReadModel> Handle(GetWastesSummaryQuery query, CancellationToken ct)
    {
        AnalyticalReportPolicy.Administrator(user); AnalyticalReportPolicy.Limit(query.Limit);
        var (period, range) = AnalyticalReportPolicy.Period(query.From, query.To, clock.GetUtcNow());
        return repository.Wastes(period, range, query.Limit, ct);
    }
}
