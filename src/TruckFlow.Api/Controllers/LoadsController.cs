using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TruckFlow.Application.Loads;
using TruckFlow.Domain.Loads;
using TruckFlow.Infrastructure.Persistence;

namespace TruckFlow.Api.Controllers;

[ApiController]
[Route("api/loads")]
public sealed class LoadsController
    : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;

    public LoadsController(
        ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("published")]
    public async Task<ActionResult<IReadOnlyList<LoadListItemDto>>>
    GetPublished(
        CancellationToken cancellationToken)
    {
        var loads = await _dbContext.Loads
            .AsNoTracking()
            .Where(x => x.Status == LoadStatus.Published)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new LoadListItemDto(
                x.Id,
                x.Title,
                x.WeightInKg,
                x.SuggestedPrice,
                x.OriginCityId,
                x.DestinationCityId,
                (int)x.Status))
            .ToListAsync(cancellationToken);

        return Ok(loads);
    }
} 