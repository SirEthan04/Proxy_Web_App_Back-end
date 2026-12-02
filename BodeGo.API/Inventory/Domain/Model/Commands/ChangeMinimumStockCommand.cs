namespace BodeGo.API.Inventory.Domain.Model.Commands;
public sealed record ChangeMinimumStockCommand(Guid Id, int MinimumStock, int ExpectedVersion);
