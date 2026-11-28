namespace BodeGo.API.Commercial.Domain.Model.Commands;
public sealed record CancelSaleDraftCommand(Guid Id, string ExpectedRevision);
