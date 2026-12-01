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
namespace BodeGo.API.Monitoring.Infrastructure.Persistence.EFC.Configurations;

public class AlertConfiguration : IEntityTypeConfiguration<Alert>
{
    public void Configure(EntityTypeBuilder<Alert> builder)
    {
        builder.ToTable("alerts", table =>
        {
            table.HasCheckConstraint("ck_alerts_managed", "(`condition` IS NULL AND evidence_json IS NULL AND evaluation_id IS NULL AND active_key IS NULL AND resolved_at IS NULL AND resolution_reason IS NULL AND status <> 'Resolved') OR (`condition` IS NOT NULL AND evidence_json IS NOT NULL AND JSON_VALID(evidence_json) AND evaluation_id IS NOT NULL AND ((status <> 'Resolved' AND active_key IS NOT NULL AND resolved_at IS NULL AND resolution_reason IS NULL) OR (status = 'Resolved' AND active_key IS NULL AND resolved_at IS NOT NULL AND resolved_at >= created_at AND resolution_reason IS NOT NULL AND (attended_at IS NULL OR resolved_at >= attended_at))))");
            table.HasCheckConstraint("ck_alerts_condition", "`condition` IS NULL OR (`condition` = 'LowStock' AND alert_type = 'LowStock' AND lot_id IS NULL) OR (`condition` = 'OutOfStock' AND alert_type = 'OutOfStock' AND lot_id IS NULL) OR (`condition` IN ('ExpiringLot','ExpiredLot') AND alert_type = 'Expiration' AND lot_id IS NOT NULL)");
            table.HasCheckConstraint("ck_alerts_type", "alert_type IN ('LowStock', 'OutOfStock', 'Expiration')");
            table.HasCheckConstraint("ck_alerts_status", "status IN ('Pending', 'Attended', 'Resolved')");
            table.HasCheckConstraint("ck_alerts_attendance", "((attended_at IS NULL AND attended_by_user_id IS NULL AND status <> 'Attended') OR (attended_at IS NOT NULL AND attended_by_user_id IS NOT NULL AND attended_at >= created_at AND status <> 'Pending'))");
            table.HasCheckConstraint("ck_alerts_expiration", "alert_type <> 'Expiration' OR lot_id IS NOT NULL");
            table.HasCheckConstraint("ck_alerts_message", "CHAR_LENGTH(TRIM(message)) > 0");
        });
        builder.HasIndex(x => x.ActiveKey).IsUnique();
        builder.Property(x => x.ActiveKey).HasMaxLength(100);
        builder.Property(x => x.Condition).HasConversion<string>().HasMaxLength(30);
        builder.Property(x => x.EvidenceJson).HasColumnType("longtext");
        builder.Property(x => x.ResolutionReason).HasMaxLength(255);
        builder.HasOne<AlertEvaluation>().WithMany().HasForeignKey(x => x.EvaluationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.AlertType).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(25).IsRequired();
        builder.Property(x => x.Message).HasMaxLength(255).IsRequired();
        builder.HasOne<Product>().WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductLot>().WithMany()
            .HasForeignKey(x => new { x.LotId, x.ProductId })
            .HasPrincipalKey(x => new { x.Id, x.ProductId })
            .IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.AttendedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.Status, x.AlertType, x.CreatedAt });
    }
}
