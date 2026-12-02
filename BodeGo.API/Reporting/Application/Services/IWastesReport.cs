using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
namespace BodeGo.API.Reporting.Application.Services;
public partial interface IAnalyticalReportsRepository
{
    Task<WastesSummaryReadModel> Wastes(ReportPeriod period, ReportDateRange range, int limit, CancellationToken ct);
}
public partial interface IAnalyticalReportsQueryService
{
    Task<WastesSummaryReadModel> Handle(GetWastesSummaryQuery query, CancellationToken ct);
}
