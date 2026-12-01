using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BodeGo.API.IAM.Domain.Model.Aggregates;
using BodeGo.API.IAM.Domain.Model.Entities;
using BodeGo.API.Inventory.Domain.Model.Aggregates;
using BodeGo.API.Inventory.Domain.Model.Entities;
using BodeGo.API.Commercial.Domain.Model.Aggregates;
using BodeGo.API.Commercial.Domain.Model.Entities;
using BodeGo.API.Operations.Domain.Model.Aggregates;
using BodeGo.API.Operations.Domain.Model.Entities;
using BodeGo.API.Monitoring.Domain.Model.Aggregates;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
namespace BodeGo.API.Shared.Infrastructure.Persistence.EFC;

public class BodeGoDbContext(DbContextOptions<BodeGoDbContext> options) : DbContext(options)
{
    public DbSet<InventoryReconciliation> InventoryReconciliations => Set<InventoryReconciliation>();
    public DbSet<InventoryReconciliationItem> InventoryReconciliationItems => Set<InventoryReconciliationItem>();
    public DbSet<SaleReturn> SaleReturns => Set<SaleReturn>();
    public DbSet<SaleReturnItem> SaleReturnItems => Set<SaleReturnItem>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductLot> ProductLots => Set<ProductLot>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<InventoryMovement> InventoryMovements => Set<InventoryMovement>();
    public DbSet<Waste> Wastes => Set<Waste>();
    public DbSet<InventoryCount> InventoryCounts => Set<InventoryCount>();
    public DbSet<InventoryCountItem> InventoryCountItems => Set<InventoryCountItem>();
    public DbSet<BodeGo.API.Monitoring.Domain.Model.Aggregates.AlertRules> AlertRules => Set<BodeGo.API.Monitoring.Domain.Model.Aggregates.AlertRules>();
    public DbSet<BodeGo.API.Monitoring.Domain.Model.Aggregates.AlertEvaluation> AlertEvaluations => Set<BodeGo.API.Monitoring.Domain.Model.Aggregates.AlertEvaluation>();
    public DbSet<Alert> Alerts => Set<Alert>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<Guid>().HaveConversion<GuidToStringConverter>().HaveColumnType("varchar(36)").HaveMaxLength(36);
        configurationBuilder.Properties<DateTime>().HaveColumnType("datetime(6)");
        configurationBuilder.Properties<DateOnly>().HaveConversion<DateOnlyCalendarConverter>().HaveColumnType("date");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BodeGoDbContext).Assembly);
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        foreach (var property in entity.GetProperties())
        {
            property.SetColumnName(Regex.Replace(property.Name, "([a-z0-9])([A-Z])", "$1_$2").ToLowerInvariant());
        }
    }

    private readonly HashSet<Guid> _draftPurchaseRemovals = [];
    private readonly HashSet<Guid> _draftSaleRemovals = [];
    internal IDisposable AllowDraftItemReplacement(Purchase purchase)
    {
        if (Database.CurrentTransaction is null || Entry(purchase).State != EntityState.Unchanged
            || purchase.Status != BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus.Draft)
            throw new InvalidOperationException("Solo el flujo transaccional de borradores permite reemplazar detalles.");
        _draftPurchaseRemovals.UnionWith(purchase.Items.Select(i => i.Id));
        return new DraftScope(() => _draftPurchaseRemovals.Clear());
    }
    internal IDisposable AllowDraftItemReplacement(Sale sale)
    {
        if (Database.CurrentTransaction is null || Entry(sale).State != EntityState.Unchanged
            || sale.Status != BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus.Draft)
            throw new InvalidOperationException("Solo el flujo transaccional de borradores permite reemplazar detalles.");
        _draftSaleRemovals.UnionWith(sale.Items.Select(i => i.Id));
        return new DraftScope(() => _draftSaleRemovals.Clear());
    }
    private bool DraftSaleRemoval(SaleItem item) => _draftSaleRemovals.Contains(item.Id)
        && ChangeTracker.Entries<Sale>().Any(s => s.Entity.Id == item.SaleId
            && s.State != EntityState.Deleted && s.Entity.Status == BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus.Draft
            && s.OriginalValues.GetValue<BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus>(nameof(Sale.Status)) == BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus.Draft);
    private sealed class DraftScope(Action close) : IDisposable { public void Dispose() => close(); }
    private bool DraftPurchaseRemoval(PurchaseItem item) => _draftPurchaseRemovals.Contains(item.Id)
        && ChangeTracker.Entries<Purchase>().Any(p => p.Entity.Id == item.PurchaseId
            && p.State != EntityState.Deleted && p.Entity.Status == BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus.Draft
            && p.OriginalValues.GetValue<BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus>(nameof(Purchase.Status)) == BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus.Draft);
    private void ProtectHistory()
    {
        ChangeTracker.DetectChanges();
        if (ChangeTracker.Entries<BodeGo.API.Monitoring.Domain.Model.Aggregates.AlertEvaluation>().Any(e => e.State is EntityState.Modified or EntityState.Deleted)
            || ChangeTracker.Entries<BodeGo.API.Monitoring.Domain.Model.Aggregates.AlertRules>().Any(e => e.State == EntityState.Deleted)
            || ChangeTracker.Entries<Alert>().Any(e => e.State == EntityState.Deleted))
            throw new InvalidOperationException("El historial de Monitoring no se puede eliminar ni reescribir.");
        var alertChanges = new[] { nameof(Alert.Status), nameof(Alert.AttendedByUserId), nameof(Alert.AttendedAt), nameof(Alert.ActiveKey), nameof(Alert.ResolvedAt), nameof(Alert.ResolutionReason) };
        if (ChangeTracker.Entries<Alert>().Any(e => e.State == EntityState.Modified && e.Properties.Any(p => p.IsModified && !alertChanges.Contains(p.Metadata.Name))))
            throw new InvalidOperationException("La evidencia original de la alerta es inmutable.");
        if (ChangeTracker.Entries().Any(e => e.Entity is InventoryReconciliation or InventoryReconciliationItem
                && e.State is EntityState.Modified or EntityState.Deleted))
            throw new InvalidOperationException("Las conciliaciones registradas son inmutables.");
        if (ChangeTracker.Entries<InventoryReconciliationItem>().Any(e => e.State == EntityState.Added
            && !ChangeTracker.Entries<InventoryReconciliation>().Any(r => r.Entity.Id == e.Entity.ReconciliationId && r.State == EntityState.Added)))
            throw new InvalidOperationException("No se pueden agregar detalles a una conciliacion registrada.");
        if (ChangeTracker.Entries<InventoryCount>().Any(e => e.State == EntityState.Modified
                && e.OriginalValues.GetValue<BodeGo.API.Operations.Domain.Model.ValueObjects.InventoryCountStatus>(nameof(InventoryCount.Status)) != BodeGo.API.Operations.Domain.Model.ValueObjects.InventoryCountStatus.Draft)
            || ChangeTracker.Entries<InventoryCountItem>().Any(e => e.State == EntityState.Modified
                && !ChangeTracker.Entries<InventoryCount>().Any(c => c.Entity.Id == e.Entity.CountId
                    && c.OriginalValues.GetValue<BodeGo.API.Operations.Domain.Model.ValueObjects.InventoryCountStatus>(nameof(InventoryCount.Status)) == BodeGo.API.Operations.Domain.Model.ValueObjects.InventoryCountStatus.Draft)))
            throw new InvalidOperationException("Los conteos confirmados y sus detalles son inmutables.");
        if (ChangeTracker.Entries<InventoryCountItem>().Any(e => e.State == EntityState.Added
            && !ChangeTracker.Entries<InventoryCount>().Any(c => c.Entity.Id == e.Entity.CountId && c.State == EntityState.Added)))
            throw new InvalidOperationException("Los detalles solo se agregan al registrar el conteo original.");
        if (ChangeTracker.Entries<SaleReturnItem>().Any(e => e.State == EntityState.Added
            && !ChangeTracker.Entries<SaleReturn>().Any(r => r.Entity.Id == e.Entity.ReturnId && r.State == EntityState.Added)))
            throw new InvalidOperationException("No se pueden agregar detalles a una devolucion registrada.");
        if (ChangeTracker.Entries<PurchaseItem>().Any(e => e.State == EntityState.Added &&
                !ChangeTracker.Entries<Purchase>().Any(p => p.Entity.Id == e.Entity.PurchaseId
                    && p.OriginalValues.GetValue<BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus>(nameof(Purchase.Status)) == BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus.Draft))
            || ChangeTracker.Entries<SaleItem>().Any(e => e.State == EntityState.Added &&
                !ChangeTracker.Entries<Sale>().Any(s => s.Entity.Id == e.Entity.SaleId
                    && s.OriginalValues.GetValue<BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus>(nameof(Sale.Status)) == BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus.Draft)))
            throw new InvalidOperationException("No se pueden agregar detalles a documentos historicos.");
        if (ChangeTracker.Entries<Purchase>().Any(e => e.State == EntityState.Modified
                && e.OriginalValues.GetValue<BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus>(nameof(Purchase.Status)) != BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus.Draft)
            || ChangeTracker.Entries<Sale>().Any(e => e.State == EntityState.Modified
                && e.OriginalValues.GetValue<BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus>(nameof(Sale.Status)) != BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus.Draft))
            throw new InvalidOperationException("Los documentos confirmados o cancelados son inmutables.");
        if (ChangeTracker.Entries<PurchaseItem>().Any(e => e.State == EntityState.Modified &&
                !ChangeTracker.Entries<Purchase>().Any(p => p.Entity.Id == e.Entity.PurchaseId && p.OriginalValues.GetValue<BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus>(nameof(Purchase.Status)) == BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus.Draft))
            || ChangeTracker.Entries<SaleItem>().Any(e => e.State == EntityState.Modified &&
                !ChangeTracker.Entries<Sale>().Any(p => p.Entity.Id == e.Entity.SaleId && p.OriginalValues.GetValue<BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus>(nameof(Sale.Status)) == BodeGo.API.Commercial.Domain.Model.ValueObjects.CommercialStatus.Draft)))
            throw new InvalidOperationException("No se pueden modificar detalles historicos.");
        if (ChangeTracker.Entries().Any(e => (e.Entity is SaleReturn or SaleReturnItem)
            && (e.State is EntityState.Modified or EntityState.Deleted)))
            throw new InvalidOperationException("Las devoluciones registradas son inmutables.");
        if (ChangeTracker.Entries<InventoryMovement>().Any(e =>
                e.State is EntityState.Modified or EntityState.Deleted))
            throw new InvalidOperationException("Historical inventory movements cannot be changed or deleted.");
        if (ChangeTracker.Entries().Any(e => e.State == EntityState.Deleted &&
            (e.Entity is Purchase or Sale or Waste or InventoryCount or InventoryCountItem
                || e.Entity is PurchaseItem item && !DraftPurchaseRemoval(item)
                || e.Entity is SaleItem saleItem && !DraftSaleRemoval(saleItem))))
            throw new InvalidOperationException("Business history must be preserved.");
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ProtectHistory();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ProtectHistory();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
}
