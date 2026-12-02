namespace BodeGo.API.Inventory.Domain.Model.Queries;
public sealed record GetStockCardQuery(Guid ProductId, DateOnly? From = null, DateOnly? To = null, int Page = 1, int PageSize = 25);
