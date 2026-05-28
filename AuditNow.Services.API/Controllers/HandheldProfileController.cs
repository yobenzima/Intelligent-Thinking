using AuditNow.Core;
using AuditNow.Core.Models;
using AuditNow.Services.Dropdowns;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/handheldprofile")]
    [ApiController]
    public class HandheldProfileController : ApiController
    {
        private readonly IEntityService<HandheldProfile> mHandheldProfileService;
        private readonly ILogger<HandheldProfileController> mLogger;
        private readonly DropdownHelperService mDropdownHelperService;

        #region Ctr
        public HandheldProfileController(
            IEntityService<HandheldProfile> handheldProfileService,
            ILogger<HandheldProfileController> logger,
            DropdownHelperService dropdownHelperService)
        {
            mHandheldProfileService = handheldProfileService;
            mLogger = logger;
            mDropdownHelperService = dropdownHelperService;
        }
        #endregion

        #region Methods
        [HttpGet("GetAllHandheldProfiles")]
        public IActionResult GetAllHandheldProfiles()
        {
            var tHandheldProfiles = mHandheldProfileService.GetAll();
            return Ok(tHandheldProfiles);
        }

        [HttpGet("GetAllHandheldProfilesAsync")]
        public async Task<IActionResult> GetAllHandheldProfilesAsync()
        {
            var tHandheldProfiles = await mHandheldProfileService.GetAllAsync();
            return Ok(tHandheldProfiles);
        }

        [HttpGet("GetHandheldProfileById")]
        public IActionResult GetHandheldProfileById(int id)
        {
            var tHandheldProfile = mHandheldProfileService.GetById(id);
            return Ok(tHandheldProfile);
        }

        [HttpGet("GetHandheldProfileByIdAsync")]
        public async Task<IActionResult> GetHandheldProfileByIdAsync(int id)
        {
            var tHandheldProfile = await mHandheldProfileService.GetByIdAsync(id);
            return Ok(tHandheldProfile);
        }

        [HttpGet("GetUserHandheldProfilesForComboAsync")]
        public async Task<IActionResult> GetUserHandheldProfilesForComboAsync()
        {
            var tHandheldProfiles = await mDropdownHelperService.GetUserHandheldProfilesAsync();
            return Ok(tHandheldProfiles);
        }

        [HttpPost("InsertHandheldProfile")]
        public IActionResult InsertHandheldProfile([FromBody] HandheldProfile handheldProfile)
        {
            var tHandheldProfileId = mHandheldProfileService.Insert(handheldProfile);
            return Ok(tHandheldProfileId);
        }

        [HttpPost("InsertHandheldProfileAsync")]
        public async Task<IActionResult> InsertHandheldProfileAsync([FromBody] HandheldProfile handheldProfile)
        {
            var tHandheldProfileId = await mHandheldProfileService.InsertAsync(handheldProfile);
            return Ok(tHandheldProfileId);
        }

        [HttpPut("UpdateHandheldProfile/{id}")]
        public IActionResult UpdateHandheldProfile(int id, [FromBody] HandheldProfile handheldProfile)
        {
            var tResult = mHandheldProfileService.Update(id, handheldProfile);
            return Ok(tResult);
        }

        [HttpPut("UpdateHandheldProfileAsync/{id}")]
        public async Task<IActionResult> UpdateHandheldProfileAsync(int id, [FromBody] HandheldProfile handheldProfile)
        {
            var tResult = await mHandheldProfileService.UpdateAsync(id, handheldProfile);
            return Ok(tResult);
        }

        [HttpDelete("DeleteHandheldProfile")]
        public IActionResult DeleteHandheldProfile([FromBody] HandheldProfile handheldProfile)
        {
            mHandheldProfileService.Delete(handheldProfile);
            return Ok();
        }

        [HttpDelete("DeleteHandheldProfileAsync")]
        public async Task<IActionResult> DeleteHandheldProfileAsync([FromBody] HandheldProfile handheldProfile)
        {
            await mHandheldProfileService.DeleteAsync(handheldProfile);
            return Ok();
        }

        // GET api/handheldprofile/GetHandheldProfilesPaged?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetHandheldProfilesPaged/{skip:int?}/{take:int?}")]
        public IActionResult GetHandheldProfilesPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<HandheldProfile> tPaged;

            if(!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = mHandheldProfileService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if(active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = mHandheldProfileService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = mHandheldProfileService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<HandheldProfile>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        // GET api/handheldprofile/GetHandheldProfilesPagedAsync?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetHandheldProfilesPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetHandheldProfilesPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<HandheldProfile> tPaged;

            if (!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = await mHandheldProfileService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = await mHandheldProfileService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = await mHandheldProfileService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<HandheldProfile>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }
        #endregion
    }
}