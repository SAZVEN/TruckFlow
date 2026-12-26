using Microsoft.AspNetCore.Mvc;
using TruckFlow.Api.Contracts.Loads;
using TruckFlow.Application.Common.Models;
using TruckFlow.Application.Loads;

namespace TruckFlow.Api.Controllers;

[ApiController]
[Route("api/loads")]
public sealed class LoadsController : ControllerBase
{
    private readonly SearchLoadsService _searchLoadsService;

    public LoadsController(
        SearchLoadsService searchLoadsService)
    {
        _searchLoadsService = searchLoadsService;
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(PagedResult<LoadListItemDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<LoadListItemDto>>>
        Search(
            [FromQuery] SearchLoadsRequest request,
            CancellationToken cancellationToken)
    {
        var query = new SearchLoadsQuery(
            OriginCityId: request.OriginCityId,
            DestinationCityId: request.DestinationCityId,
            VehicleTypeId: request.VehicleTypeId,
            MinWeight: request.MinWeight,
            MaxWeight: request.MaxWeight,
            MinPrice: request.MinPrice,
            MaxPrice: request.MaxPrice,
            Search: request.Search,
            Sort: request.Sort,
            Page: request.Page,
            PageSize: request.PageSize);

        var result = await _searchLoadsService.SearchAsync(
            query,
            cancellationToken);

        return Ok(result);
    }
}