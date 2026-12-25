using Microsoft.EntityFrameworkCore;
using TruckFlow.Application.Common.Models;
using TruckFlow.Application.Loads;
using TruckFlow.Domain.Loads;

namespace TruckFlow.Infrastructure.Persistence.Queries;

public sealed class EfLoadReadStore : ILoadReadStore
{
    private readonly ApplicationDbContext _dbContext;

    public EfLoadReadStore(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<LoadListItemDto>>
        SearchPublishedAsync(
            SearchLoadsQuery query,
            DateTimeOffset now,
            CancellationToken cancellationToken)
    {
        IQueryable<Load> loads = _dbContext.Loads
            .AsNoTracking()
            .Where(x =>
                x.Status == LoadStatus.Published &&
                x.ExpiresAt > now);

        if (query.OriginCityId.HasValue)
        {
            loads = loads.Where(x =>
                x.OriginCityId == query.OriginCityId.Value);
        }

        if (query.DestinationCityId.HasValue)
        {
            loads = loads.Where(x =>
                x.DestinationCityId ==
                query.DestinationCityId.Value);
        }

        if (query.VehicleTypeId.HasValue)
        {
            loads = loads.Where(x =>
                x.RequiredVehicleTypeId ==
                query.VehicleTypeId.Value);
        }

        if (query.MinWeight.HasValue)
        {
            loads = loads.Where(x =>
                x.WeightInKg >= query.MinWeight.Value);
        }

        if (query.MaxWeight.HasValue)
        {
            loads = loads.Where(x =>
                x.WeightInKg <= query.MaxWeight.Value);
        }

        if (query.MinPrice.HasValue)
        {
            loads = loads.Where(x =>
                x.SuggestedPrice >= query.MinPrice.Value);
        }

        if (query.MaxPrice.HasValue)
        {
            loads = loads.Where(x =>
                x.SuggestedPrice <= query.MaxPrice.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            loads = loads.Where(x =>
                x.Title.Contains(query.Search));
        }

        var totalCount = await loads.CountAsync(
            cancellationToken);

        var orderedLoads = query.Sort switch
        {
            LoadSort.Oldest =>
                loads.OrderBy(x => x.CreatedAt),

            LoadSort.PriceAscending =>
                loads.OrderBy(x => x.SuggestedPrice),

            LoadSort.PriceDescending =>
                loads.OrderByDescending(x => x.SuggestedPrice),

            LoadSort.WeightAscending =>
                loads.OrderBy(x => x.WeightInKg),

            LoadSort.WeightDescending =>
                loads.OrderByDescending(x => x.WeightInKg),

            _ => loads.OrderByDescending(x => x.CreatedAt)
        };

        var items = await orderedLoads
            .ThenBy(x => x.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => new LoadListItemDto(
                x.Id,
                x.Title,
                x.OriginCityId,
                x.DestinationCityId,
                x.WeightInKg,
                x.SuggestedPrice,
                x.RequiredVehicleTypeId,
                x.PickupDate,
                x.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<LoadListItemDto>(
            items,
            query.Page,
            query.PageSize,
            totalCount);
    }
}