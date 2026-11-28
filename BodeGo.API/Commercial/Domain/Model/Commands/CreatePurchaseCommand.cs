namespace BodeGo.API.Commercial.Domain.Model.Commands;
public sealed record CommercialItemCommand(Guid ProductId, Guid? LotId, int Quantity, decimal UnitAmount, string? ReceivedLotCode = null, DateOnly? ReceivedExpirationDate = null);
public sealed record CreatePurchaseCommand(Guid UserId, IReadOnlyList<CommercialItemCommand> Items);
