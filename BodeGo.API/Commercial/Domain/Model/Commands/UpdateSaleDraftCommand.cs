namespace BodeGo.API.Commercial.Domain.Model.Commands;
public sealed record UpdateSaleDraftCommand(Guid Id, string ExpectedRevision, IReadOnlyList<CommercialItemCommand> Items);
