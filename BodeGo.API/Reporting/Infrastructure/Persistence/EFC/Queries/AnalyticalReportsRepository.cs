using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Services;
using BodeGo.API.Shared.Infrastructure.Persistence.EFC;
using Microsoft.EntityFrameworkCore;
namespace BodeGo.API.Reporting.Infrastructure.Persistence.EFC.Queries;
public sealed partial class AnalyticalReportsRepository(BodeGoDbContext db) : IAnalyticalReportsRepository
{
    public async Task<(long Count, decimal Amount)> Purchases(ReportDateRange range, CancellationToken ct)
    {
        var row = (await db.Database.SqlQueryRaw<PurchaseRow>("""
            SELECT COUNT(*) AS PurchasesCount, COALESCE(SUM(total),0) AS Amount
            FROM purchases WHERE status=@status
              AND (@from IS NULL OR registered_at>=@from) AND (@to IS NULL OR registered_at<@to)
            """, ReportSqlParameters.Create(range)).ToArrayAsync(ct)).Single();
        return (row.PurchasesCount, row.Amount);
    }
    public sealed class PurchaseRow
    {
        public long PurchasesCount { get; set; }
        public decimal Amount { get; set; }
    }
}
