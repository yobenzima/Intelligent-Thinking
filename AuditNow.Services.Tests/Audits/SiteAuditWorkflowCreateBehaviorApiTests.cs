using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.SiteAudits;
using AuditNow.Core.Validators.SiteAudits;
using AuditNow.Data;
using AuditNow.Services.API.Controllers;
using AuditNow.Services.SiteAudits;
using AuditNow.Services.Sites;

using FluentValidation;
using FluentValidation.Results;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using Moq;

namespace AuditNow.Services.Tests.Audits;

public class SiteAuditWorkflowCreateBehaviorApiTests : IDisposable
{
    private readonly AuditNowDbContext _dbContext;
    private readonly SiteAuditController _controller;

    public SiteAuditWorkflowCreateBehaviorApiTests()
    {
        var options = new DbContextOptionsBuilder<AuditNowDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AuditNowDbContext(options);
        SeedBaseLookups(_dbContext);

        _controller = BuildController(_dbContext);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }

    [Theory]
    [InlineData("section")]
    [InlineData("subsection")]
    [InlineData("paragraph")]
    [InlineData("clause")]
    [InlineData("question")]
    public async Task UpsertHierarchyNode_CoversSingleAndBatchCreate_ForAllChildTypes(string nodeType)
    {
        SeedWorkflow(_dbContext, configure: null);

        var parentId = await EnsureParentForNodeTypeAsync(nodeType);

        var initialCount = GetNodeCount(nodeType, parentId);

        var singleRequest = new UpsertSiteAuditHierarchyNodeRequest
        {
            NodeType = nodeType,
            Id = 0,
            ParentId = parentId,
            AuditId = 1,
            BatchCreateCount = null
        };

        var singleResult = await _controller.UpsertHierarchyNodeAsync(singleRequest);
        var singleNode = ExtractSuccessValue(singleResult);

        Assert.Equal(1, singleNode.BatchCreatedCount);
        Assert.Equal(initialCount + 1, GetNodeCount(nodeType, parentId));

        var batchRequest = new UpsertSiteAuditHierarchyNodeRequest
        {
            NodeType = nodeType,
            Id = 0,
            ParentId = parentId,
            AuditId = 1,
            BatchCreateCount = 2
        };

        var batchResult = await _controller.UpsertHierarchyNodeAsync(batchRequest);
        var batchNode = ExtractSuccessValue(batchResult);

        Assert.Equal(2, batchNode.BatchCreatedCount);
        Assert.Equal(initialCount + 3, GetNodeCount(nodeType, parentId));
    }

    [Fact]
    public async Task UpsertHierarchyNode_BatchCreate_UsesConsistentSiblingNumbering()
    {
        SeedWorkflow(_dbContext, configure: levels =>
        {
            // Explicit numbering rule to verify predictable sibling numbers.
            _dbContext.SiteAuditWorkflowLevelNumberingRule.Add(new SiteAuditWorkflowLevelNumberingRule
            {
                WorkflowDefinitionID = 1,
                NodeType = "SubSection",
                NumberPattern = "{parent}.{n}",
                Separator = ".",
                PadWidth = null,
                AllowOverride = true,
                IsEnabled = true
            });
        });

        var sectionId = await CreateSectionAsync();

        var result = await _controller.UpsertHierarchyNodeAsync(new UpsertSiteAuditHierarchyNodeRequest
        {
            NodeType = "subsection",
            Id = 0,
            ParentId = sectionId,
            AuditId = 1,
            BatchCreateCount = 3
        });

        var response = ExtractSuccessValue(result);
        Assert.Equal(3, response.BatchCreatedCount);

        var numbers = await _dbContext.SubSection
            .Where(x => x.SectionID == sectionId)
            .OrderBy(x => x.OrderWithinSection)
            .Select(x => x.SubSectionNumber)
            .ToListAsync();

        Assert.Equal(new[] { "1.1", "1.2", "1.3" }, numbers);
    }

