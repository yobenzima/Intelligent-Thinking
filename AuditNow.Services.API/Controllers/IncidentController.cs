using AuditNow.Core;
using AuditNow.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/incident")]
    [ApiController]
    public class IncidentController : ApiController
    {
        private readonly IEntityService<Incident> mIncidentService;
        private readonly ILogger<IncidentController> mLogger;

        #region Ctr
        public IncidentController(IEntityService<Incident> incidentService, ILogger<IncidentController> logger)
        {
            mIncidentService = incidentService;
            mLogger = logger;
        }
        #endregion

        #region Methods
        [HttpGet("GetAllIncidents")]
        public IActionResult GetAllIncidents()
        {
            var tIncidents = mIncidentService.GetAll();
            return Ok(tIncidents);
        }

        [HttpGet("GetAllIncidentsAsync")]
        public async Task<IActionResult> GetAllIncidentsAsync()
        {
            var tIncidents = await mIncidentService.GetAllAsync();
            return Ok(tIncidents);
        }

        [HttpGet("GetIncidentById")]
        public IActionResult GetIncidentById(int id)
        {
            var tIncident = mIncidentService.GetById(id);
            return Ok(tIncident);
        }

        [HttpGet("GetIncidentByIdAsync")]
        public async Task<IActionResult> GetIncidentByIdAsync(int id)
        {
            var tIncident = await mIncidentService.GetByIdAsync(id);
            return Ok(tIncident);
        }

        [HttpPost("InsertIncident")]
        public IActionResult InsertIncident([FromBody] Incident incident)
        {
            var tIncidentId = mIncidentService.Insert(incident);
            return Ok(tIncidentId);
        }

        [HttpPost("InsertIncidentAsync")]
        public async Task<IActionResult> InsertIncidentAsync([FromBody] Incident incident)
        {
            var tIncidentId = await mIncidentService.InsertAsync(incident);
            return Ok(tIncidentId);
        }

        [HttpPut("UpdateIncident/{id}")]
        public IActionResult UpdateIncident(int id, [FromBody] Incident incident)
        {
            var tResult = mIncidentService.Update(id, incident);
            return Ok(tResult);
        }

        [HttpPut("UpdateIncidentAsync/{id}")]
        public async Task<IActionResult> UpdateIncidentAsync(int id, [FromBody] Incident incident)
        {
            var tResult = await mIncidentService.UpdateAsync(id, incident);
            return Ok(tResult);
        }

        [HttpDelete("DeleteIncident")]
        public IActionResult DeleteIncident([FromBody] Incident incident)
        {
            mIncidentService.Delete(incident);
            return Ok();
        }

        [HttpDelete("DeleteIncidentAsync")]
        public async Task<IActionResult> DeleteIncidentAsync([FromBody] Incident incident)
        {
            await mIncidentService.DeleteAsync(incident);
            return Ok();
        }

        // GET api/incident/GetIncidentsPaged?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetIncidentsPagedAsync/{skip:int?}/{take:int?}")]
        public IActionResult GetIncidentsPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<Incident> tPaged;

            if(!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = mIncidentService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if(active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = mIncidentService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = mIncidentService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<Incident>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        // GET api/incident/GetIncidentsPagedAsync?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetIncidentsPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetIncidentsPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<Incident> tPaged;

            if (!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = await mIncidentService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = await mIncidentService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = await mIncidentService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<Incident>(tInactiveRecords, tPageIndex, tPageSize);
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