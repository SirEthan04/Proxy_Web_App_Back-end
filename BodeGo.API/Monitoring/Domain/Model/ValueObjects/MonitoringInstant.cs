namespace BodeGo.API.Monitoring.Domain.Model.ValueObjects;
public static class MonitoringInstant
{
    // DATETIME(6): redondeo al microsegundo mas cercano; los empates suben.
    // Entregar seis decimales evita diferencias entre truncamiento del proveedor y redondeo SQL.
    public static DateTime UtcMicroseconds(DateTime value)
    {
        if (value.Kind != DateTimeKind.Utc) throw new ArgumentException("El instante debe ser UTC.", nameof(value));
        var remainder = value.Ticks % TimeSpan.TicksPerMicrosecond;
        var ticks = remainder < TimeSpan.TicksPerMicrosecond / 2
            ? value.Ticks - remainder : value.Ticks + TimeSpan.TicksPerMicrosecond - remainder;
        if (ticks > DateTime.MaxValue.Ticks) throw new ArgumentOutOfRangeException(nameof(value));
        return new DateTime(ticks, DateTimeKind.Utc);
    }
}