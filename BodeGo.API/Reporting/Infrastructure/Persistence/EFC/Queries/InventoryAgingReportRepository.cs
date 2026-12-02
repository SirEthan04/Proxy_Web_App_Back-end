using BodeGo.API.Reporting.Application.Model.ReadModels;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace BodeGo.API.Reporting.Infrastructure.Persistence.EFC.Queries;
public sealed partial class AnalyticalReportsRepository
{
    public async Task<InventoryAgingReadModel> Aging(DateTime snapshotUtc, int limit, CancellationToken ct)
    {
        var rows = await db.Database.SqlQueryRaw<AgingRow>("""
            SELECT l.id AS LotId,l.product_id AS ProductId,p.name AS ProductName,p.active AS ProductActive,
              l.lot_code AS LotCode,CAST(l.quantity_available AS SIGNED) AS AvailableUnits,l.received_at AS ReceivedAt,
              CASE WHEN l.received_at<=@snapshot THEN DATEDIFF(@snapshot,l.received_at) ELSE NULL END AS AgeDays
            FROM product_lots l JOIN products p ON p.id=l.product_id
            WHERE l.quantity_available>0 ORDER BY l.received_at ASC,l.id ASC LIMIT @limit
            """, new MySqlParameter("@snapshot", MySqlDbType.DateTime) { Value = snapshotUtc }, new MySqlParameter("@limit", limit + 1)).ToArrayAsync(ct);
        return new(snapshotUtc, DateOnly.FromDateTime(snapshotUtc), rows.Take(limit).Select(r => new AgingLotReadModel(
            Guid.Parse(r.LotId),Guid.Parse(r.ProductId),r.ProductName,r.ProductActive,r.LotCode,r.AvailableUnits,
            DateTime.SpecifyKind(r.ReceivedAt,DateTimeKind.Utc),r.AgeDays,r.AgeDays.HasValue ? "OriginalLotReceipt" : "FutureReceiptDate")).ToArray(),rows.Length>limit);
    }
    public sealed class AgingRow
    {
        public string LotId { get; set; } = "";
        public string ProductId { get; set; } = "";
        public string ProductName { get; set; } = "";
        public bool ProductActive { get; set; }
        public string LotCode { get; set; } = "";
        public long AvailableUnits { get; set; }
        public DateTime ReceivedAt { get; set; }
        public int? AgeDays { get; set; }
    }
}
