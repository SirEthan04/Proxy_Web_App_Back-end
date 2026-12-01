using BodeGo.API.Monitoring.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace BodeGo.API.Monitoring.Infrastructure.Persistence.EFC.Configurations;
public class AlertRulesConfiguration : IEntityTypeConfiguration<AlertRules>
{
    public void Configure(EntityTypeBuilder<AlertRules> b)
    {
        b.ToTable("alert_rules", t => {
            t.HasCheckConstraint("ck_alert_rules_singleton", "id = 1");
            t.HasCheckConstraint("ck_alert_rules_values", "advance_days BETWEEN 0 AND 365 AND version >= 0");
        });
        b.HasKey(r => r.Id); b.Property(r => r.Id).ValueGeneratedNever();
        b.Property(r => r.Version).IsConcurrencyToken();
        b.HasData(new AlertRules());
    }
}