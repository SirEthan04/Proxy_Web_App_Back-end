namespace BodeGo.API.Inventory.Application.Model.Results;
public sealed record StockCardMovement(Guid Id, DateTime CreatedAt, string MovementType,
    int QuantityDelta, Guid? LotId, string SourceType, string SourceId);
public sealed record StockCardSnapshot(int CurrentStock, IReadOnlyList<StockCardMovement> Movements);
public sealed record StockCardRow(Guid Id, DateTime CreatedAt, string MovementType, long Entry, long Exit,
    long? EstimatedOpeningBalance, long? EstimatedClosingBalance, Guid? LotId, string SourceType, string SourceId);
public sealed record StockCardResult(Guid ProductId, int CurrentStock, long RecordedNetMovement,
    long InferredUnrecordedOpeningBalance, bool HistoricalCompletenessVerified,
    IReadOnlyList<string> Warnings, int Page, int PageSize, int TotalItems, long? EstimatedPeriodOpeningBalance, IReadOnlyList<StockCardRow> Items);
