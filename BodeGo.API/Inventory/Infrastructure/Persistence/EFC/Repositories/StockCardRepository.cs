using System.Data;
using BodeGo.API.Inventory.Application.Model.Results;
using BodeGo.API.Inventory.Application.Services;
using BodeGo.API.Shared.Infrastructure.Persistence.EFC;
using Microsoft.EntityFrameworkCore;
namespace BodeGo.API.Inventory.Infrastructure.Persistence.EFC.Repositories;
public sealed class StockCardRepository(BodeGoDbContext db) : IStockCardRepository
{
    public async Task<StockCardSnapshot?> Read(Guid productId, CancellationToken ct)
    {
        // Ambas lecturas usan la misma fotografia InnoDB; no hay escrituras.
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        var product = await db.Products.AsNoTracking().SingleOrDefaultAsync(p => p.Id == productId, ct);
        if (product is null) return null;
        var movements = await db.InventoryMovements.AsNoTracking().Where(m => m.ProductId == productId)
            .OrderBy(m => m.CreatedAt).ThenBy(m => m.Id).ToListAsync(ct);
        return new StockCardSnapshot(product.Stock.Value, movements.Select(m => new StockCardMovement(
            m.Id, m.CreatedAt, m.MovementType.ToString(), m.QuantityDelta, m.LotId, m.SourceType, m.SourceId)).ToArray());
    }
}
