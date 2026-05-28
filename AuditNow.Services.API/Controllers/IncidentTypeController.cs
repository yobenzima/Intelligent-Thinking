using AuditNow.Core;
using AuditNow.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/incidenttype")]
    [ApiController]
    public class IncidentTypeController : ApiController
    {
        private readonly IEntityService<IncidentType> mIncidentTypeService;
        private readonly ILogger<IncidentTypeController> mLogger;

        #region Ctr
        public IncidentTypeController(IEntityService<IncidentType> incidentTypeService, ILogger<IncidentTypeController> logger)
        {
            mIncidentTypeService = incidentTypeService;
            mLogger = logger;
        }
        #endregion

        #region Methods
        [HttpGet("GetAllIncidentTypes")]
        public IActionResult GetAllIncidentTypes()
        {
            var tIncidentTypes = mIncidentTypeService.GetAll();
            return Ok(tIncidentTypes);
        }

        [HttpGet("GetAllIncidentTypesAsync")]
        public async Task<IActionResult> GetAllIncidentTypesAsync()
        {
            var tIncidentTypes = await mIncidentTypeService.GetAllAsync();
            return Ok(tIncidentTypes);
        }

        [HttpGet("GetIncidentTypeById")]
        public IActionResult GetIncidentTypeById(int id)
        {
            var tIncidentType = mIncidentTypeService.GetById(id);
            return Ok(tIncidentType);
        }

        [HttpGet("GetIncidentTypeByIdAsync")]
        public async Task<IActionResult> GetIncidentTypeByIdAsync(int id)
        {
            var tIncidentType = await mIncidentTypeService.GetByIdAsync(id);
            return Ok(tIncidentType);
        }

        [HttpPost("InsertIncidentType")]
        public IActionResult InsertIncidentType([FromBody] IncidentType incidentType)
        {
            var tIncidentTypeId = mIncidentTypeService.Insert(incidentType);
            return Ok(tIncidentTypeId);
        }

        [HttpPost("InsertIncidentTypeAsync")]
        public async Task<IActionResult> InsertIncidentTypeAsync([FromBody] IncidentType incidentType)
        {
            var tIncidentTypeId = await mIncidentTypeService.InsertAsync(incidentType);
            return Ok(tIncidentTypeId);
        }

        [HttpPut("UpdateIncidentType/{id}")]
        public IActionResult UpdateIncidentType(int id, [FromBody] IncidentType incidentType)
        {
            var tResult = mIncidentTypeService.Update(id, incidentType);
            return Ok(tResult);
        }

        [HttpPut("UpdateIncidentTypeAsync/{id}")]
        public async Task<IActionResult> UpdateIncidentTypeAsync(int id, [FromBody] IncidentType incidentType)
        {
            var tResult = await mIncidentTypeService.UpdateAsync(id, incidentType);
            return Ok(tResult);
        }

        [HttpDelete("DeleteIncidentType")]
        public IActionResult DeleteIncidentType([FromBody] IncidentType incidentType)
        {
            mIncidentTypeService.Delete(incidentType);
            return Ok();
        }

        [HttpDelete("DeleteIncidentTypeAsync")]
        public async Task<IActionResult> DeleteIncidentTypeAsync([FromBody] IncidentType incidentType)
        {
            await mIncidentTypeService.DeleteAsync(incidentType);
            return Ok();
        }

        // GET api/incidenttype/GetIncidentTypesPaged?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetIncidentTypesPagedAsync/{skip:int?}/{take:int?}")]
        public IActionResult GetIncidentTypesPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<IncidentType> tPaged;

            if(!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = mIncidentTypeService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if(active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = mIncidentTypeService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = mIncidentTypeService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<IncidentType>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        // GET api/incidenttype/GetIncidentTypesPagedAsync?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetIncidentTypesPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetIncidentTypesPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<IncidentType> tPaged;

            if (!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = await mIncidentTypeService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = await mIncidentTypeService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = await mIncidentTypeService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<IncidentType>(tInactiveRecords, tPageIndex, tPageSize);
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