    [Fact]
    public async Task UpsertHierarchyNode_FallsBackToSingleCreate_WhenBatchNotAllowed()
    {
        SeedWorkflow(_dbContext, configure: levels =>
        {
            var clauseLevel = levels.First(x => x.NodeType == "Clause");
            clauseLevel.AllowBatchCreate = false;
            clauseLevel.DefaultBatchCreateCount = 4;
        });

        var paragraphId = await CreateParagraphAsync();

        var initialCount = _dbContext.Clause.Count(x => x.ParagraphID == paragraphId);

        var result = await _controller.UpsertHierarchyNodeAsync(new UpsertSiteAuditHierarchyNodeRequest
        {
            NodeType = "clause",
            Id = 0,
            ParentId = paragraphId,
            AuditId = 1,
            BatchCreateCount = 5
        });

        var response = ExtractSuccessValue(result);

        Assert.Equal(1, response.BatchCreatedCount);
        Assert.Equal(initialCount + 1, _dbContext.Clause.Count(x => x.ParagraphID == paragraphId));
    }

    [Fact]
    public async Task UpsertHierarchyNode_HonorsSelectionDirective_ForStayAndSelectModes()
    {
        SeedWorkflow(_dbContext, configure: levels =>
        {
            levels.First(x => x.NodeType == "Section").AfterCreateSelectionMode = "StayOnParent";
            levels.First(x => x.NodeType == "SubSection").AfterCreateSelectionMode = "SelectCreatedNode";
        });

        var sectionResult = await _controller.UpsertHierarchyNodeAsync(new UpsertSiteAuditHierarchyNodeRequest
        {
            NodeType = "section",
            Id = 0,
            AuditId = 1
        });

        var createdSection = ExtractSuccessValue(sectionResult);
        Assert.Equal("StayOnParent", createdSection.SelectionDirective);
        Assert.Equal("SiteAudit", createdSection.SelectionTargetNodeType);

        var subSectionResult = await _controller.UpsertHierarchyNodeAsync(new UpsertSiteAuditHierarchyNodeRequest
        {
            NodeType = "subsection",
            Id = 0,
            ParentId = createdSection.Id,
            AuditId = 1
        });

        var createdSubSection = ExtractSuccessValue(subSectionResult);
        Assert.Equal("SelectCreatedNode", createdSubSection.SelectionDirective);
        Assert.Equal("SubSection", createdSubSection.SelectionTargetNodeType);
        Assert.Equal(createdSubSection.Id, createdSubSection.SelectionTargetNodeId);
    }

    private static SiteAuditController BuildController(AuditNowDbContext dbContext)
    {
        var publisher = new Mock<IEventPublisher>();
        var siteAuditService = new SiteAuditService(publisher.Object, dbContext);

        var sectionData = new Mock<ISiteAuditSectionDataService>();
        var subSectionData = new Mock<ISiteAuditSubSectionDataService>();
        var paragraphData = new Mock<ISiteAuditParagraphDataService>();
        var clauseData = new Mock<ISiteAuditClauseDataService>();
        var questionData = new Mock<ISiteAuditQuestionDataService>();
        var workflowStateService = new Mock<ISiteAuditWorkflowStateService>();

        var createDraftValidator = CreateAlwaysValidValidator<CreateSiteAuditDraftRequest>();
        var createValidator = CreateAlwaysValidValidator<CreateSiteAuditRequest>();
        var updateValidator = CreateAlwaysValidValidator<UpdateSiteAuditRequest>();

        return new SiteAuditController(
            siteAuditService,
            sectionData.Object,
            subSectionData.Object,
            paragraphData.Object,
            clauseData.Object,
            questionData.Object,
            dbContext,
            Mock.Of<ILogger<SiteAuditController>>(),
            Options.Create(new DashboardFilterDefaultsOptions { NumberOfAuditDays = 30, MaxRecords = 100 }),
            createDraftValidator.Object,
            createValidator.Object,
            updateValidator.Object,
            new UpsertSiteAuditHierarchyNodeRequestValidator(),
            workflowStateService.Object);
    }

