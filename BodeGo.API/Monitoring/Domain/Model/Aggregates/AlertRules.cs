namespace BodeGo.API.Monitoring.Domain.Model.Aggregates;
public sealed class AlertRules
{
    public int Id { get; private set; } = 1;
    public int AdvanceDays { get; private set; } = 7;
    public bool LowStockEnabled { get; private set; } = true;
    public bool OutOfStockEnabled { get; private set; } = true;
    public bool ExpiringEnabled { get; private set; } = true;
    public bool ExpiredEnabled { get; private set; } = true;
    public int Version { get; private set; }
    public void Replace(int advanceDays, bool lowStockEnabled, bool outOfStockEnabled,
        bool expiringEnabled, bool expiredEnabled, int expectedVersion)
    {
        if (advanceDays is < 0 or > 365) throw new ArgumentException("La anticipacion debe estar entre 0 y 365 dias.");
        if (expectedVersion != Version) throw new InvalidOperationException("La configuracion cambio; consulte su version vigente.");
        var nextVersion = checked(Version + 1);
        AdvanceDays = advanceDays; LowStockEnabled = lowStockEnabled; OutOfStockEnabled = outOfStockEnabled;
        ExpiringEnabled = expiringEnabled; ExpiredEnabled = expiredEnabled; Version = nextVersion;
    }
}
