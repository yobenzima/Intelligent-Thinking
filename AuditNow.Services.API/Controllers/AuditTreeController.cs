using AuditNow.Services.API.Mapper;
using AuditNow.Services.AuditTrees;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[ApiController]
[Route("api/audittree")]
public class AuditTreeController : ControllerBase
{
    private readonly IAuditHierarchyService mAuditHierachyService;

    public AuditTreeController(IAuditHierarchyService service)
    {
        mAuditHierachyService = service;
    }

    [HttpGet("siteaudits")]
    public IActionResult GetSiteAudits()
    {
        var data = mAuditHierachyService.GetSiteAudits()
            .Select(AuditTreeMapper.ToNode);

        return Ok(data);
    }

    [HttpGet("siteaudit/{id}")]
    public IActionResult GetSiteAudits(int id)
    {
        var data = mAuditHierachyService.GetSiteAudits()
            .Where(x => x.SiteAuditID == id)
            .Select(AuditTreeMapper.ToNode);

        return Ok(data);
    }

    [HttpGet("siteaudit/{id}/sections")]
    public IActionResult GetSections(int id)
    {
        var data = mAuditHierachyService.GetSections(id)
            .Select(x => AuditTreeMapper.ToNode(x, id));

        return Ok(data);
    }

    [HttpGet("section/{id}/subsections")]
    public IActionResult GetSubSections(int id)
    {
        var data = mAuditHierachyService.GetSubSections(id)
            .Select(AuditTreeMapper.ToNode);

        return Ok(data);
    }

    [HttpGet("subsection/{id}/paragraphs")]
    public IActionResult GetParagraphs(int id)
    {
        var data = mAuditHierachyService.GetParagraphs(id)
            .Select(AuditTreeMapper.ToNode);

        return Ok(data);
    }

    [HttpGet("paragraph/{id}/clauses")]
    public IActionResult GetClauses(int id)
    {
        var data = mAuditHierachyService.GetClauses(id)
            .Select(AuditTreeMapper.ToNode);

        return Ok(data);
    }

    [HttpGet("clause/{id}/questions")]
    public IActionResult GetQuestions(int id)
    {
        var data = mAuditHierachyService.GetQuestions(id)
            .Select(AuditTreeMapper.ToNode);

        return Ok(data);
    }
}
