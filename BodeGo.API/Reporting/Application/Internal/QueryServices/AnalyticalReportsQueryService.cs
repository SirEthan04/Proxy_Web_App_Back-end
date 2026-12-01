using BodeGo.API.IAM.Application.Services;
using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
using BodeGo.API.Reporting.Application.Services;
namespace BodeGo.API.Reporting.Application.Internal.QueryServices;
public sealed partial class AnalyticalReportsQueryService(IAnalyticalReportsRepository repository, ICurrentUser user, TimeProvider clock) : IAnalyticalReportsQueryService
{
    public async Task<PurchasesSummaryReadModel> Handle(GetPurchasesSummaryQuery query, CancellationToken ct)
    {
        AnalyticalReportPolicy.Administrator(user);
        var (period, range) = AnalyticalReportPolicy.Period(query.From, query.To, clock.GetUtcNow());
        var result = await repository.Purchases(range, ct);
        return new(period, null, result.Count, result.Amount);
    }
}
