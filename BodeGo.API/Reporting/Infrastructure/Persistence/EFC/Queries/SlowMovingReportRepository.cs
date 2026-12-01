using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace BodeGo.API.Reporting.Infrastructure.Persistence.EFC.Queries;
public sealed partial class AnalyticalReportsRepository
{
    public async Task<SlowMovingProductsReadModel> SlowMoving(ReportPeriod period, ReportDateRange range, int maxSoldUnits, int limit, CancellationToken ct)
    {
        var parameters = ReportSqlParameters.Create(range).Concat(new object[] { new MySqlParameter("@max",maxSoldUnits),new MySqlParameter("@limit",limit+1) }).ToArray();
        var rows = await db.Database.SqlQueryRaw<SlowRow>("""
            SELECT p.id AS ProductId,p.name AS ProductName,CAST(p.stock AS SIGNED) AS CurrentStock,
              COALESCE(sold.Units,0) AS GrossSoldUnits,COALESCE(returned.Units,0) AS ReturnedUnits
            FROM products p
            LEFT JOIN (
              SELECT i.product_id,CAST(SUM(i.quantity) AS SIGNED) AS Units
              FROM sale_items i JOIN sales s ON s.id=i.sale_id
              WHERE s.status=@status AND (@from IS NULL OR s.registered_at>=@from) AND (@to IS NULL OR s.registered_at<@to)
              GROUP BY i.product_id
            ) sold ON sold.product_id=p.id
            LEFT JOIN (
              SELECT i.product_id,CAST(SUM(i.quantity) AS SIGNED) AS Units
              FROM sale_return_items i JOIN sales s ON s.id=i.sale_id
              WHERE s.status=@status AND (@from IS NULL OR s.registered_at>=@from) AND (@to IS NULL OR s.registered_at<@to)
              GROUP BY i.product_id
            ) returned ON returned.product_id=p.id
            WHERE p.active=1 AND p.stock>0 AND COALESCE(sold.Units,0)<=@max
            ORDER BY GrossSoldUnits ASC,p.id ASC LIMIT @limit
            """,parameters).ToArrayAsync(ct);
        return new(period,maxSoldUnits,rows.Take(limit).Select(r=>new SlowMovingProductReadModel(Guid.Parse(r.ProductId),r.ProductName,r.CurrentStock,
            r.GrossSoldUnits,r.ReturnedUnits,r.GrossSoldUnits==0 ? "NoRecordedSales" : "LowRecordedSales")).ToArray(),rows.Length>limit);
    }
    public sealed class SlowRow
    {
        public string ProductId { get; set; } = "";
        public string ProductName { get; set; } = "";
        public long CurrentStock { get; set; }
        public long GrossSoldUnits { get; set; }
        public long ReturnedUnits { get; set; }
    }
}
