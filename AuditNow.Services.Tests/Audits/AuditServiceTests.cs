using AuditNow.Core.Data;
using AuditNow.Core.Events;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels;
using AuditNow.Data;
using AuditNow.Services.Audits;
using AuditNow.Services.Audits.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AuditNow.Services.Tests.Audits;

public class AuditServiceTests : IDisposable
{
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly AuditNowDbContext _dbContext;
    private readonly AuditService _service;

    public AuditServiceTests()
    {
        _mockEventPublisher = new Mock<IEventPublisher>();
        
        var options = new DbContextOptionsBuilder<AuditNowDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _dbContext = new AuditNowDbContext(options);
        
        _service = new AuditService(_mockEventPublisher.Object, _dbContext);
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }

    #region GetAuditTreeById Tests

    [Fact]
    public async Task GetAuditTreeById_WithInvalidId_ReturnsNull()
    {
        // Act
        var result = await _service.GetAuditTreeById(0);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAuditTreeById_WithNegativeId_ReturnsNull()
    {
        // Act
        var result = await _service.GetAuditTreeById(-1);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAuditTreeById_WithNonExistentId_ReturnsNull()
    {
        // Act
        var result = await _service.GetAuditTreeById(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAuditTreeById_WithValidId_ReturnsAuditWithTree()
    {
        // Arrange
        var audit = CreateTestAuditWithTree(1);
        _dbContext.Audit.Add(audit);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetAuditTreeById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.AuditID);
        Assert.NotNull(result.Sections);
        Assert.NotEmpty(result.Sections);
    }

    #endregion

    #region GetAuditTreeByIdAsync Tests

    [Fact]
    public async Task GetAuditTreeByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Act
        var result = await _service.GetAuditTreeByIdAsync(0);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAuditTreeByIdAsync_WithNegativeId_ReturnsNull()
    {
        // Act
        var result = await _service.GetAuditTreeByIdAsync(-1);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAuditTreeByIdAsync_WithValidId_ReturnsAuditWithTree()
    {
        // Arrange
        var audit = CreateTestAuditWithTree(1);
        _dbContext.Audit.Add(audit);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetAuditTreeByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.AuditID);
        Assert.NotNull(result.Sections);
        Assert.NotEmpty(result.Sections);
    }

    #endregion

    #region Delete Tests

    [Fact]
    public async Task Delete_WithNullEntity_ThrowsArgumentNullException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _service.Delete(null));
    }

    [Fact]
    public async Task Delete_WithNonExistentEntity_ThrowsArgumentException()
    {
        // Arrange
        var entity = new Audit 
        { 
            AuditID = 999,
            AuditTitle = "Non-existent Audit",
            Active = true
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task Delete_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var existingEntity = new Audit 
        { 
            AuditID = 1,
            AuditTitle = "Existing Audit",
            UpdatedBy = "TestUser",
            Active = true
        };
        _dbContext.Audit.Add(existingEntity);
        await _dbContext.SaveChangesAsync();
        _dbContext.Entry(existingEntity).State = EntityState.Detached;

        var entity = new Audit 
        { 
            AuditID = 2,
            AuditTitle = "Different Audit",
            Active = true
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task Delete_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new Audit 
        { 
            AuditID = 1,
            AuditTitle = "Test Audit",
            UpdatedBy = "TestUser",
            Active = true
        };
        _dbContext.Audit.Add(entity);
        await _dbContext.SaveChangesAsync();
        _dbContext.Entry(entity).State = EntityState.Detached;

        // Act
        await _service.Delete(entity);

        // Assert
        var deletedEntity = _dbContext.Audit.Find(entity.AuditID);
        Assert.NotNull(deletedEntity);
        Assert.False(deletedEntity.Active);
        _mockEventPublisher.Verify(x => x.EntityUpdated(It.IsAny<Audit>()), Times.Once);
    }

    #endregion

    #region DeleteAsync Tests

    [Fact]
    public async Task DeleteAsync_WithNullEntity_ThrowsArgumentNullException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _service.DeleteAsync(null));
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistentEntity_ThrowsArgumentException()
    {
        // Arrange
        var entity = new Audit 
        { 
            AuditID = 999,
            AuditTitle = "Non-existent Audit",
            Active = true
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var existingEntity = new Audit 
        { 
            AuditID = 1,
            AuditTitle = "Existing Audit",
            UpdatedBy = "TestUser",
            Active = true
        };
        _dbContext.Audit.Add(existingEntity);
        await _dbContext.SaveChangesAsync();
        _dbContext.Entry(existingEntity).State = EntityState.Detached;

        var entity = new Audit 
        { 
            AuditID = 2,
            AuditTitle = "Different Audit",
            Active = true
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new Audit 
        { 
            AuditID = 1,
            AuditTitle = "Test Audit",
            UpdatedBy = "TestUser",
            Active = true
        };
        _dbContext.Audit.Add(entity);
        await _dbContext.SaveChangesAsync();
        _dbContext.Entry(entity).State = EntityState.Detached;

        // Act
        await _service.DeleteAsync(entity);

        // Assert
        var deletedEntity = await _dbContext.Audit.FindAsync(entity.AuditID);
        Assert.NotNull(deletedEntity);
        Assert.False(deletedEntity.Active);
        _mockEventPublisher.Verify(x => x.EntityUpdatedAsync(It.IsAny<Audit>()), Times.Once);
    }

    #endregion

    #region GetById Tests

    [Fact]
    public void GetById_WithInvalidId_ReturnsNull()
    {
        // Act
        var result = _service.GetById(0);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetById_WithNegativeId_ReturnsNull()
    {
        // Act
        var result = _service.GetById(-1);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetById_WithNonExistentId_ReturnsNull()
    {
        // Act
        var result = _service.GetById(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetById_WithValidId_ReturnsAudit()
    {
        // Arrange
        var audit = CreateTestAudit(1);
        _dbContext.Audit.Add(audit);
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.AuditID);
        Assert.Equal("Test Audit", result.AuditTitle);
    }

    #endregion

    #region GetByIdAsync Tests

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Act
        var result = await _service.GetByIdAsync(0);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_WithNegativeId_ReturnsNull()
    {
        // Act
        var result = await _service.GetByIdAsync(-1);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsAudit()
    {
        // Arrange
        var audit = CreateTestAudit(1);
        _dbContext.Audit.Add(audit);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.AuditID);
        Assert.Equal("Test Audit", result.AuditTitle);
    }

    #endregion

    #region GetByIds Tests

    [Fact]
    public void GetByIds_WithEmptyArray_ReturnsEmptyList()
    {
        // Arrange
        var ids = Array.Empty<int>();

        // Act
        var result = _service.GetByIds(ids);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetByIds_WithValidIds_ReturnsMatchingAudits()
    {
        // Arrange
        _dbContext.Audit.Add(CreateTestAudit(1));
        _dbContext.Audit.Add(CreateTestAudit(2));
        _dbContext.Audit.Add(CreateTestAudit(3));
        _dbContext.SaveChanges();

        var ids = new[] { 1, 3 };

        // Act
        var result = _service.GetByIds(ids);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Contains(result, a => a.AuditID == 1);
        Assert.Contains(result, a => a.AuditID == 3);
    }

    [Fact]
    public void GetByIds_WithNonExistentIds_ReturnsEmptyList()
    {
        // Arrange
        var ids = new[] { 999, 1000 };

        // Act
        var result = _service.GetByIds(ids);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    #endregion

    #region GetAll Tests

    [Fact]
    public void GetAll_WithNoData_ReturnsEmptyList()
    {
        // Act
        var result = _service.GetAll();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetAll_WithData_ReturnsAllAudits()
    {
        // Arrange
        _dbContext.Audit.Add(CreateTestAudit(1));
        _dbContext.Audit.Add(CreateTestAudit(2));
        _dbContext.Audit.Add(CreateTestAudit(3));
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void GetAll_ReturnsAuditsOrderedByIdAndTitle()
    {
        // Arrange
        _dbContext.Audit.Add(CreateTestAudit(3, "C Audit"));
        _dbContext.Audit.Add(CreateTestAudit(1, "A Audit"));
        _dbContext.Audit.Add(CreateTestAudit(2, "B Audit"));
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.Equal(1, result[0].AuditID);
        Assert.Equal(2, result[1].AuditID);
        Assert.Equal(3, result[2].AuditID);
    }

    #endregion

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_WithNoData_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllAsync_WithData_ReturnsAllAudits()
    {
        // Arrange
        _dbContext.Audit.Add(CreateTestAudit(1));
        _dbContext.Audit.Add(CreateTestAudit(2));
        _dbContext.Audit.Add(CreateTestAudit(3));
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
    }

    #endregion

    #region GetAll (Paged) Tests

    [Fact]
    public void GetAllPaged_WithDefaultParameters_ReturnsAllActiveAudits()
    {
        // Arrange
        _dbContext.Audit.Add(CreateTestAudit(1, "Active 1", true));
        _dbContext.Audit.Add(CreateTestAudit(2, "Active 2", true));
        _dbContext.Audit.Add(CreateTestAudit(3, "Inactive", false));
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetPaged(0, int.MaxValue, false);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal(2, result.TotalCount);
    }

    [Fact]
    public void GetAllPaged_WithShowHidden_ReturnsAllAudits()
    {
        // Arrange
        _dbContext.Audit.Add(CreateTestAudit(1, "Active 1", true));
        _dbContext.Audit.Add(CreateTestAudit(2, "Inactive", false));
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetPaged(0, int.MaxValue, true);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal(2, result.TotalCount);
    }

    [Fact]
    public void GetAllPaged_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        for (int i = 1; i <= 10; i++)
        {
            _dbContext.Audit.Add(CreateTestAudit(i));
        }
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetPaged(1, 3, true);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
        Assert.Equal(10, result.TotalCount);
        Assert.Equal(1, result.PageIndex);
        Assert.Equal(3, result.PageSize);
    }

    #endregion

    #region GetAllAsync (Paged) Tests

    [Fact]
    public async Task GetAllPagedAsync_WithDefaultParameters_ReturnsAllActiveAudits()
    {
        // Arrange
        _dbContext.Audit.Add(CreateTestAudit(1, "Active 1", true));
        _dbContext.Audit.Add(CreateTestAudit(2, "Active 2", true));
        _dbContext.Audit.Add(CreateTestAudit(3, "Inactive", false));
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetPagedAsync(0, int.MaxValue, false);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal(2, result.TotalCount);
    }

    [Fact]
    public async Task GetAllPagedAsync_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        for (int i = 1; i <= 10; i++)
        {
            _dbContext.Audit.Add(CreateTestAudit(i));
        }
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetPagedAsync(1, 3, true);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
        Assert.Equal(10, result.TotalCount);
    }

    #endregion

    #region Update Tests

    [Fact]
    public void Update_WithNonExistentAudit_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = CreateTestAudit(999);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(999, entity));
        Assert.Contains("Audit Not Found", exception.Message);
    }

    [Fact]
    public void Update_WithMismatchedIds_ThrowsInvalidOperationException()
    {
        // Arrange
        var existingEntity = CreateTestAudit(1);
        _dbContext.Audit.Add(existingEntity);
        _dbContext.SaveChanges();

        var updatedEntity = CreateTestAudit(2);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, updatedEntity));
        Assert.Contains("ID URL Does Not Match", exception.Message);
    }

    [Fact]
    public void Update_WithValidEntity_UpdatesAndReturnsRowsAffected()
    {
        // Arrange
        var entity = CreateTestAudit(1, "Original Title");
        _dbContext.Audit.Add(entity);
        _dbContext.SaveChanges();
        _dbContext.Entry(entity).State = EntityState.Detached;

        var updatedEntity = CreateTestAudit(1, "Updated Title");

        // Act
        var result = _service.Update(1, updatedEntity);

        // Assert
        Assert.True(result > 0);
        _mockEventPublisher.Verify(x => x.EntityUpdated(It.IsAny<Audit>()), Times.Once);
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_WithNonExistentAudit_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = CreateTestAudit(999);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(999, entity));
        Assert.Contains("Audit Not Found", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithMismatchedIds_ThrowsInvalidOperationException()
    {
        // Arrange
        var existingEntity = CreateTestAudit(1);
        _dbContext.Audit.Add(existingEntity);
        await _dbContext.SaveChangesAsync();

        var updatedEntity = CreateTestAudit(2);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, updatedEntity));
        Assert.Contains("ID URL Does Not Match", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithValidEntity_UpdatesAndReturnsRowsAffected()
    {
        // Arrange
        var entity = CreateTestAudit(1, "Original Title");
        _dbContext.Audit.Add(entity);
        await _dbContext.SaveChangesAsync();
        _dbContext.Entry(entity).State = EntityState.Detached;

        var updatedEntity = CreateTestAudit(1, "Updated Title");

        // Act
        var result = await _service.UpdateAsync(1, updatedEntity);

        // Assert
        Assert.True(result > 0);
        _mockEventPublisher.Verify(x => x.EntityUpdated(It.IsAny<Audit>()), Times.Once);
    }

    #endregion

    #region FlattenAuditTree Tests

    [Fact]
    public async Task FlattenAuditTree_WithNullSections_ReturnsEmptyList()
    {
        // Act
        var result = await _service.FlattenAuditTree(null);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task FlattenAuditTree_WithEmptySections_ReturnsEmptyList()
    {
        // Arrange
        var sections = new List<SectionTreeDto>();

        // Act
        var result = await _service.FlattenAuditTree(sections);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task FlattenAuditTree_WithSections_ReturnsFlattenedList()
    {
        // Arrange
        var sections = new List<SectionTreeDto>
        {
            new SectionTreeDto
            {
                SectionID = 1,
                SectionNumber = "1",
                SectionTitle = "Section 1",
                TotalSectionScore = 100,
                Active = true,
                SubSections = new List<SubSectionTreeDto>
                {
                    new SubSectionTreeDto
                    {
                        SubSectionID = 1,
                        SubSectionNumber = "1.1",
                        SubSectionTitle = "SubSection 1.1",
                        TotalSubSectionScore = 50,
                        Active = true
                    }
                }
            }
        };

        // Act
        var result = await _service.FlattenAuditTree(sections);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("Section", result[0].Level);
        Assert.Equal("SubSection", result[1].Level);
        Assert.Equal(1, result[0].Id);
        Assert.Equal(2, result[1].Id);
        Assert.Equal(1, result[1].ParentId);
    }

    [Fact]
    public async Task FlattenAuditTree_WithCompleteTree_ReturnsFlattenedHierarchy()
    {
        // Arrange
        var sections = new List<SectionTreeDto>
        {
            new SectionTreeDto
            {
                SectionID = 1,
                SectionNumber = "1",
                SectionTitle = "Section 1",
                TotalSectionScore = 100,
                Active = true,
                SubSections = new List<SubSectionTreeDto>
                {
                    new SubSectionTreeDto
                    {
                        SubSectionID = 1,
                        SubSectionNumber = "1.1",
                        SubSectionTitle = "SubSection 1.1",
                        TotalSubSectionScore = 50,
                        Active = true,
                        Paragraphs = new List<ParagraphTreeDto>
                        {
                            new ParagraphTreeDto
                            {
                                ParagraphID = 1,
                                ParagraphNumber = "1.1.1",
                                ParagraphTitle = "Paragraph 1.1.1",
                                TotalParagraphScore = 25,
                                Active = true,
                                Clauses = new List<ClauseTreeDto>
                                {
                                    new ClauseTreeDto
                                    {
                                        ClauseID = 1,
                                        ClauseNumber = "1.1.1.1",
                                        Clause = "Clause 1.1.1.1",
                                        TotalClauseScore = 10,
                                        Active = true,
                                        Questions = new List<QuestionTreeDto>
                                        {
                                            new QuestionTreeDto
                                            {
                                                QuestionID = 1,
                                                QuestionNumber = "1.1.1.1.1",
                                                Question = "Question 1.1.1.1.1",
                                                QuestionTotalScore = 5,
                                                Active = true
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        };

        // Act
        var result = await _service.FlattenAuditTree(sections);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.Count); // Section, SubSection, Paragraph, Clause, Question
        Assert.Equal("Section", result[0].Level);
        Assert.Equal("SubSection", result[1].Level);
        Assert.Equal("Paragraph", result[2].Level);
        Assert.Equal("Clause", result[3].Level);
        Assert.Equal("Question", result[4].Level);
        
        // Verify parent-child relationships
        Assert.Null(result[0].ParentId);
        Assert.Equal(1, result[1].ParentId);
        Assert.Equal(2, result[2].ParentId);
        Assert.Equal(3, result[3].ParentId);
        Assert.Equal(4, result[4].ParentId);
    }

    #endregion

    #region Helper Methods

    private Audit CreateTestAudit(int id, string title = "Test Audit", bool active = true)
    {
        return new Audit
        {
            AuditID = id,
            AuditGroupID = 1,
            AuditTitle = title,
            Font = "Arial",
            FontSize = 12,
            FontBold = false,
            FontItalic = false,
            FontUnderline = false,
            FontColour = 0,
            TextAlignment = "Left",
            TotalAuditScore = 100,
            AuditRepresentativeRequired = true,
            AuditSignOffRequired = true,
            UserSignsOffAudit = false,
            RepresentativeIsContact = true,
            SignOffIsContact = true,
            SignOffDeclaration = "I declare",
            RefusalDeclaration = "I refuse",
            Objective = "Test objective",
            ExpectedDuration = 60,
            Passmark = 70,
            IsPassMarkPercent = true,
            Author = "Test Author",
            Approved = false,
            ApprovedID = null,
            CoverLetterID = null,
            DateApproved = null,
            IsAllowApproveNoSampling = false,
            AutoNumber = true,
            AllowApproveQuestionChange = false,
            ReportProfileID = 1,
            UpdatedBy = "TestUser",
            Active = active,
            LastUpdated = DateTime.Now
        };
    }

    private Audit CreateTestAuditWithTree(int id)
    {
        var audit = CreateTestAudit(id);
        
        var section = new Section
        {
            SectionID = 1,
            AuditID = id,
            SectionNumber = "1",
            SectionTitle = "Section 1",
            TotalSectionScore = 100,
            Active = true
        };

        var subSection = new SubSection
        {
            SubSectionID = 1,
            SectionID = 1,
            SubSectionNumber = "1.1",
            SubSectionTitle = "SubSection 1.1",
            TotalSubSectionScore = 50,
            Active = true
        };

        var paragraph = new Paragraph
        {
            ParagraphID = 1,
            SubSectionID = 1,
            ParagraphNumber = "1.1.1",
            ParagraphTitle = "Paragraph 1.1.1",
            TotalParagraphScore = 25,
            Active = true
        };

        var clause = new Clause
        {
            ClauseID = 1,
            ParagraphID = 1,
            ClauseNumber = "1.1.1.1",
            ClauseTitle = "Clause 1.1.1.1",
            TotalClauseScore = 10,
            Active = true
        };

        var question = new Question
        {
            QuestionID = 1,
            ClauseID = 1,
            QuestionNumber = "1.1.1.1.1",
            QuestionName = "Question 1.1.1.1.1",
            QuestionTotalScore = 5,
            Active = true
        };

        // Build the tree structure
        //clause.Questions = new List<Question> { question };
        //paragraph.Clauses = new List<Clause> { clause };
        //subSection.Paragraphs = new List<Paragraph> { paragraph };
        //section.SubSections = new List<SubSection> { subSection };
        //audit.Sections = new List<Section> { section };

        return audit;
    }

    #endregion
}