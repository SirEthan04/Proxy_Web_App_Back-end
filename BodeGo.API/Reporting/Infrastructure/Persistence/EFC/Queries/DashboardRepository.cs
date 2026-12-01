using System.Data;
using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
using BodeGo.API.Reporting.Application.Services;
using BodeGo.API.Shared.Infrastructure.Persistence.EFC;
using Microsoft.EntityFrameworkCore;
namespace BodeGo.API.Reporting.Infrastructure.Persistence.EFC.Queries;
public sealed class DashboardRepository(BodeGoDbContext db):IDashboardRepository
{
    public async Task<(DashboardOperations Operations,DashboardFinancial? Financial)> Read(ReportDateRange range,bool includeFinancial,CancellationToken ct)
    {
        await using var transaction=await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead,ct);
        var rows=await db.Database.SqlQueryRaw<DashboardOperations>("""
            SELECT COUNT(*) AS ProductsCount,
              COALESCE(SUM(CASE WHEN active=1 THEN 1 ELSE 0 END),0) AS ActiveProductsCount,
              COALESCE(SUM(CASE WHEN active=1 AND stock>0 AND stock<=minimum_stock THEN 1 ELSE 0 END),0) AS LowStockProductsCount,
              COALESCE(SUM(CASE WHEN active=1 AND stock=0 THEN 1 ELSE 0 END),0) AS OutOfStockProductsCount,
              COALESCE(SUM(CASE WHEN active=1 THEN stock ELSE 0 END),0) AS ActiveStockUnits,
              (SELECT COUNT(*) FROM alerts WHERE active_key IS NOT NULL AND status='Pending') AS PendingManagedAlerts,
              (SELECT COUNT(*) FROM alerts WHERE active_key IS NOT NULL AND status='Attended') AS AttendedActiveAlerts,
              (SELECT COUNT(*) FROM alerts WHERE `condition` IS NULL AND status='Pending') AS UnverifiedLegacyPendingAlerts,
              (SELECT MAX(evaluated_at) FROM alert_evaluations) AS LastEvaluationAt
            FROM products
            """).ToArrayAsync(ct);
        var operations=rows.Single();
        operations=operations with {LastEvaluationAt=operations.LastEvaluationAt.HasValue?DateTime.SpecifyKind(operations.LastEvaluationAt.Value,DateTimeKind.Utc):null};
        DashboardFinancial? financial=null;
        if(includeFinancial){
            financial=(await db.Database.SqlQueryRaw<DashboardFinancial>("""
                SELECT
                  (SELECT COUNT(*) FROM sales WHERE status=@status AND (@from IS NULL OR registered_at>=@from) AND (@to IS NULL OR registered_at<@to)) AS ConfirmedSalesCount,
                  (SELECT COALESCE(SUM(total),0) FROM sales WHERE status=@status AND (@from IS NULL OR registered_at>=@from) AND (@to IS NULL OR registered_at<@to)) AS GrossSalesAmount,
                  (SELECT COUNT(*) FROM purchases WHERE status=@status AND (@from IS NULL OR registered_at>=@from) AND (@to IS NULL OR registered_at<@to)) AS ConfirmedPurchasesCount,
                  (SELECT COALESCE(SUM(total),0) FROM purchases WHERE status=@status AND (@from IS NULL OR registered_at>=@from) AND (@to IS NULL OR registered_at<@to)) AS GrossPurchasesAmount
                """,ReportSqlParameters.Create(range)).ToArrayAsync(ct)).Single();
        }
        return(operations,financial);
    }
}