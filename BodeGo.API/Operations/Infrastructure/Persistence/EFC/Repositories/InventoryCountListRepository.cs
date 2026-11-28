using System.Data;
using BodeGo.API.Operations.Domain.Model.Queries;
using BodeGo.API.Operations.Domain.Model.ValueObjects;
using Microsoft.EntityFrameworkCore;
namespace BodeGo.API.Operations.Infrastructure.Persistence.EFC.Repositories;
public partial class OperationsRepository
{
    public async Task<InventoryCountPage> ListCountsAsync(GetInventoryCountsQuery query, CancellationToken ct)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        var counts = context.InventoryCounts.AsNoTracking();
        if (query.From.HasValue) { var date = query.From.Value.UtcDateTime; counts = counts.Where(c => c.CountedAt >= date); }
        if (query.To.HasValue) { var date = query.To.Value.UtcDateTime; counts = counts.Where(c => c.CountedAt <= date); }
        if (query.UserId.HasValue) counts = counts.Where(c => c.UserId == query.UserId.Value);
        if (query.ProductId.HasValue) counts = counts.Where(c => c.Items.Any(i => i.ProductId == query.ProductId.Value));
        if (query.Status is not null) { var status = Enum.Parse<InventoryCountStatus>(query.Status); counts = counts.Where(c => c.Status == status); }
        var total = await counts.CountAsync(ct);
        var page = await counts.OrderByDescending(c => c.CountedAt).ThenBy(c => c.Id)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)
            .Select(c => new { c.Id, c.UserId, c.CountedAt, c.Status,
                ItemCount = c.Items.Count, DifferentItemCount = c.Items.Count(i => i.Difference != 0),
                TotalDifference = c.Items.Sum(i => (long)i.Difference) }).ToArrayAsync(ct);
        return new(query.Page, query.PageSize, total, page.Select(c => new InventoryCountSummary(c.Id, c.UserId,
            DateTime.SpecifyKind(c.CountedAt, DateTimeKind.Utc), c.Status.ToString(), c.ItemCount, c.DifferentItemCount, c.TotalDifference)).ToArray());
    }
}