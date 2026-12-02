using BodeGo.API.Monitoring.Domain.Model.ValueObjects;
namespace BodeGo.API.Monitoring.Domain.Services;
public static class StockAlertPolicy
{
    public static IReadOnlyList<AlertCandidate> Evaluate(ProductMonitoringSnapshot product,
        bool lowStockEnabled, bool outOfStockEnabled, DateTimeOffset evaluatedAt)
    {
        ArgumentNullException.ThrowIfNull(product);
        product.Validate();
        if (!product.Active) return [];
        var evidence = new MonitoringEvidence(product.Version, product.Stock, product.MinimumStock);
        if (product.Stock == 0 && outOfStockEnabled)
            return [new(product.ProductId, null, AlertType.OutOfStock, MonitoringCondition.OutOfStock,
                "Producto agotado: stock actual 0.", evaluatedAt.UtcDateTime, evidence)];
        // Agotado y stock bajo son condiciones excluyentes, aunque se desactive una regla.
        if (product.Stock > 0 && product.Stock <= product.MinimumStock && lowStockEnabled)
            return [new(product.ProductId, null, AlertType.LowStock, MonitoringCondition.LowStock,
                $"Stock bajo: {product.Stock} unidades; minimo configurado {product.MinimumStock}.", evaluatedAt.UtcDateTime, evidence)];
        return [];
    }
}