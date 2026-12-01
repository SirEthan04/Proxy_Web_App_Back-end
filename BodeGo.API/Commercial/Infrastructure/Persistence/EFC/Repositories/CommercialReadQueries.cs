using BodeGo.API.Commercial.Domain.Model.Aggregates;
using BodeGo.API.Shared.Infrastructure.Persistence.EFC;
using Microsoft.EntityFrameworkCore;
namespace BodeGo.API.Commercial.Infrastructure.Persistence.EFC.Repositories;
internal static class CommercialReadQueries
{
    public static IQueryable<Sale> Sales(BodeGoDbContext db, Guid? ownerId)
    {
        var query = db.Sales.AsNoTracking();
        return ownerId.HasValue ? query.Where(s => s.UserId == ownerId.Value) : query;
    }
    public static IQueryable<Purchase> Purchases(BodeGoDbContext db, Guid? ownerId)
    {
        var query = db.Purchases.AsNoTracking();
        return ownerId.HasValue ? query.Where(p => p.UserId == ownerId.Value) : query;
    }
}