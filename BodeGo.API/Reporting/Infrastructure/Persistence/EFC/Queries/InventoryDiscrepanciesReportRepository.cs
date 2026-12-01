using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace BodeGo.API.Reporting.Infrastructure.Persistence.EFC.Queries;
public sealed partial class AnalyticalReportsRepository
{
    public async Task<InventoryDiscrepanciesReadModel> Discrepancies(ReportPeriod period, ReportDateRange range, bool? reconciled, int limit, CancellationToken ct)
    {
        var parameters = ReportSqlParameters.Create(range).Concat(new object[] {
            new MySqlParameter("@reconciled",MySqlDbType.Int32) { Value=reconciled.HasValue ? (reconciled.Value ? 1 : 0) : DBNull.Value },
            new MySqlParameter("@limit",limit+1) }).ToArray();
        var rows=await db.Database.SqlQueryRaw<DiscrepancyRow>("""
            SELECT c.id AS CountId,i.id AS CountItemId,c.counted_at AS CountedAt,c.status AS CountStatus,
              i.product_id AS ProductId,p.name AS ProductName,i.lot_id AS LotId,
              CAST(i.expected_quantity AS SIGNED) AS ExpectedQuantity,CAST(i.counted_quantity AS SIGNED) AS CountedQuantity,
              CAST(i.difference AS SIGNED) AS Difference,i.expected_product_version AS ExpectedProductVersion,
              r.id AS ReconciliationId,r.applied_at AS AppliedAt,ri.movement_id AS MovementId
            FROM inventory_counts c JOIN inventory_count_items i ON i.count_id=c.id
            JOIN products p ON p.id=i.product_id
            LEFT JOIN inventory_reconciliations r ON r.count_id=c.id
            LEFT JOIN inventory_reconciliation_items ri ON ri.reconciliation_id=r.id AND ri.count_item_id=i.id
            WHERE (@from IS NULL OR c.counted_at>=@from) AND (@to IS NULL OR c.counted_at<@to)
              AND (@reconciled IS NULL OR (@reconciled=1 AND r.id IS NOT NULL) OR (@reconciled=0 AND r.id IS NULL))
            ORDER BY c.counted_at DESC,c.id ASC,i.id ASC LIMIT @limit
            """,parameters).ToArrayAsync(ct);
        return new(period,rows.Take(limit).Select(r=>new InventoryDiscrepancyReadModel(Guid.Parse(r.CountId),Guid.Parse(r.CountItemId),
            DateTime.SpecifyKind(r.CountedAt,DateTimeKind.Utc),r.CountStatus,Guid.Parse(r.ProductId),r.ProductName,
            r.LotId is null ? null : Guid.Parse(r.LotId),r.ExpectedQuantity,r.CountedQuantity,r.Difference,r.ExpectedProductVersion,
            r.ReconciliationId is null ? null : Guid.Parse(r.ReconciliationId),r.AppliedAt.HasValue ? DateTime.SpecifyKind(r.AppliedAt.Value,DateTimeKind.Utc) : null,
            r.MovementId is null ? null : Guid.Parse(r.MovementId))).ToArray(),rows.Length>limit);
    }
    public sealed class DiscrepancyRow
    {
        public string CountId { get; set; } = "";
        public string CountItemId { get; set; } = "";
        public DateTime CountedAt { get; set; }
        public string CountStatus { get; set; } = "";
        public string ProductId { get; set; } = "";
        public string ProductName { get; set; } = "";
        public string? LotId { get; set; }
        public long ExpectedQuantity { get; set; }
        public long CountedQuantity { get; set; }
        public long Difference { get; set; }
        public int? ExpectedProductVersion { get; set; }
        public string? ReconciliationId { get; set; }
        public DateTime? AppliedAt { get; set; }
        public string? MovementId { get; set; }
    }
}
