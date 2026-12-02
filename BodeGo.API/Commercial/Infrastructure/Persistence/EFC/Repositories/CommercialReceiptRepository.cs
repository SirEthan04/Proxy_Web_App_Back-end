using System.Data;
using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Application.Services;
using BodeGo.API.Shared.Infrastructure.Persistence.EFC;
using Microsoft.EntityFrameworkCore;
namespace BodeGo.API.Commercial.Infrastructure.Persistence.EFC.Repositories;
public partial class CommercialReceiptRepository(BodeGoDbContext db) : ICommercialReceiptRepository
{
    public async Task<InternalReceiptResult?> Purchase(Guid id, Guid? ownerId, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        var document = await CommercialReadQueries.Purchases(db, ownerId).Include(p => p.Items).SingleOrDefaultAsync(p => p.Id == id, ct);
        if (document is null) return null;
        var result = PurchaseResult.From(document);
        return await Assemble(result.Id, result.UserId, result.Status, result.RegisteredAt, result.Total,
            CommercialRevision.For(result), result.Items, "Purchase", ct);
    }
    private async Task<InternalReceiptResult> Assemble(Guid id, Guid userId, string status, DateTime date, decimal total,
        string revision, IReadOnlyList<CommercialItemResult> items, string type, CancellationToken ct)
    {
        var productIds = items.Select(i => i.ProductId).Distinct().ToArray();
        var products = await db.Products.AsNoTracking().Where(p => productIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, ct);
        var lotIds = items.Where(i => i.LotId.HasValue).Select(i => i.LotId!.Value).Distinct().ToArray();
        var lots = await db.ProductLots.AsNoTracking().Where(l => lotIds.Contains(l.Id)).ToDictionaryAsync(l => l.Id, ct);
        var creator = await db.Users.AsNoTracking().Where(u => u.Id == userId).Select(u => u.Name).SingleAsync(ct);
        var sourceId = id.ToString();
        var actors = await db.InventoryMovements.AsNoTracking().Where(m => m.SourceId == sourceId && m.SourceType == type)
            .Select(m => m.UserId).Distinct().ToArrayAsync(ct);
        return new(id, type, status, DateTime.SpecifyKind(date, DateTimeKind.Utc), userId, creator, actors, total, revision, false,
            items.Select(i => {
                var lot = i.LotId.HasValue ? lots.GetValueOrDefault(i.LotId.Value) : null;
                return new ReceiptItemResult(i.Id, i.ProductId, products[i.ProductId].Name.Value, i.Quantity, i.UnitAmount,
                    i.Subtotal, i.LotId, lot?.LotCode ?? i.ReceivedLotCode, lot?.ExpirationDate ?? i.ReceivedExpirationDate);
            }).ToArray());
    }
}
