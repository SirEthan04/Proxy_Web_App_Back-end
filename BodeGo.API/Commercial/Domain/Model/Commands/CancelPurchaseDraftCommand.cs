namespace BodeGo.API.Commercial.Domain.Model.Commands;
public sealed record CancelPurchaseDraftCommand(Guid Id, string ExpectedRevision);
