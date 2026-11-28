using BodeGo.API.Commercial.Domain.Exceptions;
using BodeGo.API.Commercial.Domain.Model.Aggregates;
using BodeGo.API.Commercial.Domain.Model.ValueObjects;
namespace BodeGo.API.Commercial.Infrastructure.Persistence.EFC;
public partial class CommercialDraftSession
{
    public async Task<T> Sale<T>(Guid id, bool replaceItems, Func<Sale, Task<T>> operation, CancellationToken ct)
    {
        IDisposable? scope = null;
        try { return await session.ExecuteAsync(async () => {
            var sale = await session.LockSaleAsync(id, ct)
                ?? throw new CommercialConfirmationException("No se encontro la venta.", ConfirmationFailure.NotFound);
            if (sale.Status != CommercialStatus.Draft)
                throw new CommercialConfirmationException("Solo se permite modificar una venta Draft.", ConfirmationFailure.Conflict);
            var original = sale.Items.ToArray();
            if (replaceItems) scope = db.AllowDraftItemReplacement(sale);
            var result = await operation(sale);
            if (replaceItems) db.SaleItems.RemoveRange(original);
            return result;
        }, ct); } finally { scope?.Dispose(); }
    }
}
