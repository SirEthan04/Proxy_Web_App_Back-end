namespace BodeGo.API.Inventory.Domain.Model.Commands;
public sealed record ChangeProductStatusCommand(Guid Id, bool ProductStatus, int ExpectedVersion);
