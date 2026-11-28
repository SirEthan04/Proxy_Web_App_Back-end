using BodeGo.API.Inventory.Domain.Model.Aggregates;
using BodeGo.API.Operations.Domain.Exceptions;
using BodeGo.API.Operations.Domain.Model.Aggregates;
using BodeGo.API.Operations.Domain.Model.ValueObjects;
namespace BodeGo.API.Operations.Domain.Services;
public static class ReconciliationRules
{
    public static void Eligible(InventoryCount count)
    {
        if (count.Status != InventoryCountStatus.Confirmed || count.Items.Count == 0 ||
            count.Items.Any(i => !i.LotId.HasValue || !i.ExpectedProductVersion.HasValue))
            throw new OperationsException("Solo se concilian conteos confirmados con lotes explicitos y versiones capturadas.", true);
    }
    public static void Snapshot(InventoryCount count, Product product)
    {
        var items = count.Items.Where(i => i.ProductId == product.Id).ToArray();
        if (product.Stock.Value != product.Lots.Sum(l => (long)l.QuantityAvailable))
            throw new OperationsException("El stock no coincide con la suma de lotes.", true);
        if (items.Any(i => i.ExpectedProductVersion != product.Version))
            throw new OperationsException("El producto cambio desde el conteo; registre un conteo nuevo.", true);
        var finalStock = product.Stock.Value + items.Sum(i => (long)i.Difference);
        var mutations = items.Count(i => i.Difference != 0);
        if (finalStock is < 0 or > int.MaxValue || (long)product.Version + mutations > int.MaxValue)
            throw new OperationsException("El ajuste supera la capacidad del inventario o de su version.", true);
        foreach (var item in items)
        {
            var lot = product.Lots.SingleOrDefault(l => l.Id == item.LotId);
            if (lot is null || lot.QuantityAvailable != item.ExpectedQuantity)
                throw new OperationsException("El lote cambio o no pertenece al producto.", true);
        }
    }
}