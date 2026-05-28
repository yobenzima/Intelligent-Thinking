using AuditNow.Core;
using AuditNow.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/location")]
    [ApiController]
    public class LocationController : ApiController
    {
        private readonly IEntityService<Location> mLocationService;
        private readonly ILogger<LocationController> mLogger;

        #region Constructor
        public LocationController(IEntityService<Location> locationService, ILogger<LocationController> logger)
        {
            mLocationService = locationService;
            mLogger = logger;
        }
        #endregion

        #region Read Methods

        [HttpGet("GetAllLocations")]
        public IActionResult GetAllLocations()
        {
            var tLocations = mLocationService.GetAll();
            return Ok(tLocations);
        }

        [HttpGet("GetAllLocationsAsync")]
        public async Task<IActionResult> GetAllLocationsAsync()
        {
            var tLocations = await mLocationService.GetAllAsync();
            return Ok(tLocations);
        }

        [HttpGet("GetLocationById")]
        public IActionResult GetLocationById(int id)
        {
            var tLocation = mLocationService.GetById(id);
            return Ok(tLocation);
        }

        [HttpGet("GetLocationByIdAsync")]
        public async Task<IActionResult> GetLocationByIdAsync(int id)
        {
            var tLocation = await mLocationService.GetByIdAsync(id);
            return Ok(tLocation);
        }

        // GET api/location/GetLocationsPaged?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetLocationsPaged/{skip:int?}/{take:int?}")]
        public IActionResult GetLocationsPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<Location> tPaged;

            if(!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = mLocationService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if(active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = mLocationService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                var tAllRecords = mLocationService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<Location>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        // GET api/location/GetLocationsPagedAsync?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetLocationsPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetLocationsPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<Location> tPaged;

            if (!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = await mLocationService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = await mLocationService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                var tAllRecords = await mLocationService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<Location>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        #endregion

        #region Create Methods

        [Authorize(Roles = "Admin, Manager")]
        [HttpPost("InsertLocation")]
        public IActionResult InsertLocation([FromBody] Location location)
        {
            if (location == null)
            {
                mLogger.LogWarning("InsertLocation received null location");
                return BadRequest(new { message = "Invalid data received" });
            }

            try
            {
                var tResult = mLocationService.Insert(location);
                mLogger.LogInformation("Successfully inserted Location with ID: {Id}", tResult);
                return Ok(tResult);
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error inserting location");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while inserting the location", error = ex.Message });
            }
        }

        [Authorize(Roles = "Admin, Manager")]
        [HttpPost("InsertLocationAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> InsertLocationAsync([FromBody] Location location)
        {
            mLogger.LogInformation("Creating new Location: {Name}", location?.LocationName);

            if (location is null)
            {
                mLogger.LogWarning("InsertLocationAsync received null location");
                return BadRequest(new 
                { 
                    success = false, 
                    message = "Invalid data received" 
                });
            }

            try
            {
                // Set system fields
                location.Active = true;
                location.LastUpdated = DateTime.Now;
                location.UpdatedBy = User?.Identity?.Name ?? "System";

                var tResult = await mLocationService.InsertAsync(location);

                if (tResult.IsSuccess)
                {
                    mLogger.LogInformation("Successfully created Location with ID: {Id}", tResult.Value);
                    return Ok(new 
                    { 
                        success = true, 
                        locationId = tResult.Value, 
                        message = "Location created successfully" 
                    });
                }
                else
                {
                    mLogger.LogWarning("Failed to create location: {Error}", tResult.ErrorMessage);
                    return BadRequest(new 
                    { 
                        success = false, 
                        message = $"Failed to create location: {tResult.ErrorMessage}" 
                    });
                }
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error creating location: {Name}", location.LocationName);
                return StatusCode(StatusCodes.Status500InternalServerError, new 
                { 
                    success = false, 
                    message = "An error occurred while creating the location",
                    error = ex.Message 
                });
            }
        }

        #endregion

        #region Update Methods

        [Authorize(Roles = "Admin, Manager")]
        [HttpPut("UpdateLocation/{id}")]
        public IActionResult UpdateLocation(int id, [FromBody] Location location)
        {
            if (location == null)
            {
                mLogger.LogWarning("UpdateLocation received null location");
                return BadRequest(new { message = "Invalid data received" });
            }

            try
            {
                var tResult = mLocationService.Update(id, location);
                mLogger.LogInformation("Successfully updated Location with ID: {Id}", id);
                return Ok(tResult);
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error updating location with ID: {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while updating the location", error = ex.Message });
            }
        }

        [Authorize(Roles = "Admin, Manager")]
        [HttpPut("UpdateLocationAsync/{id}")]
        [HttpPatch("PatchLocation/{id}")] // Alternative route for PATCH semantics
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateLocationAsync(int id, [FromBody] Location location)
        {
            mLogger.LogInformation("Updating Location ID: {Id} by user: {User}", id, User?.Identity?.Name ?? "System");

            if (location is null)
            {
                mLogger.LogWarning("UpdateLocationAsync received null location");
                return BadRequest(new 
                { 
                    success = false, 
                    message = "Invalid data received" 
                });
            }

            // Verify URL ID matches location ID
            if (id != location.LocationID)
            {
                mLogger.LogWarning("URL ID {UrlId} does not match location ID {LocationId}", id, location.LocationID);
                return BadRequest(new 
                { 
                    success = false, 
                    message = "ID in URL does not match ID in request body" 
                });
            }

            try
            {
                // Check if the location exists
                var tExistingLocation = await mLocationService.GetByIdAsync(id);

                if (tExistingLocation is null)
                {
                    mLogger.LogWarning("Location with ID {Id} not found", id);
                    return NotFound(new 
                    { 
                        success = false, 
                        message = $"Location with ID {id} not found." 
                    });
                }

                // Set system fields
                location.LastUpdated = DateTime.Now;
                location.UpdatedBy = User?.Identity?.Name ?? "System";

                var tResult = await mLocationService.UpdateAsync(id, location);

                if (tResult.IsSuccess)
                {
                    mLogger.LogInformation("Successfully updated Location with ID: {Id}", id);
                    return Ok(new 
                    { 
                        success = true, 
                        locationId = id, 
                        message = "Location updated successfully" 
                    });
                }
                else
                {
                    mLogger.LogWarning("Failed to update location with ID {Id}: {Error}", id, tResult.ErrorMessage);
                    return BadRequest(new 
                    { 
                        success = false, 
                        message = $"Failed to update location: {tResult.ErrorMessage}" 
                    });
                }
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error updating location with ID: {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new 
                { 
                    success = false, 
                    message = "An error occurred while updating the location",
                    error = ex.Message 
                });
            }
        }

        #endregion

        #region Delete Methods

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteLocation")]
        public IActionResult DeleteLocation([FromBody] Location location)
        {
            if (location == null)
            {
                mLogger.LogWarning("DeleteLocation received null location");
                return BadRequest(new { message = "Invalid data received" });
            }

            try
            {
                mLocationService.Delete(location);
                mLogger.LogInformation("Successfully deleted Location with ID: {Id}", location.LocationID);
                return Ok();
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error deleting location with ID: {Id}", location.LocationID);
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while deleting the location", error = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteLocationAsync/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteLocationAsync(int id)
        {
            try
            {
                // Check if the location exists
                var tLocation = await mLocationService.GetByIdAsync(id);

                if (tLocation == null)
                {
                    mLogger.LogWarning("Location with ID {Id} not found", id);
                    return NotFound(new 
                    { 
                        success = false, 
                        message = $"Location with ID {id} not found." 
                    });
                }

                // Perform the delete operation
                var tResult = await mLocationService.DeleteAsync(tLocation);

                if (tResult.IsSuccess)
                {
                    mLogger.LogInformation("Successfully deleted location with ID {Id}", id);
                    return Ok(new 
                    { 
                        success = true, 
                        message = "Location deleted successfully.", 
                        deletedId = id 
                    });
                }
                else
                {
                    mLogger.LogWarning("Failed to delete location with ID {Id}. No rows affected.", id);
                    return BadRequest(new 
                    { 
                        success = false, 
                        message = "Failed to delete location. No rows affected." 
                    });
                }
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error deleting location with ID {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new 
                { 
                    success = false, 
                    message = "An error occurred while deleting the location.", 
                    error = ex.Message 
                });
            }
        }

        #endregion
    }
}
