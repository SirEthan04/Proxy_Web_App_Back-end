using BodeGo.API.Inventory.Application.Model.Results;
using BodeGo.API.Inventory.Domain.Model.Commands;
namespace BodeGo.API.Inventory.Application.Services;
public interface IInventoryMaintenanceService
{
    Task<CategoryResult> Handle(ChangeCategoryStatusCommand command, CancellationToken ct);
    Task Handle(DeleteCategoryCommand command, CancellationToken ct);
    Task<ProductResult> Handle(UpdateProductCatalogCommand command, CancellationToken ct);
    Task<ProductResult> Handle(ChangeSalePriceCommand command, CancellationToken ct);
    Task<ProductResult> Handle(ChangeMinimumStockCommand command, CancellationToken ct);
    Task<ProductResult> Handle(ChangeProductStatusCommand command, CancellationToken ct);
    Task<CategoryResult> Handle(UpdateCategoryCommand command, CancellationToken ct);
}
