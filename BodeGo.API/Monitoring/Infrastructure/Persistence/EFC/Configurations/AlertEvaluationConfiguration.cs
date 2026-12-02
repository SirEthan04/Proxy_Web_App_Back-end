using BodeGo.API.Monitoring.Domain.Model.Aggregates;
using BodeGo.API.IAM.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace BodeGo.API.Monitoring.Infrastructure.Persistence.EFC.Configurations;
public class AlertEvaluationConfiguration : IEntityTypeConfiguration<AlertEvaluation>
{
    public void Configure(EntityTypeBuilder<AlertEvaluation> b)
    {
        b.ToTable("alert_evaluations", t => {
            t.HasCheckConstraint("ck_alert_evaluation_reason", "CHAR_LENGTH(TRIM(reason)) > 0 AND rules_version >= 0");
            t.HasCheckConstraint("ck_alert_evaluation_json", "JSON_VALID(evidence_json) AND JSON_VALID(result_json)");
        });
        b.HasKey(e => e.Id); b.Property(e => e.Id).ValueGeneratedNever();
        b.HasIndex(e => e.IdempotencyKey).IsUnique();
        b.Property(e => e.RequestHash).HasMaxLength(64).IsRequired(); b.Property(e => e.Reason).HasMaxLength(255).IsRequired();
        b.Property(e => e.EvidenceJson).HasColumnType("longtext").IsRequired(); b.Property(e => e.ResultJson).HasColumnType("longtext").IsRequired();
        b.HasOne<User>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}