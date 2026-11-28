using BodeGo.API.Inventory.Domain.Model.Entities;
using BodeGo.API.Inventory.Domain.Repositories;
using BodeGo.API.Inventory.Domain.Exceptions;
using BodeGo.API.Shared.Infrastructure.Persistence.EFC;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace BodeGo.API.Inventory.Infrastructure.Persistence.EFC.Repositories;
public partial class InventoryMaintenanceRepository(BodeGoDbContext db) : IInventoryMaintenanceRepository
{
    public Task<Category?> LoadCategory(Guid id, CancellationToken ct) => db.Categories.SingleOrDefaultAsync(x => x.Id == id, ct);
    public Task<bool> DuplicateCategory(Guid id, string name, CancellationToken ct) => db.Categories.AnyAsync(x => x.Id != id && x.Name == name, ct);
    public Task<bool> CategoryInUse(Guid id, CancellationToken ct) => db.Products.AnyAsync(x => x.CategoryId == id, ct);
    public void RemoveCategory(Category category) => db.Categories.Remove(category);
    public Task<BodeGo.API.Inventory.Domain.Model.Aggregates.Product?> LoadProduct(Guid id, CancellationToken ct) => db.Products.SingleOrDefaultAsync(x => x.Id == id, ct);
    public async Task Save(CancellationToken ct)
    {
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { throw new InventoryMaintenanceException("El registro cambio o fue eliminado. Actualice los datos.", 409); }
        catch (DbUpdateException e) when (e.InnerException is MySqlException { Number: 1062 or 1451 or 1452 })
        { throw new InventoryMaintenanceException("Conflicto: nombre duplicado o referencias modificadas. Actualice los datos.", 409); }
    }
}
