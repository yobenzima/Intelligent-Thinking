using AuditNow.Core;
using AuditNow.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/incidentactions")]
    [ApiController]
    public class IncidentActionsController : ApiController
    {
        private readonly IEntityService<IncidentActions> mIncidentActionsService;
        private readonly ILogger<IncidentActionsController> mLogger;

        #region Ctr
        public IncidentActionsController(IEntityService<IncidentActions> incidentActionsService, ILogger<IncidentActionsController> logger)
        {
            mIncidentActionsService = incidentActionsService;
            mLogger = logger;
        }
        #endregion

        #region Methods
        [HttpGet("GetAllIncidentActions")]
        public IActionResult GetAllIncidentActions()
        {
            var tIncidentActions = mIncidentActionsService.GetAll();
            return Ok(tIncidentActions);
        }

        [HttpGet("GetAllIncidentActionsAsync")]
        public async Task<IActionResult> GetAllIncidentActionsAsync()
        {
            var tIncidentActions = await mIncidentActionsService.GetAllAsync();
            return Ok(tIncidentActions);
        }

        [HttpGet("GetIncidentActionsById")]
        public IActionResult GetIncidentActionsById(int id)
        {
            var tIncidentActions = mIncidentActionsService.GetById(id);
            return Ok(tIncidentActions);
        }

        [HttpGet("GetIncidentActionsByIdAsync")]
        public async Task<IActionResult> GetIncidentActionsByIdAsync(int id)
        {
            var tIncidentActions = await mIncidentActionsService.GetByIdAsync(id);
            return Ok(tIncidentActions);
        }

        [HttpPost("InsertIncidentActions")]
        public IActionResult InsertIncidentActions([FromBody] IncidentActions incidentActions)
        {
            var tIncidentActionsId = mIncidentActionsService.Insert(incidentActions);
            return Ok(tIncidentActionsId);
        }

        [HttpPost("InsertIncidentActionsAsync")]
        public async Task<IActionResult> InsertIncidentActionsAsync([FromBody] IncidentActions incidentActions)
        {
            var tIncidentActionsId = await mIncidentActionsService.InsertAsync(incidentActions);
            return Ok(tIncidentActionsId);
        }

        [HttpPut("UpdateIncidentActions/{id}")]
        public IActionResult UpdateIncidentActions(int id, [FromBody] IncidentActions incidentActions)
        {
            var tResult = mIncidentActionsService.Update(id, incidentActions);
            return Ok(tResult);
        }

        [HttpPut("UpdateIncidentActionsAsync/{id}")]
        public async Task<IActionResult> UpdateIncidentActionsAsync(int id, [FromBody] IncidentActions incidentActions)
        {
            var tResult = await mIncidentActionsService.UpdateAsync(id, incidentActions);
            return Ok(tResult);
        }

        [HttpDelete("DeleteIncidentActions")]
        public IActionResult DeleteIncidentActions([FromBody] IncidentActions incidentActions)
        {
            mIncidentActionsService.Delete(incidentActions);
            return Ok();
        }

        [HttpDelete("DeleteIncidentActionsAsync")]
        public async Task<IActionResult> DeleteIncidentActionsAsync([FromBody] IncidentActions incidentActions)
        {
            await mIncidentActionsService.DeleteAsync(incidentActions);
            return Ok();
        }

        // GET api/incidentactions/GetIncidentActionsPaged?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetIncidentActionsPagedAsync/{skip:int?}/{take:int?}")]
        public IActionResult GetIncidentActionsPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<IncidentActions> tPaged;

            if(!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = mIncidentActionsService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if(active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = mIncidentActionsService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = mIncidentActionsService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<IncidentActions>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        // GET api/incidentactions/GetIncidentActionsPagedAsync?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetIncidentActionsPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetIncidentActionsPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<IncidentActions> tPaged;

            if (!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = await mIncidentActionsService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = await mIncidentActionsService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = await mIncidentActionsService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<IncidentActions>(tInactiveRecords, tPageIndex, tPageSize);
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