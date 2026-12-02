namespace BodeGo.API.Inventory.Domain.Model.Commands;
public sealed record UpdateCategoryCommand(Guid Id, string Name, string? Description);
