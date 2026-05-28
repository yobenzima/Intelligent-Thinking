using AuditNow.Core;
using AuditNow.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/incidentsource")]
    [ApiController]
    public class IncidentSourceController : ApiController
    {
        private readonly IEntityService<IncidentSource> mIncidentSourceService;
        private readonly ILogger<IncidentSourceController> mLogger;

        #region Ctr
        public IncidentSourceController(IEntityService<IncidentSource> incidentSourceService, ILogger<IncidentSourceController> logger)
        {
            mIncidentSourceService = incidentSourceService;
            mLogger = logger;
        }
        #endregion

        #region Methods
        [HttpGet("GetAllIncidentSources")]
        public IActionResult GetAllIncidentSources()
        {
            var tIncidentSources = mIncidentSourceService.GetAll();
            return Ok(tIncidentSources);
        }

        [HttpGet("GetAllIncidentSourcesAsync")]
        public async Task<IActionResult> GetAllIncidentSourcesAsync()
        {
            var tIncidentSources = await mIncidentSourceService.GetAllAsync();
            return Ok(tIncidentSources);
        }

        [HttpGet("GetIncidentSourceById")]
        public IActionResult GetIncidentSourceById(int id)
        {
            var tIncidentSource = mIncidentSourceService.GetById(id);
            return Ok(tIncidentSource);
        }

        [HttpGet("GetIncidentSourceByIdAsync")]
        public async Task<IActionResult> GetIncidentSourceByIdAsync(int id)
        {
            var tIncidentSource = await mIncidentSourceService.GetByIdAsync(id);
            return Ok(tIncidentSource);
        }

        [HttpPost("InsertIncidentSource")]
        public IActionResult InsertIncidentSource([FromBody] IncidentSource incidentSource)
        {
            var tIncidentSourceId = mIncidentSourceService.Insert(incidentSource);
            return Ok(tIncidentSourceId);
        }

        [HttpPost("InsertIncidentSourceAsync")]
        public async Task<IActionResult> InsertIncidentSourceAsync([FromBody] IncidentSource incidentSource)
        {
            var tIncidentSourceId = await mIncidentSourceService.InsertAsync(incidentSource);
            return Ok(tIncidentSourceId);
        }

        [HttpPut("UpdateIncidentSource/{id}")]
        public IActionResult UpdateIncidentSource(int id, [FromBody] IncidentSource incidentSource)
        {
            var tResult = mIncidentSourceService.Update(id, incidentSource);
            return Ok(tResult);
        }

        [HttpPut("UpdateIncidentSourceAsync/{id}")]
        public async Task<IActionResult> UpdateIncidentSourceAsync(int id, [FromBody] IncidentSource incidentSource)
        {
            var tResult = await mIncidentSourceService.UpdateAsync(id, incidentSource);
            return Ok(tResult);
        }

        [HttpDelete("DeleteIncidentSource")]
        public IActionResult DeleteIncidentSource([FromBody] IncidentSource incidentSource)
        {
            mIncidentSourceService.Delete(incidentSource);
            return Ok();
        }

        [HttpDelete("DeleteIncidentSourceAsync")]
        public async Task<IActionResult> DeleteIncidentSourceAsync([FromBody] IncidentSource incidentSource)
        {
            await mIncidentSourceService.DeleteAsync(incidentSource);
            return Ok();
        }

        // GET api/incidentsource/GetIncidentSourcesPaged?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetIncidentSourcesPagedAsync/{skip:int?}/{take:int?}")]
        public IActionResult GetIncidentSourcesPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<IncidentSource> tPaged;

            if(!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = mIncidentSourceService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if(active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = mIncidentSourceService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = mIncidentSourceService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<IncidentSource>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        // GET api/incidentsource/GetIncidentSourcesPagedAsync?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetIncidentSourcesPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetIncidentSourcesPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<IncidentSource> tPaged;

            if (!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = await mIncidentSourceService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = await mIncidentSourceService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = await mIncidentSourceService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<IncidentSource>(tInactiveRecords, tPageIndex, tPageSize);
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