namespace BodeGo.API.Inventory.Domain.Model.Commands;
public sealed record ChangeCategoryStatusCommand(Guid Id, bool Active);
