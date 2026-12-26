using TruckFlow.Application.Common.Models;

namespace TruckFlow.Application.Loads;

public sealed class SearchLoadsService
{
    private readonly ILoadReadStore _loadReadStore;

    private readonly TimeProvider _timeProvider;

    public SearchLoadsService(
        ILoadReadStore loadReadStore,
        TimeProvider timeProvider)
    {
        _loadReadStore = loadReadStore;

        _timeProvider = timeProvider;
    }

    public Task<PagedResult<LoadListItemDto>> SearchAsync(
        SearchLoadsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.Page is < 1 or > 100000)
        {
            throw new ArgumentOutOfRangeException(
                nameof(query.Page));
        }

        if (query.PageSize is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(query.PageSize));
        }

        var normalizedQuery = query with
        {
            Search = string.IsNullOrWhiteSpace(query.Search)
                ? null
                : query.Search.Trim()
        };

        var now = _timeProvider.GetUtcNow();

        return _loadReadStore.SearchPublishedAsync(
            normalizedQuery,
            now,
            cancellationToken);
    }
}