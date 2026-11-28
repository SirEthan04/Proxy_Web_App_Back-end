namespace BodeGo.API.Commercial.Domain.Model.Commands;
public sealed record ReturnSaleItemCommand(Guid SaleItemId, int Quantity, bool MerchandiseFit, bool RestockRequested, Guid? LotId = null);
public sealed record RegisterSaleReturnCommand(Guid SaleId, Guid IdempotencyKey, string Reason, IReadOnlyList<ReturnSaleItemCommand> Items);
