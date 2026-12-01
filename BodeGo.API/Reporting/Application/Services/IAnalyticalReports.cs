using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
namespace BodeGo.API.Reporting.Application.Services;
public partial interface IAnalyticalReportsRepository
{
    Task<(long Count, decimal Amount)> Purchases(ReportDateRange range, CancellationToken ct);
}
public partial interface IAnalyticalReportsQueryService
{
    Task<PurchasesSummaryReadModel> Handle(GetPurchasesSummaryQuery query, CancellationToken ct);
}
