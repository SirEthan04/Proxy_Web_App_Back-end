using System.Data;
using BodeGo.API.Monitoring.Application.Services;
using BodeGo.API.Monitoring.Domain.Model.Aggregates;
using BodeGo.API.Monitoring.Domain.Model.ValueObjects;
using BodeGo.API.Monitoring.Domain.Services;
using BodeGo.API.Shared.Infrastructure.Persistence.EFC;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace BodeGo.API.Monitoring.Infrastructure.Persistence.EFC;
public sealed class MonitoringStore(BodeGoDbContext db) : IMonitoringStore
{
    public Task<AlertRules> ReadRules(CancellationToken ct) => db.AlertRules.AsNoTracking().SingleAsync(r => r.Id == 1,ct);
    public Task<AlertEvaluation?> FindEvaluation(Guid key,CancellationToken ct) => db.AlertEvaluations.AsNoTracking().SingleOrDefaultAsync(e=>e.IdempotencyKey==key,ct);
    public async Task<InventoryMonitoringData> ReadInventory(CancellationToken ct)
    {
        // Todas las lecturas planas comparten la misma fotografia RepeatableRead.
        if(await db.Products.CountAsync(ct)>5000 || await db.ProductLots.CountAsync(ct)>20000)
            throw new MonitoringConflictException("La evaluacion admite hasta 5000 productos y 20000 lotes; requiere procesamiento por lotes para superar estos limites.");
        var products=await db.Products.AsNoTracking().OrderBy(p=>p.Id).ToArrayAsync(ct);
        var lots=await db.ProductLots.AsNoTracking().OrderBy(l=>l.Id).ToArrayAsync(ct);
        var sums=lots.GroupBy(l=>l.ProductId).ToDictionary(g=>g.Key,g=>g.Sum(l=>(long)l.QuantityAvailable));
        if(products.Any(p=>p.Stock.Value!=sums.GetValueOrDefault(p.Id)))
            throw new MonitoringConflictException("El stock no coincide con los lotes; no se generan ni resuelven alertas.");
        return new(products.Select(p=>new ProductMonitoringSnapshot(p.Id,p.Active,p.Stock.Value,p.MinimumStock.Value,p.Version)).ToArray(),
            lots.Select(l=>new LotMonitoringSnapshot(l.Id,l.ProductId,l.QuantityAvailable,l.ExpirationDate)).ToArray());
    }
    public async Task<IReadOnlyList<Alert>> LockActiveAlerts(CancellationToken ct) =>
        await db.Alerts.FromSqlRaw("SELECT * FROM alerts WHERE active_key IS NOT NULL ORDER BY id FOR UPDATE").AsTracking().ToArrayAsync(ct);
    public async Task<Alert?> LockAlert(Guid id,CancellationToken ct) =>
        (await db.Alerts.FromSqlInterpolated($"SELECT * FROM alerts WHERE id={id.ToString()} FOR UPDATE").AsTracking().ToArrayAsync(ct)).SingleOrDefault();
    public void Add(Alert alert)=>db.Alerts.Add(alert);
    public void Add(AlertEvaluation evaluation)=>db.AlertEvaluations.Add(evaluation);
    public async Task<T> Execute<T>(Func<AlertRules,Task<T>> action,CancellationToken ct)
    {
        if(db.ChangeTracker.HasChanges()||db.Database.CurrentTransaction!=null)throw new InvalidOperationException("Se requiere unidad de trabajo limpia.");
        db.ChangeTracker.Clear();
        try{
            await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead,ct);
            var rules=(await db.AlertRules.FromSqlRaw("SELECT * FROM alert_rules WHERE id=1 FOR UPDATE").AsTracking().ToArrayAsync(ct)).Single();
            var result=await action(rules);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return result;
        }
        catch(DbUpdateConcurrencyException){db.ChangeTracker.Clear();throw new MonitoringConflictException("Las reglas cambiaron; consulte su version vigente.");}
        catch(Exception e)when(e is MySqlException{Number:1062 or 1205 or 1213 or 1452}||e.InnerException is MySqlException{Number:1062 or 1205 or 1213 or 1452}){
            db.ChangeTracker.Clear();throw new MonitoringConflictException("Conflicto de persistencia; consulte el resultado antes de reintentar.");
        }
        catch{db.ChangeTracker.Clear();throw;}
    }
}