using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
namespace BodeGo.API.Reporting.Application.Services;
public interface IDashboardQueryService{Task<DashboardReadModel> Handle(GetDashboardQuery query,CancellationToken ct);}
public interface IDashboardRepository{Task<(DashboardOperations Operations,DashboardFinancial? Financial)> Read(ReportDateRange range,bool includeFinancial,CancellationToken ct);}