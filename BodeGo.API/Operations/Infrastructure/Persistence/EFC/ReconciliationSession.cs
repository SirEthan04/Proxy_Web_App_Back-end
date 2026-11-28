using System.Data;
using BodeGo.API.Inventory.Domain.Model.Aggregates;
using BodeGo.API.Operations.Application.Services;
using BodeGo.API.Operations.Domain.Model.Aggregates;
using BodeGo.API.Operations.Domain.Model.Entities;
using BodeGo.API.Operations.Domain.Exceptions;
using BodeGo.API.Shared.Infrastructure.Persistence.EFC;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace BodeGo.API.Operations.Infrastructure.Persistence.EFC;
public class ReconciliationSession(BodeGoDbContext db) : IReconciliationSession
{
    private void RequireTransaction()
    {
        if (db.Database.CurrentTransaction is null) throw new InvalidOperationException("Se requiere transaccion activa.");
    }
    public async Task<InventoryCount?> LockCount(Guid id, CancellationToken ct)
    {
        RequireTransaction();
        var count = (await db.InventoryCounts.FromSqlInterpolated($"SELECT * FROM inventory_counts WHERE id = {id.ToString()} FOR UPDATE")
            .AsTracking().ToListAsync(ct)).SingleOrDefault();
        if (count is not null) await db.Entry(count).Collection(c => c.Items).LoadAsync(ct);
        return count;
    }
    public async Task<Product?> LockProduct(Guid id, CancellationToken ct)
    {
        RequireTransaction();
        var product = (await db.Products.FromSqlInterpolated($"SELECT * FROM products WHERE id = {id.ToString()} FOR UPDATE")
            .AsTracking().ToListAsync(ct)).SingleOrDefault();
        if (product is not null)
            await db.ProductLots.FromSqlInterpolated($"SELECT * FROM product_lots WHERE product_id = {id.ToString()} FOR UPDATE").AsTracking().LoadAsync(ct);
        return product;
    }
    public Task<bool> IsActiveUser(Guid id, CancellationToken ct) => db.Users.AsNoTracking().AnyAsync(u => u.Id == id && u.Active, ct);
    public void AddMovements(IReadOnlyList<InventoryMovement> movements) => db.InventoryMovements.AddRange(movements);
    public async Task<T> Execute<T>(Func<Task<T>> action, CancellationToken ct)
    {
        if (db.ChangeTracker.HasChanges() || db.Database.CurrentTransaction is not null)
            throw new InvalidOperationException("Se requiere una unidad de trabajo limpia.");
        db.ChangeTracker.Clear();
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
            var result = await action();
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return result;
        }
        catch (DbUpdateConcurrencyException)
        {
            db.ChangeTracker.Clear();
            throw new OperationsException("El inventario cambio durante la conciliacion. Consulte el estado y reintente.", true);
        }
        catch (Exception e) when (e is MySqlException { Number: 1213 or 1205 or 1062 or 1452 } || e.InnerException is MySqlException { Number: 1213 or 1205 or 1062 or 1452 })
        {
            db.ChangeTracker.Clear();
            throw new OperationsException("Conflicto de persistencia; consulte la conciliacion antes de reintentar.", true);
        }
        catch (OverflowException)
        {
            db.ChangeTracker.Clear();
            throw new OperationsException("La cantidad supera la capacidad del inventario.", true);
        }
        catch { db.ChangeTracker.Clear(); throw; }
    }
}