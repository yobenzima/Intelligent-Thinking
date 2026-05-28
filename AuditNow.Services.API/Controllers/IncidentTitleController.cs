using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Services.API.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/incidenttitle")]
    [ApiController]
    public class IncidentTitleController : ApiController
    {
        private readonly IEntityService<IncidentTitle> mIncidentTitleService;
        private readonly ILogger<IncidentTitleController> mLogger;

        #region Ctr
        public IncidentTitleController(IEntityService<IncidentTitle> incidentTitleService, ILogger<IncidentTitleController> logger)
        {
            mIncidentTitleService = incidentTitleService;
            mLogger = logger;
        }
        #endregion

        #region Methods
        [HttpGet("GetAllIncidentTitles")]
        public IActionResult GetAllIncidentTitles()
        {
            var tIncidentTitles = mIncidentTitleService.GetAll();
            return Ok(tIncidentTitles);
        }

        [HttpGet("GetAllIncidentTitlesAsync")]
        public async Task<IActionResult> GetAllIncidentTitlesAsync()
        {
            var tIncidentTitles = await mIncidentTitleService.GetAllAsync();
            return Ok(tIncidentTitles);
        }

        [HttpGet("GetIncidentTitleById")]
        public IActionResult GetIncidentTitleById(int id)
        {
            var tIncidentTitle = mIncidentTitleService.GetById(id);
            return Ok(tIncidentTitle);
        }

        [HttpGet("GetIncidentTitleByIdAsync")]
        public async Task<IActionResult> GetIncidentTitleByIdAsync(int id)
        {
            var tIncidentTitle = await mIncidentTitleService.GetByIdAsync(id);
            return Ok(tIncidentTitle);
        }

        [HttpPost("InsertIncidentTitle")]
        public IActionResult InsertIncidentTitle([FromBody] IncidentTitle incidentTitle)
        {
            var tIncidentTitleId = mIncidentTitleService.Insert(incidentTitle);
            return Ok(tIncidentTitleId);
        }

        [HttpPost("InsertIncidentTitleAsync")]
        public async Task<IActionResult> InsertIncidentTitleAsync([FromBody] IncidentTitle incidentTitle)
        {
            if (incidentTitle is null)
                return this.ToActionResult(this.FailureResult<int>(
                    "Invalid data received.",
                    ErrorCodes.InvalidRequest,
                    "Create request payload was null."));

            try
            {
                var tIncidentTitleId = await mIncidentTitleService.InsertAsync(incidentTitle);
                if (tIncidentTitleId.IsSuccess && string.IsNullOrWhiteSpace(tIncidentTitleId.Message))
                    tIncidentTitleId = this.SuccessResult(tIncidentTitleId.Value, "Incident title created successfully.");

                return this.ToActionResult(tIncidentTitleId);
            }
            catch (Exception ex)
            {
                return this.ToActionResult(this.FailureResult<int>(
                    "An unexpected error occurred while creating incident title.",
                    ErrorCodes.InternalError,
                    ex.Message));
            }
        }

        [HttpPut("UpdateIncidentTitle/{id}")]
        public IActionResult UpdateIncidentTitle(int id, [FromBody] IncidentTitle incidentTitle)
        {
            var tResult = mIncidentTitleService.Update(id, incidentTitle);
            return Ok(tResult);
        }

        [HttpPut("UpdateIncidentTitleAsync/{id}")]
        public async Task<IActionResult> UpdateIncidentTitleAsync(int id, [FromBody] IncidentTitle incidentTitle)
        {
            if (incidentTitle is null)
                return this.ToActionResult(this.FailureResult<int>(
                    "Invalid data received.",
                    ErrorCodes.InvalidRequest,
                    "Update request payload was null."));

            if (id != incidentTitle.IncidentTitleID)
                return this.ToActionResult(this.FailureResult<int>(
                    "ID in URL does not match ID in request body.",
                    ErrorCodes.IDMismatch,
                    $"URL id '{id}' does not match payload id '{incidentTitle.IncidentTitleID}'."));

            try
            {
                var tExisting = await mIncidentTitleService.GetByIdAsync(id);
                if (tExisting is null)
                    return this.ToActionResult(this.FailureResult<int>(
                        $"Incident title with ID {id} not found.",
                        ErrorCodes.NotFound));

                var tResult = await mIncidentTitleService.UpdateAsync(id, incidentTitle);
                if (tResult.IsSuccess && string.IsNullOrWhiteSpace(tResult.Message))
                    tResult = this.SuccessResult(tResult.Value, "Incident title updated successfully.");

                return this.ToActionResult(tResult);
            }
            catch (Exception ex)
            {
                return this.ToActionResult(this.FailureResult<int>(
                    "An unexpected error occurred while updating incident title.",
                    ErrorCodes.InternalError,
                    ex.Message));
            }
        }

        [HttpDelete("DeleteIncidentTitle")]
        public IActionResult DeleteIncidentTitle([FromBody] IncidentTitle incidentTitle)
        {
            mIncidentTitleService.Delete(incidentTitle);
            return Ok();
        }

        [HttpDelete("DeleteIncidentTitleAsync")]
        public async Task<IActionResult> DeleteIncidentTitleAsync([FromBody] IncidentTitle incidentTitle)
        {
            await mIncidentTitleService.DeleteAsync(incidentTitle);
            return Ok();
        }

        // GET api/incidenttitle/GetIncidentTitlesPaged?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetIncidentTitlesPagedAsync/{skip:int?}/{take:int?}")]
        public IActionResult GetIncidentTitlesPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<IncidentTitle> tPaged;

            if (!active.HasValue)
                tPaged = mIncidentTitleService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                tPaged = mIncidentTitleService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                var tAllRecords = mIncidentTitleService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();
                tPaged = new PagedList<IncidentTitle>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new { result = tPaged.ToList(), count = tPaged.TotalCount });
        }

        // GET api/incidenttitle/GetIncidentTitlesPagedAsync?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetIncidentTitlesPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetIncidentTitlesPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<IncidentTitle> tPaged;

            if (!active.HasValue)
                tPaged = await mIncidentTitleService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                tPaged = await mIncidentTitleService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                var tAllRecords = await mIncidentTitleService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();
                tPaged = new PagedList<IncidentTitle>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new { result = tPaged.ToList(), count = tPaged.TotalCount });
        }
        #endregion
    }
}