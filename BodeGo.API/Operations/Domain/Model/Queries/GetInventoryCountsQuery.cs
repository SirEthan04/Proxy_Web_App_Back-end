namespace BodeGo.API.Operations.Domain.Model.Queries;
public record GetInventoryCountsQuery(int Page = 1, int PageSize = 20, DateTimeOffset? From = null,
    DateTimeOffset? To = null, Guid? UserId = null, Guid? ProductId = null, string? Status = null);
public record InventoryCountSummary(Guid Id, Guid UserId, DateTime CountedAt, string Status,
    int ItemCount, int DifferentItemCount, long TotalDifference);
public record InventoryCountPage(int Page, int PageSize, int TotalCount, IReadOnlyList<InventoryCountSummary> Items);