    private static Mock<IValidator<T>> CreateAlwaysValidValidator<T>() where T : class
    {
        var validator = new Mock<IValidator<T>>();
        validator
            .Setup(v => v.ValidateAsync(It.IsAny<T>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        return validator;
    }

    private static SiteAuditHierarchyNodeResponse ExtractSuccessValue(IActionResult actionResult)
    {
        var ok = Assert.IsType<OkObjectResult>(actionResult);
        var envelope = Assert.IsType<Result<SiteAuditHierarchyNodeResponse>>(ok.Value);
        Assert.True(envelope.IsSuccess);
        Assert.NotNull(envelope.Value);
        return envelope.Value!;
    }

    private static void SeedBaseLookups(AuditNowDbContext dbContext)
    {
        dbContext.Audit.Add(new Audit
        {
            AuditID = 1,
            AuditTitle = "API Workflow Test Audit",
            LastUpdated = DateTime.UtcNow,
            UpdatedBy = "test",
            Active = true
        });

        dbContext.ResponsiblePerson.Add(new ResponsiblePerson
        {
            ResponsiblePersonID = 1,
            ResponsiblePersonName = "Default Responsible Person",
            LastUpdated = DateTime.UtcNow,
            UpdatedBy = "test",
            Active = true,
            ReplID = Guid.NewGuid()
        });

        dbContext.QuestionType.Add(new QuestionType
        {
            QuestionTypeID = 1,
            QuestionTypeName = "Standard",
            IsSingleSelect = true,
            IsYesNo = false,
            IsNumeric = false,
            IsText = false,
            IsMultiSelect = false,
            IsTemparatureCapture = false,
            IsMicroCapture = false,
            IsTime = false,
            IsDate = false,
            LastUpdated = DateTime.UtcNow,
            UpdatedBy = "test",
            Active = true,
            ReplID = Guid.NewGuid()
        });

        dbContext.QuestionCategory.Add(new QuestionCategory
        {
            QuestionCategoryID = 1,
            QuestionCategoryName = "General",
            LastUpdated = DateTime.UtcNow,
            UpdatedBy = "test",
            Active = true,
            ReplID = Guid.NewGuid()
        });

        dbContext.SaveChanges();
    }

    private static void SeedWorkflow(
        AuditNowDbContext dbContext,
        Action<List<SiteAuditWorkflowLevelDefinition>>? configure)
    {
        if (!dbContext.SiteAuditWorkflowDefinition.Any())
        {
            dbContext.SiteAuditWorkflowDefinition.Add(new SiteAuditWorkflowDefinition
            {
                WorkflowDefinitionID = 1,
                SystemName = "SiteAudit.Default",
                DisplayName = "SiteAudit Default",
                VersionNo = 1,
                IsActive = true,
                LastUpdatedUtc = DateTime.UtcNow,
                UpdatedBy = "test"
            });
        }

        dbContext.SiteAuditWorkflowLevelDefinition.RemoveRange(dbContext.SiteAuditWorkflowLevelDefinition);
        dbContext.SiteAuditWorkflowLevelNumberingRule.RemoveRange(dbContext.SiteAuditWorkflowLevelNumberingRule);

        var levels = new List<SiteAuditWorkflowLevelDefinition>
        {
            new()
            {
                WorkflowDefinitionID = 1,
                LevelOrder = 1,
                NodeType = "Section",
                ParentNodeType = "SiteAudit",
                AfterCreateSelectionMode = "SelectCreatedNode",
                AllowBatchCreate = true,
                DefaultBatchCreateCount = 2,
                AllowManualNumberOverride = true,
                IsLeaf = false,
                IsEnabled = true
            },
            new()
            {
                WorkflowDefinitionID = 1,
                LevelOrder = 2,
                NodeType = "SubSection",
                ParentNodeType = "Section",
                AfterCreateSelectionMode = "SelectCreatedNode",
                AllowBatchCreate = true,
                DefaultBatchCreateCount = 2,
                AllowManualNumberOverride = true,
                IsLeaf = false,
                IsEnabled = true
            },
            new()
            {
                WorkflowDefinitionID = 1,
                LevelOrder = 3,
                NodeType = "Paragraph",
                ParentNodeType = "SubSection",
                AfterCreateSelectionMode = "SelectCreatedNode",
                AllowBatchCreate = true,
                DefaultBatchCreateCount = 2,
                AllowManualNumberOverride = true,
                IsLeaf = false,
                IsEnabled = true
            },
            new()
            {
                WorkflowDefinitionID = 1,
                LevelOrder = 4,
                NodeType = "Clause",
                ParentNodeType = "Paragraph",
                AfterCreateSelectionMode = "SelectCreatedNode",
                AllowBatchCreate = true,
                DefaultBatchCreateCount = 2,
                AllowManualNumberOverride = true,
                IsLeaf = false,
                IsEnabled = true
            },
            new()
            {
                WorkflowDefinitionID = 1,
                LevelOrder = 5,
                NodeType = "Question",
                ParentNodeType = "Clause",
                AfterCreateSelectionMode = "SelectCreatedNode",
                AllowBatchCreate = true,
                DefaultBatchCreateCount = 2,
                AllowManualNumberOverride = true,
                IsLeaf = true,
                IsEnabled = true
            }
        };

        configure?.Invoke(levels);

        dbContext.SiteAuditWorkflowLevelDefinition.AddRange(levels);
        dbContext.SaveChanges();
    }

    private int GetNodeCount(string nodeType, int? parentId)
    {
        return nodeType.ToLowerInvariant() switch
        {
            "section" => _dbContext.Section.Count(x => x.AuditID == 1),
            "subsection" => _dbContext.SubSection.Count(x => x.SectionID == parentId),
            "paragraph" => _dbContext.Paragraph.Count(x => x.SubSectionID == parentId),
            "clause" => _dbContext.Clause.Count(x => x.ParagraphID == parentId),
            "question" => _dbContext.Question.Count(x => x.ClauseID == parentId),
            _ => 0
        };
    }

    private async Task<int?> EnsureParentForNodeTypeAsync(string nodeType)
    {
        return nodeType.ToLowerInvariant() switch
        {
            "section" => null,
            "subsection" => await CreateSectionAsync(),
            "paragraph" => await CreateSubSectionAsync(),
            "clause" => await CreateParagraphAsync(),
            "question" => await CreateClauseAsync(),
            _ => null
        };
    }

    private async Task<int> CreateSectionAsync()
    {
        var result = await _controller.UpsertHierarchyNodeAsync(new UpsertSiteAuditHierarchyNodeRequest
        {
            NodeType = "section",
            Id = 0,
            AuditId = 1,
            BatchCreateCount = 1
        });

        return ExtractSuccessValue(result).Id;
    }

    private async Task<int> CreateSubSectionAsync()
    {
        var sectionId = await CreateSectionAsync();
        var result = await _controller.UpsertHierarchyNodeAsync(new UpsertSiteAuditHierarchyNodeRequest
        {
            NodeType = "subsection",
            Id = 0,
            ParentId = sectionId,
            AuditId = 1,
            BatchCreateCount = 1
        });

        return ExtractSuccessValue(result).Id;
    }

    private async Task<int> CreateParagraphAsync()
    {
        var subSectionId = await CreateSubSectionAsync();
        var result = await _controller.UpsertHierarchyNodeAsync(new UpsertSiteAuditHierarchyNodeRequest
        {
            NodeType = "paragraph",
            Id = 0,
            ParentId = subSectionId,
            AuditId = 1,
            BatchCreateCount = 1
        });

        return ExtractSuccessValue(result).Id;
    }

    private async Task<int> CreateClauseAsync()
    {
        var paragraphId = await CreateParagraphAsync();
        var result = await _controller.UpsertHierarchyNodeAsync(new UpsertSiteAuditHierarchyNodeRequest
        {
            NodeType = "clause",
            Id = 0,
            ParentId = paragraphId,
            AuditId = 1,
            BatchCreateCount = 1
        });

        return ExtractSuccessValue(result).Id;
    }
}
