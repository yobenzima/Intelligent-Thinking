using AuditNow.Core;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Audits;
using AuditNow.CrossCutting.Identity.Authorization;
using AuditNow.Services.AuditGroups;
using AuditNow.Services.Audits;
using AuditNow.Services.Audits.Models;
using AuditNow.Services.Sites;

using AutoMapper;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System.Threading.Tasks;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/audit")]
    [ApiController]
    public class AuditController : ControllerBase
    {
        private readonly IEntityService<Audit> mAuditService;
        private readonly IEntityTreeService<Audit> mAuditTreeService;
        private readonly ILogger<AuditController> mLogger;
        private readonly IMapper mMapper;
        public AuditController(IEntityService<Audit> auditService,
                               IEntityTreeService<Audit> auditTreeService,
                               ILogger<AuditController> logger,
                               IMapper mapper)
        {
            mAuditService = auditService;
            mAuditTreeService = auditTreeService;
            mLogger = logger;
            mMapper = mapper;
        }
              
        [HttpGet("GetAllAudits")]
        public IActionResult GetAllAudits()
        {
            var tAudits = mAuditService.GetAll();
            return Ok(tAudits);
        }

        // GET api/auditapi/GetAuditsPaged?skip=0&take=5
        //[Authorize(Roles = "Admin, Manager")]
        //[Authorize]
        [HttpGet("GetAuditsPaged/{skip:int?}/{take:int?}")]
        public IActionResult GetAuditsPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<Audit> tPaged;

            if(!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = mAuditService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if(active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = mAuditService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = mAuditService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<Audit>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        // GET api/auditapi/GetAuditsPagedAsync?skip=0&take=5
        //[Authorize(Roles = "Admin, Manager")]
        //[Authorize]
        [HttpGet("GetAuditsPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetAuditsPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<Audit> tPaged;

            if(!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = await mAuditService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if(active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = await mAuditService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = await mAuditService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<Audit>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        [HttpGet("GetAllAuditsAsync")]
        public async Task<IActionResult> GetAllAuditsAsyc()
        {
            var tAudits = await mAuditService.GetAllAsync();
            return Ok(tAudits);
        }

        [HttpGet("GetAuditById")]
        public IActionResult GetAuditById(int id)
        {
            var tAudit = mAuditService.GetById(id);
            return Ok(tAudit);
        }

        [HttpGet("GetAuditByIdAsync")]
        public async Task<IActionResult> GetAuditByIdAsync(int id)
        {
            var tAudit = await mAuditService.GetByIdAsync(id);
            return Ok(tAudit);
        }

        [HttpGet("GetAuditsByGroupIdAsync")]
        public async Task<IActionResult> GetAuditsByGroupIdAsync(int auditGroupId)
        {
            // This keeps the API contract simple: return every audit for the group and let the caller decide how to use it.
            var tAudits = await mAuditService.GetAllAsync().ConfigureAwait(false);
            var tGroupAudits = tAudits.Where(a => a.AuditGroupID == auditGroupId).ToList();
            return Ok(tGroupAudits);
        }

        [HttpGet("GetAuditTreeById/{id}")]
        public IActionResult GetAuditTreeById(int id)
        {
            var tAudit = mAuditTreeService.GetAuditTreeById(id);

            if (tAudit == null)
                return NotFound();

            // Map to AuditTreeDto to control serialization
            var tAuditTree = mMapper.Map<AuditTreeDto>(tAudit);

            return Ok(tAuditTree);
        }

        [HttpGet("GetAuditTreeByIdAsync/{id}")]
        public async Task<IActionResult> GetAuditTreeByIdAsync(int id)
        {
            var tAudit = await mAuditTreeService.GetAuditTreeByIdAsync(id);

            if(tAudit == null)
                return NotFound();

            // Map to AuditTreeDto to control serialization
            var tAuditTree = mMapper.Map<AuditTreeDto>(tAudit);

            return Ok(tAuditTree);
        }

        [Authorize(Roles = "Admin, Manager")]
        [HttpPost("InsertAudit")]
        public IActionResult InsertAudit([FromBody] AuditInsertDto? auditInsertDto)
        {
            var tAudit = GenerateInsertAudit(auditInsertDto);

            var tResult = mAuditService.Insert(tAudit);

            return Ok(tResult);
        }

        [Authorize(Roles = "Admin, Manager")]
        [HttpPost("InsertAuditAsync")]
        public async Task<IActionResult> InsertAuditAsync([FromBody] AuditInsertDto? auditInsertDto)
        {
            var tAudit = GenerateInsertAudit(auditInsertDto);

            var tResult = await mAuditService.InsertAsync(tAudit);

            return Ok(tResult);
        }

        [HttpPatch("PatchAudit {id}")]
        public async Task<IActionResult> PatchAudit(int id, [FromBody] JsonPatchDocument<Audit> audit)
        {
            // UI validation
            Audit? tAudit = mAuditService.GetById(id);

            if(tAudit == null)
                return NotFound();

            // Apply the patch operations to the retrieved object
            audit.ApplyTo(tAudit);

            // Save the changes to the database
            await mAuditService.UpdateAsync(id, tAudit);

            return NoContent();
        }

        [HttpGet("GetFlattenedAuditTreeAsync/{id}")]
        public async Task<IActionResult> GetFlattenedAuditTreeAsync(int id)
        {
            mLogger.LogInformation("API endpoint hit");
            var tAuditTree = await mAuditTreeService.GetAuditTreeByIdAsync(id);

            if(tAuditTree == null)
                return NotFound();

            // Flatten the audit tree into a list
            var tFlattenedItems = FlattenAuditTree(tAuditTree);

            return Ok(tFlattenedItems);
        }

        #region Helper Methods
        private List<AuditTreeItemDto> FlattenAuditTree(Audit audit)
        {
            var tAuditTreeItems = new List<AuditTreeItemDto>();
            int idCounter = 1;

            // Add the audit itself as root (optional)
            tAuditTreeItems.Add(new AuditTreeItemDto
            {
                Id = idCounter++,
                ParentId = null,
                Level = "Audit",
                Number = audit.AuditID.ToString(),
                Title = audit.AuditTitle,
                Score = audit.TotalAuditScore,
                Active = audit.Active
            });

            foreach(var section in audit.Sections ?? Enumerable.Empty<Section>())
            {
                var sectionId = idCounter++;
                tAuditTreeItems.Add(new AuditTreeItemDto
                {
                    Id = sectionId,
                    ParentId = audit.AuditID,
                    Level = "Section",
                    Number = section.SectionNumber,
                    Title = section.SectionTitle,
                    Score = section.TotalSectionScore,
                    Active = section.Active
                });

                foreach(var subSection in section.SubSections ?? Enumerable.Empty<SubSection>())
                {
                    var subSectionId = idCounter++;
                    tAuditTreeItems.Add(new AuditTreeItemDto
                    {
                        Id = subSectionId,
                        ParentId = sectionId,
                        Level = "SubSection",
                        Number = subSection.SubSectionNumber,
                        Title = subSection.SubSectionTitle,
                        Score = subSection.TotalSubSectionScore,
                        Active = subSection.Active
                    });

                    foreach(var paragraph in subSection.Paragraphs ?? Enumerable.Empty<Paragraph>())
                    {
                        var paragraphId = idCounter++;
                        tAuditTreeItems.Add(new AuditTreeItemDto
                        {
                            Id = paragraphId,
                            ParentId = subSectionId,
                            Level = "Paragraph",
                            Number = paragraph.ParagraphNumber,
                            Title = paragraph.ParagraphTitle,
                            Score = paragraph.TotalParagraphScore,
                            Active = paragraph.Active
                        });

                        foreach(var clause in paragraph.Clauses ?? Enumerable.Empty<Clause>())
                        {
                            var clauseId = idCounter++;
                            tAuditTreeItems.Add(new AuditTreeItemDto
                            {
                                Id = clauseId,
                                ParentId = paragraphId,
                                Level = "Clause",
                                Number = clause.ClauseNumber,
                                Title = clause.ClauseTitle,
                                Score = clause.TotalClauseScore,
                                Active = clause.Active
                            });

                            foreach(var question in clause.Questions ?? Enumerable.Empty<Question>())
                            {
                                var questionId = idCounter++;
                                tAuditTreeItems.Add(new AuditTreeItemDto
                                {
                                    Id = questionId,
                                    ParentId = clauseId,
                                    Level = "Question",
                                    Number = question.QuestionNumber,
                                    Title = question.QuestionName,
                                    Score = question.QuestionTotalScore,
                                    Active = question.Active
                                });
                            }
                        }
                    }
                }
            }

            return tAuditTreeItems;
        }
   
        private Audit GenerateInsertAudit(AuditInsertDto? auditInsertDto)
        {
            if(auditInsertDto == null)
                throw new ArgumentNullException(nameof(auditInsertDto));

            var tAudit = new Audit()
            {
                AuditGroupID = auditInsertDto.AuditGroupID,
                AuditTitle = auditInsertDto.AuditTitle,
                Font = auditInsertDto.Font,
                FontSize = auditInsertDto.FontSize,
                FontBold = auditInsertDto.FontBold,
                FontItalic = auditInsertDto.FontItalic,
                FontUnderline = auditInsertDto.FontUnderline,
                FontColour = auditInsertDto.FontColour,
                TextAlignment = auditInsertDto.TextAlignment,
                TotalAuditScore = auditInsertDto.TotalAuditScore,
                AuditRepresentativeRequired = auditInsertDto.AuditRepresentativeRequired,
                AuditSignOffRequired = auditInsertDto.AuditSignOffRequired,
                UserSignsOffAudit = auditInsertDto.UserSignsOffAudit,
                RepresentativeIsContact = auditInsertDto.RepresentativeIsContact,
                SignOffIsContact = auditInsertDto.SignOffIsContact,
                SignOffDeclaration = auditInsertDto.SignOffDeclaration,
                RefusalDeclaration = auditInsertDto.RefusalDeclaration,
                Objective = auditInsertDto.Objective,
                ExpectedDuration = auditInsertDto.ExpectedDuration,
                Passmark = auditInsertDto.Passmark,
                IsPassMarkPercent = auditInsertDto.IsPassMarkPercent,
                Author = auditInsertDto.Author,
                Approved = auditInsertDto.Approved,
                ApprovedID = auditInsertDto.ApprovedID,
                CoverLetterID = auditInsertDto.CoverLetterID,
                DateApproved = auditInsertDto.DateApproved,
                IsAllowApproveNoSampling = auditInsertDto.IsAllowApproveNoSampling,
                AutoNumber = auditInsertDto.AutoNumber,
                AllowApproveQuestionChange = auditInsertDto.AllowApproveQuestionChange,
                ReportProfileID = auditInsertDto.ReportProfileID,
                LastUpdated = auditInsertDto.LastUpdated,
                UpdatedBy = auditInsertDto.UpdatedBy,
                Active = auditInsertDto.Active,
            };

            return tAudit;
        }
        #endregion
    }
}
