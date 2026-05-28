using AuditNow.Core;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.GeoLocations;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/geolocation")]
[ApiController]
public class GeoLocationController : ApiController
{
    private readonly IEntityService<GeoLocation> mGeoLocationService;
    private readonly ILogger<GeoLocationController> mLogger;

    public GeoLocationController(
        IEntityService<GeoLocation> geoLocationService,
        ILogger<GeoLocationController> logger)
    {
        mGeoLocationService = geoLocationService;
        mLogger = logger;
    }

    [HttpGet("GetAllGeoLocations")]
    public IActionResult GetAllGeoLocations()
    {
        var tGeoLocations = mGeoLocationService.GetAll();
        return Ok(tGeoLocations);
    }

    [HttpGet("GetAllGeoLocationsAsync")]
    public async Task<IActionResult> GetAllGeoLocationsAsync()
    {
        var tGeoLocations = await mGeoLocationService.GetAllAsync();
        return Ok(tGeoLocations);
    }

    [HttpGet("GetGeoLocationById")]
    public IActionResult GetGeoLocationById(int id)
    {
        var tGeoLocation = mGeoLocationService.GetById(id);
        return Ok(tGeoLocation);
    }

    [HttpGet("GetGeoLocationByIdAsync")]
    public async Task<IActionResult> GetGeoLocationByIdAsync(int id)
    {
        var tGeoLocation = await mGeoLocationService.GetByIdAsync(id);
        return Ok(tGeoLocation);
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetGeoLocationsPaged/{skip:int?}/{take:int?}")]
    public IActionResult GetGeoLocationsPaged(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = tPageSize > 0 ? (skip / tPageSize) : 0;

        IPagedList<GeoLocation> tPaged;

        if (!active.HasValue)
            tPaged = mGeoLocationService.GetPaged(tPageIndex, tPageSize, showHidden: true);
        else if (active.Value)
            tPaged = mGeoLocationService.GetPaged(tPageIndex, tPageSize, showHidden: false);
        else
        {
            var tAllRecords = mGeoLocationService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(gl => !gl.Active).ToList();
            tPaged = new PagedList<GeoLocation>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetGeoLocationsPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetGeoLocationsPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = tPageSize > 0 ? (skip / tPageSize) : 0;

        IPagedList<GeoLocation> tPaged;

        if (!active.HasValue)
            tPaged = await mGeoLocationService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
        else if (active.Value)
            tPaged = await mGeoLocationService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
        else
        {
            var tAllRecords = await mGeoLocationService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(gl => !gl.Active).ToList();
            tPaged = new PagedList<GeoLocation>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpPost("InsertGeoLocationAsync")]
    public async Task<IActionResult> InsertGeoLocationAsync([FromBody] CreateGeoLocationRequest request)
    {
        if (request is null)
            return BadRequest(new { message = "Invalid data received." });

        var tGeoLocation = new GeoLocation
        {
            Location = request.Location,
            ParentLocationID = request.ParentLocationID,
            Active = true,
            LastUpdated = DateTime.Now,
            UpdatedBy = User?.Identity?.Name ?? "System",
            ReplID = Guid.NewGuid()
        };

        var tResult = await mGeoLocationService.InsertAsync(tGeoLocation);

        if (!tResult.IsSuccess)
        {
            mLogger.LogWarning("InsertGeoLocationAsync failed: {Error}", tResult.ErrorMessage);
            return BadRequest(new { message = tResult.ErrorMessage });
        }

        return Ok(tResult);
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpPut("UpdateGeoLocationAsync/{id}")]
    [HttpPatch("PatchGeoLocation/{id}")]
    public async Task<IActionResult> UpdateGeoLocationAsync(int id, [FromBody] UpdateGeoLocationRequest request)
    {
        if (request is null)
            return BadRequest(new { message = "Invalid data received." });

        if (id != request.LocationID)
            return BadRequest(new { message = "ID in URL does not match ID in request body." });

        var tGeoLocation = new GeoLocation
        {
            LocationID = request.LocationID,
            Location = request.Location,
            ParentLocationID = request.ParentLocationID,
            Active = request.Active,
            LastUpdated = DateTime.Now,
            UpdatedBy = User?.Identity?.Name ?? "System"
        };

        var tResult = await mGeoLocationService.UpdateAsync(id, tGeoLocation);

        if (!tResult.IsSuccess)
        {
            mLogger.LogWarning("UpdateGeoLocationAsync failed for ID {Id}: {Error}", id, tResult.ErrorMessage);
            return BadRequest(new { message = tResult.ErrorMessage });
        }

        return Ok(tResult);
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpDelete("DeleteGeoLocationAsync/{id}")]
    public async Task<IActionResult> DeleteGeoLocationAsync(int id)
    {
        var tEntity = await mGeoLocationService.GetByIdAsync(id);

        if (tEntity is null)
            return NotFound(new { message = $"GeoLocation with ID {id} not found." });

        var tResult = await mGeoLocationService.DeleteAsync(tEntity);

        if (!tResult.IsSuccess)
        {
            mLogger.LogWarning("DeleteGeoLocationAsync failed for ID {Id}: {Error}", id, tResult.ErrorMessage);
            return BadRequest(new { message = tResult.ErrorMessage });
        }

        return Ok(tResult);
    }
}
