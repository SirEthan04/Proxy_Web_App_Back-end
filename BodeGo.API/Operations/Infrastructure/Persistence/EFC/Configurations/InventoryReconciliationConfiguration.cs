using BodeGo.API.Operations.Domain.Model.Aggregates;
using BodeGo.API.IAM.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace BodeGo.API.Operations.Infrastructure.Persistence.EFC.Configurations;
public class InventoryReconciliationConfiguration : IEntityTypeConfiguration<InventoryReconciliation>
{
    public void Configure(EntityTypeBuilder<InventoryReconciliation> b)
    {
        b.ToTable("inventory_reconciliations", t => t.HasCheckConstraint("ck_reconciliations_reason", "CHAR_LENGTH(TRIM(reason)) > 0"));
        b.HasKey(r => r.Id); b.Property(r => r.Id).ValueGeneratedNever();
        b.Property(r => r.Reason).HasMaxLength(255).IsRequired();
        b.Property(r => r.RequestHash).HasMaxLength(64).IsRequired();
        b.HasIndex(r => r.CountId).IsUnique();
        b.HasIndex(r => new { r.CountId, r.IdempotencyKey }).IsUnique();
        b.HasAlternateKey(r => new { r.Id, r.CountId });
        b.HasOne<InventoryCount>().WithMany().HasForeignKey(r => r.CountId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Restrict);
        b.HasMany(r => r.Items).WithOne().HasForeignKey(i => new { i.ReconciliationId, i.CountId })
            .HasPrincipalKey(r => new { r.Id, r.CountId }).OnDelete(DeleteBehavior.Restrict);
        b.Navigation(r => r.Items).HasField("_items").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}