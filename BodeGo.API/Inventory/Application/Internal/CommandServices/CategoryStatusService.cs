using BodeGo.API.Inventory.Application.Model.Results;
using BodeGo.API.Inventory.Domain;
using BodeGo.API.Inventory.Domain.Exceptions;
using BodeGo.API.Inventory.Domain.Model.Commands;
namespace BodeGo.API.Inventory.Application.Internal.CommandServices;
public partial class InventoryMaintenanceService
{
    public async Task<CategoryResult> Handle(ChangeCategoryStatusCommand command, CancellationToken ct)
    {
        InventoryValidation.Id(command.Id);
        var category = await repository.LoadCategory(command.Id, ct)
            ?? throw new InventoryMaintenanceException("No se encontro la categoria.", 404);
        if (command.Active) category.Activate(); else category.Deactivate();
        await repository.Save(ct);
        return CategoryResult.From(category);
    }
}
