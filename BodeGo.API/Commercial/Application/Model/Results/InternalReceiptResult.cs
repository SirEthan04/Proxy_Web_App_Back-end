namespace BodeGo.API.Commercial.Application.Model.Results;
public sealed record ReceiptItemResult(Guid Id, Guid ProductId, string CurrentProductName, int Quantity,
    decimal UnitAmount, decimal Subtotal, Guid? LotId, string? LotCode, DateOnly? ExpirationDate);
public sealed record InternalReceiptResult(Guid Id, string DocumentType, string Status, DateTime RegisteredAt,
    Guid CreatedByUserId, string CurrentCreatorName, IReadOnlyList<Guid> ConfirmationActorIds,
    decimal Total, string Revision, bool IsTaxDocument, IReadOnlyList<ReceiptItemResult> Items);
