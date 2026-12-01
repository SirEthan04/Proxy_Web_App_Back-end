using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
namespace BodeGo.API.Reporting.Application.Internal.QueryServices;
public sealed partial class AnalyticalReportsQueryService
{
    public Task<SlowMovingProductsReadModel> Handle(GetSlowMovingProductsQuery query, CancellationToken ct)
    {
        AnalyticalReportPolicy.Administrator(user); AnalyticalReportPolicy.Limit(query.Limit);
        if (query.MaxSoldUnits is < 0 or > 1000000) throw new ArgumentException("maxSoldUnits debe estar entre 0 y 1000000.");
        var (period, range) = AnalyticalReportPolicy.Period(query.From, query.To, clock.GetUtcNow());
        return repository.SlowMoving(period, range, query.MaxSoldUnits, query.Limit, ct);
    }
}
