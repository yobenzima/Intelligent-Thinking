using AuditNow.Core;
using AuditNow.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/risk")]
    [ApiController]
    public class RiskController : ApiController
    {
        private readonly IEntityService<Core.Models.Risk> mRisksService;
        private readonly ILogger<RiskController> mLogger;

        #region Ctr
        public RiskController(IEntityService<Core.Models.Risk> prioritiesService, ILogger<RiskController> logger)
        {
            mRisksService = prioritiesService;
            mLogger = logger;
        }
        #endregion

        [HttpGet("GetAllRisks")]
        public IActionResult GetAllRisks()
        {
            var tRisks = mRisksService.GetAll();
            return Ok(tRisks);
        }

        [HttpGet("GetAllRisksAsync")]
        public async Task<IActionResult> GetAllRisksAsync()
        {
            var tRisks = await mRisksService.GetAllAsync();
            return Ok(tRisks);
        }

        [HttpGet("GetRiskById")]
        public IActionResult GetRiskById(int id)
        {
            var tRisk = mRisksService.GetById(id);
            return Ok(tRisk);
        }

        [HttpGet("GetRiskByIdAsync")]
        public async Task<IActionResult> GetRiskByIdAsync(int id)
        {
            var tRisk = await mRisksService.GetByIdAsync(id);
            return Ok(tRisk);
        }

        // GET api/risk/GetRisksPaged?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetRisksPagedAsync/{skip:int?}/{take:int?}")]
        public IActionResult GetRisksPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<Core.Models.Risk> tPaged;

            if(!active.HasValue)
                tPaged = mRisksService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if(active.Value)
                tPaged = mRisksService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                var tAllRecords = mRisksService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();
                tPaged = new PagedList<Core.Models.Risk>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new { result = tPaged.ToList(), count = tPaged.TotalCount });
        }

        // GET api/risk/GetRisksPagedAsync?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetRisksPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetRisksPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<Core.Models.Risk> tPaged;

            if (!active.HasValue)
                tPaged = await mRisksService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                tPaged = await mRisksService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                var tAllRecords = await mRisksService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();
                tPaged = new PagedList<Core.Models.Risk>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new { result = tPaged.ToList(), count = tPaged.TotalCount });
        }
    }
}
