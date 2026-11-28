using BodeGo.API.Operations.Domain.Model.Entities;
using BodeGo.API.Inventory.Domain.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace BodeGo.API.Operations.Infrastructure.Persistence.EFC.Configurations;
public class InventoryReconciliationItemConfiguration : IEntityTypeConfiguration<InventoryReconciliationItem>
{
    public void Configure(EntityTypeBuilder<InventoryReconciliationItem> b)
    {
        b.ToTable("inventory_reconciliation_items", t => {
            t.HasCheckConstraint("ck_reconciliation_quantities", "previous_quantity >= 0 AND resulting_quantity >= 0 AND quantity_delta = resulting_quantity - previous_quantity");
            t.HasCheckConstraint("ck_reconciliation_movement", "(quantity_delta = 0 AND movement_id IS NULL) OR (quantity_delta <> 0 AND movement_id IS NOT NULL)");
        });
        b.HasKey(i => i.Id); b.Property(i => i.Id).ValueGeneratedNever();
        b.HasIndex(i => new { i.ReconciliationId, i.CountItemId }).IsUnique();
        b.HasIndex(i => i.MovementId).IsUnique();
        b.HasOne<InventoryCountItem>().WithMany().HasForeignKey(i => new { i.CountItemId, i.CountId, i.ProductId })
            .HasPrincipalKey(i => new { i.Id, i.CountId, i.ProductId }).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<ProductLot>().WithMany().HasForeignKey(i => new { i.LotId, i.ProductId })
            .HasPrincipalKey(l => new { l.Id, l.ProductId }).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<InventoryMovement>().WithMany().HasForeignKey(i => i.MovementId).OnDelete(DeleteBehavior.Restrict);
    }
}