using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace BodeGo.API.Reporting.Infrastructure.Persistence.EFC.Queries;
public sealed partial class AnalyticalReportsRepository
{
    public async Task<WastesSummaryReadModel> Wastes(ReportPeriod period, ReportDateRange range, int limit, CancellationToken ct)
    {
        var parameters = ReportSqlParameters.Create(range).Append(new MySqlParameter("@limit", limit + 1)).ToArray();
        var rows = await db.Database.SqlQueryRaw<WasteRow>("""
            SELECT w.product_id AS ProductId, p.name AS ProductName,
              COUNT(*) AS WasteCount, CAST(SUM(w.quantity) AS SIGNED) AS UnitsWasted,
              CAST(SUM(COUNT(*)) OVER() AS SIGNED) AS TotalCount,
              CAST(SUM(SUM(w.quantity)) OVER() AS SIGNED) AS TotalUnits
            FROM wastes w JOIN products p ON p.id=w.product_id
            WHERE (@from IS NULL OR w.registered_at>=@from) AND (@to IS NULL OR w.registered_at<@to)
            GROUP BY w.product_id,p.name ORDER BY UnitsWasted DESC,w.product_id ASC LIMIT @limit
            """, parameters).ToArrayAsync(ct);
        return new(period, rows.FirstOrDefault()?.TotalCount ?? 0, rows.FirstOrDefault()?.TotalUnits ?? 0,
            rows.Take(limit).Select(r => new WasteProductReadModel(Guid.Parse(r.ProductId), r.ProductName, r.WasteCount, r.UnitsWasted)).ToArray(), rows.Length > limit);
    }
    public sealed class WasteRow
    {
        public string ProductId { get; set; } = "";
        public string ProductName { get; set; } = "";
        public long WasteCount { get; set; }
        public long UnitsWasted { get; set; }
        public long TotalCount { get; set; }
        public long TotalUnits { get; set; }
    }
}
