namespace BodeGo.API.Commercial.Domain.Model.Commands;
public sealed record UpdatePurchaseDraftCommand(Guid Id, string ExpectedRevision, IReadOnlyList<CommercialItemCommand> Items);
