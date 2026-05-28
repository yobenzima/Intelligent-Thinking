using AuditNow.Core;
using AuditNow.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/delayreason")]
    [ApiController]
    public class DelayReasonController : ApiController
    {
        private readonly IEntityService<DelayReason> mDelayReasonService;
        private readonly ILogger<DelayReasonController> mLogger;

        #region Ctr
        public DelayReasonController(IEntityService<DelayReason> delayReasonService, ILogger<DelayReasonController> logger)
        {
            mDelayReasonService = delayReasonService;
            mLogger = logger;
        }
        #endregion

        #region Methods
        [HttpGet("GetAllDelayReasons")]
        public IActionResult GetAllDelayReasons()
        {
            var tDelayReasons = mDelayReasonService.GetAll();
            return Ok(tDelayReasons);
        }

        [HttpGet("GetAllDelayReasonsAsync")]
        public async Task<IActionResult> GetAllDelayReasonsAsync()
        {
            var tDelayReasons = await mDelayReasonService.GetAllAsync();
            return Ok(tDelayReasons);
        }

        [HttpGet("GetDelayReasonById")]
        public IActionResult GetDelayReasonById(int id)
        {
            var tDelayReason = mDelayReasonService.GetById(id);
            return Ok(tDelayReason);
        }

        [HttpGet("GetDelayReasonByIdAsync")]
        public async Task<IActionResult> GetDelayReasonByIdAsync(int id)
        {
            var tDelayReason = await mDelayReasonService.GetByIdAsync(id);
            return Ok(tDelayReason);
        }

        [HttpPost("InsertDelayReason")]
        public IActionResult InsertDelayReason([FromBody] DelayReason delayReason)
        {
            var tDelayReasonId = mDelayReasonService.Insert(delayReason);
            return Ok(tDelayReasonId);
        }

        [HttpPost("InsertDelayReasonAsync")]
        public async Task<IActionResult> InsertDelayReasonAsync([FromBody] DelayReason delayReason)
        {
            var tDelayReasonId = await mDelayReasonService.InsertAsync(delayReason);
            return Ok(tDelayReasonId);
        }

        [HttpPut("UpdateDelayReason/{id}")]
        public IActionResult UpdateDelayReason(int id, [FromBody] DelayReason delayReason)
        {
            var tResult = mDelayReasonService.Update(id, delayReason);
            return Ok(tResult);
        }

        [HttpPut("UpdateDelayReasonAsync/{id}")]
        public async Task<IActionResult> UpdateDelayReasonAsync(int id, [FromBody] DelayReason delayReason)
        {
            var tResult = await mDelayReasonService.UpdateAsync(id, delayReason);
            return Ok(tResult);
        }

        [HttpDelete("DeleteDelayReason")]
        public IActionResult DeleteDelayReason([FromBody] DelayReason delayReason)
        {
            mDelayReasonService.Delete(delayReason);
            return Ok();
        }

        [HttpDelete("DeleteDelayReasonAsync")]
        public async Task<IActionResult> DeleteDelayReasonAsync([FromBody] DelayReason delayReason)
        {
            await mDelayReasonService.DeleteAsync(delayReason);
            return Ok();
        }

        // GET api/delayreason/GetDelayReasonsPaged?skip=0&take=5
        [HttpGet("GetDelayReasonsPaged/{skip:int?}/{take:int?}")]
        public IActionResult GetDelayReasonsPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<DelayReason> tPaged;

            if(!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = mDelayReasonService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if(active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = mDelayReasonService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = mDelayReasonService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<DelayReason>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        // GET api/delayreason/GetDelayReasonsPagedAsync?skip=0&take=5
        [HttpGet("GetDelayReasonsPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetDelayReasonsPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<DelayReason> tPaged;

            if (!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = await mDelayReasonService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = await mDelayReasonService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = await mDelayReasonService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<DelayReason>(tInactiveRecords, tPageIndex, tPageSize);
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