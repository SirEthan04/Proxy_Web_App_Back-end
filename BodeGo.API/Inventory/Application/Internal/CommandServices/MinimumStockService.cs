using BodeGo.API.Inventory.Application.Model.Results;
using BodeGo.API.Inventory.Domain.Model.Commands;
using BodeGo.API.Inventory.Domain.Model.ValueObjects;
namespace BodeGo.API.Inventory.Application.Internal.CommandServices;
public partial class InventoryMaintenanceService
{
    public async Task<ProductResult> Handle(ChangeMinimumStockCommand command, CancellationToken ct)
    {
        var product = await ProductForUpdate(command.Id, command.ExpectedVersion, ct);
        var value = new StockLevel(command.MinimumStock);
        product.ChangeMinimumStock(value);
        await repository.Save(ct);
        return ProductResult.From(product);
    }
}
