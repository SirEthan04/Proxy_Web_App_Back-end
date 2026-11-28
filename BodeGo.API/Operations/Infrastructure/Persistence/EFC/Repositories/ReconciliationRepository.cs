using BodeGo.API.Operations.Domain.Model.Aggregates;
using BodeGo.API.Operations.Domain.Repositories;
using BodeGo.API.Shared.Infrastructure.Persistence.EFC;
using Microsoft.EntityFrameworkCore;
namespace BodeGo.API.Operations.Infrastructure.Persistence.EFC.Repositories;
public class ReconciliationRepository(BodeGoDbContext db) : IReconciliationRepository
{
    public Task<InventoryReconciliation?> FindByCount(Guid id, CancellationToken ct) =>
        db.InventoryReconciliations.AsNoTracking().Include(r => r.Items).SingleOrDefaultAsync(r => r.CountId == id, ct);
    public void Add(InventoryReconciliation reconciliation) => db.InventoryReconciliations.Add(reconciliation);
}