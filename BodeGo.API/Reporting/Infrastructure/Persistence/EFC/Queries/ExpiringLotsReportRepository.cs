using BodeGo.API.Reporting.Application.Model.ReadModels;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace BodeGo.API.Reporting.Infrastructure.Persistence.EFC.Queries;
public sealed partial class AnalyticalReportsRepository
{
    public async Task<ExpiringLotsReadModel> Expiring(DateTime snapshotUtc, DateOnly businessDate, int days, int limit, CancellationToken ct)
    {
        var rows = await db.Database.SqlQueryRaw<ExpiringRow>("""
            SELECT l.id AS LotId,l.product_id AS ProductId,p.name AS ProductName,p.active AS ProductActive,
              l.lot_code AS LotCode,CAST(l.quantity_available AS SIGNED) AS AvailableUnits,l.expiration_date AS ExpirationDate
            FROM product_lots l JOIN products p ON p.id=l.product_id
            WHERE l.quantity_available>0 AND l.expiration_date IS NOT NULL AND l.expiration_date<=@last
            ORDER BY l.expiration_date ASC,l.id ASC LIMIT @limit
            """, new MySqlParameter("@last", MySqlDbType.Date) { Value = businessDate.AddDays(days).ToDateTime(TimeOnly.MinValue) },
            new MySqlParameter("@limit", limit + 1)).ToArrayAsync(ct);
        return new(snapshotUtc,businessDate,days,rows.Take(limit).Select(r => {
            var date = DateOnly.FromDateTime(r.ExpirationDate); var delta = date.DayNumber-businessDate.DayNumber;
            return new ExpiringLotReadModel(Guid.Parse(r.LotId),Guid.Parse(r.ProductId),r.ProductName,r.ProductActive,r.LotCode,r.AvailableUnits,date,delta,
                delta<0 ? "Expired" : delta==0 ? "ExpiresToday" : "ExpiringSoon");
        }).ToArray(),rows.Length>limit);
    }
    public sealed class ExpiringRow
    {
        public string LotId { get; set; } = "";
        public string ProductId { get; set; } = "";
        public string ProductName { get; set; } = "";
        public bool ProductActive { get; set; }
        public string LotCode { get; set; } = "";
        public long AvailableUnits { get; set; }
        public DateTime ExpirationDate { get; set; }
    }
}
