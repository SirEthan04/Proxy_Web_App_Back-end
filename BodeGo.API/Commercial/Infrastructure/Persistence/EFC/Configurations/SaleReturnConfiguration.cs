using BodeGo.API.Commercial.Domain.Model.Aggregates;
using BodeGo.API.IAM.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace BodeGo.API.Commercial.Infrastructure.Persistence.EFC.Configurations;
public class SaleReturnConfiguration : IEntityTypeConfiguration<SaleReturn>
{
    public void Configure(EntityTypeBuilder<SaleReturn> builder)
    {
        builder.ToTable("sale_returns", t => t.HasCheckConstraint("ck_sale_returns_reason", "CHAR_LENGTH(TRIM(reason)) > 0"));
        builder.HasKey(r => r.Id); builder.Property(r => r.Id).ValueGeneratedNever();
        builder.Property(r => r.RequestHash).HasMaxLength(64).IsRequired();
        builder.Property(r => r.Reason).HasMaxLength(255).IsRequired();
        builder.HasIndex(r => new { r.SaleId, r.IdempotencyKey }).IsUnique();
        builder.HasOne<Sale>().WithMany().HasForeignKey(r => r.SaleId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(r => r.Items).WithOne().HasForeignKey(i => new { i.ReturnId, i.SaleId })
            .HasPrincipalKey(r => new { r.Id, r.SaleId }).OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(r => r.Items).HasField("_items").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
