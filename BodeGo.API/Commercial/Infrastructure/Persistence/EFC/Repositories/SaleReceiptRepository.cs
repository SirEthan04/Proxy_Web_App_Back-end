using System.Data;
using BodeGo.API.Commercial.Application.Model.Results;
using Microsoft.EntityFrameworkCore;
namespace BodeGo.API.Commercial.Infrastructure.Persistence.EFC.Repositories;
public partial class CommercialReceiptRepository
{
    public async Task<InternalReceiptResult?> Sale(Guid id, Guid? ownerId, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        var document = await CommercialReadQueries.Sales(db, ownerId).Include(s => s.Items).SingleOrDefaultAsync(s => s.Id == id, ct);
        if (document is null) return null;
        var result = SaleResult.From(document);
        return await Assemble(result.Id, result.UserId, result.Status, result.RegisteredAt, result.Total,
            CommercialRevision.For(result), result.Items, "Sale", ct);
    }
}
