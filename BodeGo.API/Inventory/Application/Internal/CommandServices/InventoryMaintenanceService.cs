using BodeGo.API.Inventory.Application.Model.Results;
using BodeGo.API.Inventory.Application.Services;
using BodeGo.API.Inventory.Domain;
using BodeGo.API.Inventory.Domain.Exceptions;
using BodeGo.API.Inventory.Domain.Model.Commands;
using BodeGo.API.Inventory.Domain.Repositories;
namespace BodeGo.API.Inventory.Application.Internal.CommandServices;
public partial class InventoryMaintenanceService(IInventoryMaintenanceRepository repository) : IInventoryMaintenanceService
{
    public async Task<CategoryResult> Handle(UpdateCategoryCommand command, CancellationToken ct)
    {
        InventoryValidation.Id(command.Id);
        var category = await repository.LoadCategory(command.Id, ct)
            ?? throw new InventoryMaintenanceException("No se encontro la categoria.", 404);
        category.Update(command.Name, command.Description);
        if (await repository.DuplicateCategory(category.Id, category.Name, ct))
            throw new InventoryMaintenanceException("El nombre de categoria ya esta registrado.", 409);
        await repository.Save(ct);
        return CategoryResult.From(category);
    }
}
