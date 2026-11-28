using BodeGo.API.Inventory.Domain;
using BodeGo.API.Inventory.Domain.Exceptions;
using BodeGo.API.Inventory.Domain.Model.Commands;
namespace BodeGo.API.Inventory.Application.Internal.CommandServices;
public partial class InventoryMaintenanceService
{
    public async Task Handle(DeleteCategoryCommand command, CancellationToken ct)
    {
        InventoryValidation.Id(command.Id);
        var category = await repository.LoadCategory(command.Id, ct)
            ?? throw new InventoryMaintenanceException("No se encontro la categoria.", 404);
        if (await repository.CategoryInUse(command.Id, ct))
            throw new InventoryMaintenanceException("La categoria tiene productos asociados. Desactivela en lugar de eliminarla.", 409);
        repository.RemoveCategory(category);
        await repository.Save(ct);
    }
}
