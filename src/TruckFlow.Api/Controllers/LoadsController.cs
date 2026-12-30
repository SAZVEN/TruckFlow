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

    public LoadsController(SearchLoadsService searchLoadsService)
    {
        _searchLoadsService = searchLoadsService;
    }

    /// <summary>
    /// Searches published and non-expired freight loads.
    /// </summary>
    /// <remarks>
    /// Supports filtering by origin, destination,
    /// vehicle type, weight and suggested price.
    /// </remarks>
    /// <param name="request">
    /// Search, sorting and pagination parameters.
    /// </param>
    /// <param name="cancellationToken">
    /// Request cancellation token.
    /// </param>
    /// <response code="200">
    /// Returns a paginated collection of loads.
    /// </response>
    /// <response code="400">
    /// Search parameters are invalid.
    /// </response>
    /// <response code="500">
    /// An unexpected server error occurred.
    /// </response>
    [HttpGet]
    [ProducesResponseType(
        typeof(PagedResult<LoadListItemDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PagedResult<LoadListItemDto>>> Search(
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