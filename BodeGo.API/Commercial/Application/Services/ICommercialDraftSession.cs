using BodeGo.API.Commercial.Domain.Model.Aggregates;
namespace BodeGo.API.Commercial.Application.Services;
public interface ICommercialDraftSession
{
    Task<T> Sale<T>(Guid id, bool replaceItems, Func<Sale, Task<T>> operation, CancellationToken ct);
    Task<T> Purchase<T>(Guid id, bool replaceItems, Func<Purchase, Task<T>> operation, CancellationToken ct);
}
