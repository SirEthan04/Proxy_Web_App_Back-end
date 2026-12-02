using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
namespace BodeGo.API.Reporting.Application.Services;
public partial interface IAnalyticalReportsRepository
{
    Task<InventoryDiscrepanciesReadModel> Discrepancies(ReportPeriod period, ReportDateRange range, bool? reconciled, int limit, CancellationToken ct);
}
public partial interface IAnalyticalReportsQueryService
{
    Task<InventoryDiscrepanciesReadModel> Handle(GetInventoryDiscrepanciesQuery query, CancellationToken ct);
}
