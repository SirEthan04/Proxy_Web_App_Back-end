using BodeGo.API.Commercial.Domain.Model.Entities;
using BodeGo.API.Inventory.Domain.Model.Aggregates;
using BodeGo.API.Inventory.Domain.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace BodeGo.API.Commercial.Infrastructure.Persistence.EFC.Configurations;
public class SaleReturnItemConfiguration : IEntityTypeConfiguration<SaleReturnItem>
{
    public void Configure(EntityTypeBuilder<SaleReturnItem> builder)
    {
        builder.ToTable("sale_return_items", t => {
            t.HasCheckConstraint("ck_sale_return_items_quantity", "quantity > 0");
            t.HasCheckConstraint("ck_sale_return_items_restock", "restocked = 0 OR (merchandise_fit = 1 AND restock_requested = 1 AND lot_id IS NOT NULL)");
        });
        builder.HasKey(i => i.Id); builder.Property(i => i.Id).ValueGeneratedNever();
        builder.Property(i => i.DispositionReason).HasMaxLength(255).IsRequired();
        builder.HasIndex(i => new { i.ReturnId, i.SaleItemId }).IsUnique();
        builder.HasOne<SaleItem>().WithMany().HasForeignKey(i => new { i.SaleItemId, i.SaleId, i.ProductId })
            .HasPrincipalKey(i => new { i.Id, i.SaleId, i.ProductId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Product>().WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductLot>().WithMany().HasForeignKey(i => new { i.LotId, i.ProductId })
            .HasPrincipalKey(l => new { l.Id, l.ProductId }).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
    }
}
