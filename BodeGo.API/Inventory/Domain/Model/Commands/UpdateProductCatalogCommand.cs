namespace BodeGo.API.Inventory.Domain.Model.Commands;
public sealed record UpdateProductCatalogCommand(Guid Id, Guid CategoryId, string Name, int ExpectedVersion);
