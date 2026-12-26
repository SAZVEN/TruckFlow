using TruckFlow.Application.Common.Models;

namespace TruckFlow.Application.Loads;

public interface ILoadReadStore
{
    Task<PagedResult<LoadListItemDto>>
        SearchPublishedAsync(
            SearchLoadsQuery query,
            DateTimeOffset now,
            CancellationToken cancellationToken);
}