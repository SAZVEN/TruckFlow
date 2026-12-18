using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var loads = await _dbContext.Loads
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new
            {
                x.Id,
                x.Title,
                x.WeightInKg,
                x.SuggestedPrice,
                x.Status
            })
            .ToListAsync(cancellationToken);

        return Ok(loads);
    }
}