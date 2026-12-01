using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
namespace BodeGo.API.Reporting.Application.Services;
public partial interface IAnalyticalReportsRepository
{
    Task<SlowMovingProductsReadModel> SlowMoving(ReportPeriod period, ReportDateRange range, int maxSoldUnits, int limit, CancellationToken ct);
}
public partial interface IAnalyticalReportsQueryService
{
    Task<SlowMovingProductsReadModel> Handle(GetSlowMovingProductsQuery query, CancellationToken ct);
}
