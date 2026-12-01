using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
namespace BodeGo.API.Reporting.Application.Internal.QueryServices;
public sealed partial class AnalyticalReportsQueryService
{
    public Task<ExpiringLotsReadModel> Handle(GetExpiringLotsQuery query, CancellationToken ct)
    {
        AnalyticalReportPolicy.Administrator(user); AnalyticalReportPolicy.Limit(query.Limit); AnalyticalReportPolicy.Days(query.Days);
        var now = clock.GetUtcNow();
        var today = DateOnly.FromDateTime(now.ToOffset(TimeSpan.FromHours(-5)).DateTime);
        if (DateOnly.MaxValue.DayNumber - today.DayNumber < query.Days)
            throw new ArgumentException("La ventana excede las fechas admitidas.");
        return repository.Expiring(now.UtcDateTime, today, query.Days, query.Limit, ct);
    }
}
