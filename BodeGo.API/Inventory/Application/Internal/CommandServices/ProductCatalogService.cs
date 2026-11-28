using BodeGo.API.Inventory.Application.Model.Results;
using BodeGo.API.Inventory.Domain;
using BodeGo.API.Inventory.Domain.Exceptions;
using BodeGo.API.Inventory.Domain.Model.Commands;
using BodeGo.API.Inventory.Domain.Model.Aggregates;
using BodeGo.API.Inventory.Domain.Model.ValueObjects;
namespace BodeGo.API.Inventory.Application.Internal.CommandServices;
public partial class InventoryMaintenanceService
{
    private async Task<Product> ProductForUpdate(Guid id, int version, CancellationToken ct)
    {
        InventoryValidation.Id(id);
        if (version < 0) throw new ArgumentOutOfRangeException(nameof(version));
        var product = await repository.LoadProduct(id, ct)
            ?? throw new InventoryMaintenanceException("No se encontro el producto.", 404);
        if (product.Version != version)
            throw new InventoryMaintenanceException("El producto cambio. Consulte su version actual y reintente.", 409);
        return product;
    }
    public async Task<ProductResult> Handle(UpdateProductCatalogCommand command, CancellationToken ct)
    {
        var product = await ProductForUpdate(command.Id, command.ExpectedVersion, ct);
        InventoryValidation.Id(command.CategoryId);
        var category = await repository.LoadCategory(command.CategoryId, ct)
            ?? throw new InventoryMaintenanceException("No se encontro la categoria indicada.", 400);
        if (!category.Active) throw new InventoryMaintenanceException("La categoria esta inactiva.", 409);
        product.UpdateCatalog(category.Id, new ProductName(command.Name));
        await repository.Save(ct);
        return ProductResult.From(product);
    }
}
