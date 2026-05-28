using AuditNow.Core;
using AuditNow.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/riskprioritytype")]
    [ApiController]
    public class RiskPriorityTypeController : ApiController
    {
        private readonly IEntityService<RiskPriorityType> mRiskPriorityTypeService;
        private readonly ILogger<RiskPriorityTypeController> mLogger;

        #region Ctr
        public RiskPriorityTypeController(IEntityService<RiskPriorityType> riskPriorityTypeService, ILogger<RiskPriorityTypeController> logger)
        {
            mRiskPriorityTypeService = riskPriorityTypeService;
            mLogger = logger;
        }
        #endregion

        [HttpGet("GetAllRiskPriorityTypes")]
        public IActionResult GetAllRiskPriorityTypes()
        {
            var tRiskPriorityTypes = mRiskPriorityTypeService.GetAll();
            return Ok(tRiskPriorityTypes);
        }

        [HttpGet("GetAllRiskPriorityTypesAsync")]
        public async Task<IActionResult> GetAllRiskPriorityTypesAsync()
        {
            var tRiskPriorityTypes = await mRiskPriorityTypeService.GetAllAsync();
            return Ok(tRiskPriorityTypes);
        }

        [HttpGet("GetRiskPriorityTypeById")]
        public IActionResult GetRiskPriorityTypeById(int id)
        {
            var tRiskPriorityType = mRiskPriorityTypeService.GetById(id);
            return Ok(tRiskPriorityType);
        }

        [HttpGet("GetRiskPriorityTypeByIdAsync")]
        public async Task<IActionResult> GetRiskPriorityTypeByIdAsync(int id)
        {
            var tRiskPriorityType = await mRiskPriorityTypeService.GetByIdAsync(id);
            return Ok(tRiskPriorityType);
        }

        // GET api/riskprioritytype/GetRiskPriorityTypesPaged?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetRiskPriorityTypesPagedAsync/{skip:int?}/{take:int?}")]
        public IActionResult GetRiskPriorityTypesPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<RiskPriorityType> tPaged;

            if(!active.HasValue)
                tPaged = mRiskPriorityTypeService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if(active.Value)
                tPaged = mRiskPriorityTypeService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                var tAllRecords = mRiskPriorityTypeService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();
                tPaged = new PagedList<RiskPriorityType>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new { result = tPaged.ToList(), count = tPaged.TotalCount });
        }

        // GET api/riskprioritytype/GetRiskPriorityTypesPagedAsync?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetRiskPriorityTypesPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetRiskPriorityTypesPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<RiskPriorityType> tPaged;

            if (!active.HasValue)
                tPaged = await mRiskPriorityTypeService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                tPaged = await mRiskPriorityTypeService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                var tAllRecords = await mRiskPriorityTypeService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();
                tPaged = new PagedList<RiskPriorityType>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new { result = tPaged.ToList(), count = tPaged.TotalCount });
        }
    }
}
