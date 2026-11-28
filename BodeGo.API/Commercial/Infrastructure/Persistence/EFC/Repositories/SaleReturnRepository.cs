using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Application.Services;
using BodeGo.API.Commercial.Domain.Model.Aggregates;
using BodeGo.API.Commercial.Domain.Model.Entities;
using BodeGo.API.Operations.Domain.Model.ValueObjects;
using BodeGo.API.Shared.Infrastructure.Persistence.EFC;
using Microsoft.EntityFrameworkCore;
namespace BodeGo.API.Commercial.Infrastructure.Persistence.EFC.Repositories;
public partial class SaleReturnRepository(BodeGoDbContext db) : ISaleReturnRepository
{
    public Task<SaleReturn?> FindRequest(Guid saleId, Guid key, CancellationToken ct) => db.SaleReturns.AsNoTracking()
        .Include(r => r.Items).SingleOrDefaultAsync(r => r.SaleId == saleId && r.IdempotencyKey == key, ct);
    public async Task<IReadOnlyList<SaleReturnItem>> ReturnedItems(Guid saleId, CancellationToken ct) =>
        await db.SaleReturnItems.AsNoTracking().Where(i => i.SaleId == saleId).ToArrayAsync(ct);
    public async Task<IReadOnlyList<SaleLotEvidence>> SoldLots(Guid saleId, CancellationToken ct)
    {
        var source = saleId.ToString();
        return await db.InventoryMovements.AsNoTracking().Where(m => m.SourceId == source && m.SourceType == "Sale"
            && m.MovementType == MovementType.Sale).Select(m => new SaleLotEvidence(m.ProductId, m.LotId, m.QuantityDelta)).ToArrayAsync(ct);
    }
    public void Add(SaleReturn value) => db.SaleReturns.Add(value);
}
