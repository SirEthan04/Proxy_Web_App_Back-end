namespace BodeGo.API.Inventory.Domain.Model.Commands;
public sealed record ChangeSalePriceCommand(Guid Id, decimal SalePrice, int ExpectedVersion);
