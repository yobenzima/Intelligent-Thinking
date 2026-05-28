using AuditNow.Core;
using AuditNow.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/priority")]
    [ApiController]
    public class PriorityController : ApiController
    {
        private readonly IEntityService<Core.Models.Priority> mPrioritiesService;
        private readonly ILogger<PriorityController> mLogger;

        #region Ctr
        public PriorityController(IEntityService<Core.Models.Priority> prioritiesService, ILogger<PriorityController> logger)
        {
            mPrioritiesService = prioritiesService;
            mLogger = logger;
        }
        #endregion

        #region API Methods
        [HttpGet("GetAllPriorities")]
        public IActionResult GetAllPriorities()
        {
            var tPriorities = mPrioritiesService.GetAll();
            return Ok(tPriorities);
        }

        [HttpGet("GetAllPrioritiesAsync")]
        public async Task<IActionResult> GetAllPrioritiesAsync()
        {
            var tPriorities = await mPrioritiesService.GetAllAsync();
            return Ok(tPriorities);
        }

        [HttpGet("GetPriorityById")]
        public IActionResult GetPrioritieById(int id)
        {
            var tPriority = mPrioritiesService.GetById(id);
            return Ok(tPriority);
        }

        [HttpGet("GetPriorityByIdAsync")]
        public async Task<IActionResult> GetPriorityByIdAsync(int id)
        {
            var tPriority = await mPrioritiesService.GetByIdAsync(id);
            return Ok(tPriority);
        }

        // GET api/priority/GetPrioritiesPaged?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetPrioritiesPagedAsync/{skip:int?}/{take:int?}")]
        public IActionResult GetPrioritiesPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<Core.Models.Priority> tPaged;

            if(!active.HasValue)
                tPaged = mPrioritiesService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if(active.Value)
                tPaged = mPrioritiesService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                var tAllRecords = mPrioritiesService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();
                tPaged = new PagedList<Core.Models.Priority>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new { result = tPaged.ToList(), count = tPaged.TotalCount });
        }

        // GET api/priority/GetPrioritiesPagedAsync?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetPrioritiesPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetPrioritiesPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<Core.Models.Priority> tPaged;

            if (!active.HasValue)
                tPaged = await mPrioritiesService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                tPaged = await mPrioritiesService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                var tAllRecords = await mPrioritiesService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();
                tPaged = new PagedList<Core.Models.Priority>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new { result = tPaged.ToList(), count = tPaged.TotalCount });
        }
        #endregion
    }
}
