using System.Data;
using BodeGo.API.Commercial.Application.Model.Results;
using Microsoft.EntityFrameworkCore;
namespace BodeGo.API.Commercial.Infrastructure.Persistence.EFC.Repositories;
public partial class SaleReturnRepository
{
    public async Task<SaleReturnHistorySnapshot?> ReadHistory(Guid saleId, Guid? ownerId, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        var sale = await CommercialReadQueries.Sales(db, ownerId).Include(s => s.Items).SingleOrDefaultAsync(s => s.Id == saleId, ct);
        if (sale is null) return null;
        var returns = await db.SaleReturns.AsNoTracking().Where(r => r.SaleId == saleId).Include(r => r.Items)
            .OrderByDescending(r => r.CreatedAt).ThenBy(r => r.Id).ToArrayAsync(ct);
        return new(SaleResult.From(sale), returns.Select(SaleReturnResult.From).ToArray());
    }
}
