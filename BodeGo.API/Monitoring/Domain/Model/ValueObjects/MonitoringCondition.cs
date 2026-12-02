namespace BodeGo.API.Monitoring.Domain.Model.ValueObjects;
// Condiciones de evaluacion; no altera los valores persistidos de AlertType.
public enum MonitoringCondition { LowStock, OutOfStock, ExpiringLot, ExpiredLot }