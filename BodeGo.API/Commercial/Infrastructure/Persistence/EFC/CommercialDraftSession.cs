using BodeGo.API.Commercial.Application.Services;
using BodeGo.API.Commercial.Domain.Exceptions;
using BodeGo.API.Commercial.Domain.Model.Aggregates;
using BodeGo.API.Commercial.Domain.Model.ValueObjects;
using BodeGo.API.Shared.Infrastructure.Persistence.EFC;
namespace BodeGo.API.Commercial.Infrastructure.Persistence.EFC;
public partial class CommercialDraftSession(BodeGoDbContext db, ICommercialConfirmationSession session) : ICommercialDraftSession
{
    public async Task<T> Purchase<T>(Guid id, bool replaceItems, Func<Purchase, Task<T>> operation, CancellationToken ct)
    {
        IDisposable? scope = null;
        try { return await session.ExecuteAsync(async () => {
            var purchase = await session.LockPurchaseAsync(id, ct)
                ?? throw new CommercialConfirmationException("No se encontro la compra.", ConfirmationFailure.NotFound);
            if (purchase.Status != CommercialStatus.Draft)
                throw new CommercialConfirmationException("Solo se permite modificar una compra Draft.", ConfirmationFailure.Conflict);
            var original = purchase.Items.ToArray();
            if (replaceItems) scope = db.AllowDraftItemReplacement(purchase);
            var result = await operation(purchase);
            if (replaceItems) db.PurchaseItems.RemoveRange(original);
            return result;
        }, ct); } finally { scope?.Dispose(); }
    }
}
