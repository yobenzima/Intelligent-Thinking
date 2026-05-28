using AuditNow.Core;
using AuditNow.Core.Models;
using AuditNow.Services.AuditGroups;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/reportprofile")]
    [ApiController]
    public class ReportProfileController : ApiController
    {
        private readonly IEntityService<ReportProfile> mReportProfileService;
        private readonly ILogger<ReportProfileController> mLogger;

        #region Ctr
        public ReportProfileController(IEntityService<ReportProfile> reportProfileService, ILogger<ReportProfileController> logger)
        {
            mReportProfileService = reportProfileService;
            mLogger = logger;
        }
        #endregion

        [HttpGet("GetAllReportProfiles")]
        public IActionResult GetAllReportProfiles()
        {
            var tReportProfiles = mReportProfileService.GetAll();
            return Ok(tReportProfiles);
        }

        [HttpGet("GetAllReportProfilesAsync")]
        public async Task<IActionResult> GetAllReportProfilesAsync()
        {
            var tReportProfiles = await mReportProfileService.GetAllAsync();
            return Ok(tReportProfiles);
        }

        [HttpGet("GetReportProfileById")]
        public IActionResult GetReportProfileById(int id)
        {
            var tReportProfile = mReportProfileService.GetById(id);
            return Ok(tReportProfile);
        }

        [HttpGet("GetReportProfileByIdAsync")]
        public async Task<IActionResult> GetReportProfileByIdAsync(int id)
        {
            var tReportProfile = await mReportProfileService.GetByIdAsync(id);
            return Ok(tReportProfile);
        }

        // GET api/reportprofile/GetReportProfilesPaged?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetReportProfilesPaged/{skip:int?}/{take:int?}")]
        public IActionResult GetReportProfilesPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<ReportProfile> tPaged;

            if(!active.HasValue)
                tPaged = mReportProfileService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if(active.Value)
                tPaged = mReportProfileService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                var tAllRecords = mReportProfileService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();
                tPaged = new PagedList<ReportProfile>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new { result = tPaged.ToList(), count = tPaged.TotalCount });
        }

        // GET api/reportprofile/GetReportProfilesPagedAsync?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetReportProfilesPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetReportProfilesPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<ReportProfile> tPaged;

            if (!active.HasValue)
                tPaged = await mReportProfileService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                tPaged = await mReportProfileService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                var tAllRecords = await mReportProfileService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();
                tPaged = new PagedList<ReportProfile>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new { result = tPaged.ToList(), count = tPaged.TotalCount });
        }
    }
}
