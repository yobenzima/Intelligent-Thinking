using AuditNow.Core.Data;
using AuditNow.Core.Events;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels;
using AuditNow.Data;
using AuditNow.Services.Audits;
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

public class SiteAuditServiceTests : IDisposable
{
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly AuditNowDbContext _dbContext;
    private readonly SiteAuditService _service;

    public SiteAuditServiceTests()
    {
        _mockEventPublisher = new Mock<IEventPublisher>();
        
        var options = new DbContextOptionsBuilder<AuditNowDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _dbContext = new AuditNowDbContext(options);
        
        _service = new SiteAuditService(_mockEventPublisher.Object, _dbContext);
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }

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
        var entity = new SiteAudit { SiteAuditID = 999, Active = true };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task Delete_WithValidEntity_SoftDeletesSuccessfully()
    {
        // Arrange
        var entity = new SiteAudit 
        { 
            SiteAuditID = 1, 
            AuditID = 1,
            SiteID = 1,
            AccountID = 1,
            Active = true 
        };
        _dbContext.SiteAudit.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        await _service.Delete(entity);

        // Assert
        var deletedEntity = await _dbContext.SiteAudit.FindAsync(1);
        Assert.NotNull(deletedEntity);
        Assert.False(deletedEntity.Active);
        _mockEventPublisher.Verify(x => x.EntityUpdated(entity), Times.Once);
    }

    [Fact]
    public async Task Delete_WithEntityIdMismatch_ThrowsArgumentException()
    {
        // Arrange
        var existingEntity = new SiteAudit 
        { 
            SiteAuditID = 1, 
            AuditID = 1,
            SiteID = 1,
            AccountID = 1,
            Active = true 
        };
        _dbContext.SiteAudit.Add(existingEntity);
        await _dbContext.SaveChangesAsync();

        var mismatchedEntity = new SiteAudit { SiteAuditID = 2, Active = true };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(mismatchedEntity));
        Assert.Contains("does not exist", exception.Message);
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
        var entity = new SiteAudit { SiteAuditID = 999, Active = true };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_WithValidEntity_SoftDeletesSuccessfully()
    {
        // Arrange
        var entity = new SiteAudit 
        { 
            SiteAuditID = 1, 
            AuditID = 1,
            SiteID = 1,
            AccountID = 1,
            Active = true 
        };
        _dbContext.SiteAudit.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        await _service.DeleteAsync(entity);

        // Assert
        var deletedEntity = await _dbContext.SiteAudit.FindAsync(1);
        Assert.NotNull(deletedEntity);
        Assert.False(deletedEntity.Active);
        _mockEventPublisher.Verify(x => x.EntityUpdatedAsync(entity), Times.Once);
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
    public void GetAll_WithData_ReturnsAllSiteAudits()
    {
        // Arrange
        _dbContext.SiteAudit.AddRange(
            new SiteAudit { SiteAuditID = 1, AuditID = 1, SiteID = 1, AccountID = 1, Active = true },
            new SiteAudit { SiteAuditID = 2, AuditID = 2, SiteID = 1, AccountID = 1, Active = true },
            new SiteAudit { SiteAuditID = 3, AuditID = 1, SiteID = 2, AccountID = 1, Active = false }
        );
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
    }

    #endregion

    #region GetAll Paged Tests

    [Fact]
    public void GetAll_Paged_ReturnsCorrectPageSize()
    {
        // Arrange
        for (int i = 1; i <= 10; i++)
        {
            _dbContext.SiteAudit.Add(new SiteAudit 
            { 
                SiteAuditID = i, 
                AuditID = i, 
                SiteID = 1, 
                AccountID = 1, 
                Active = true 
            });
        }
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetPaged(pageIndex: 0, pageSize: 5);

        // Assert
        Assert.Equal(5, result.Count);
        Assert.Equal(10, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
    }

    [Fact]
    public void GetAll_Paged_WithShowHiddenFalse_ReturnsOnlyActiveRecords()
    {
        // Arrange
        _dbContext.SiteAudit.AddRange(
            new SiteAudit { SiteAuditID = 1, AuditID = 1, SiteID = 1, AccountID = 1, Active = true },
            new SiteAudit { SiteAuditID = 2, AuditID = 2, SiteID = 1, AccountID = 1, Active = true },
            new SiteAudit { SiteAuditID = 3, AuditID = 3, SiteID = 1, AccountID = 1, Active = false }
        );
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetPaged(pageIndex: 0, pageSize: 10, showHidden: false);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.True(item.Active));
    }

    [Fact]
    public void GetAll_Paged_WithShowHiddenTrue_ReturnsAllRecords()
    {
        // Arrange
        _dbContext.SiteAudit.AddRange(
            new SiteAudit { SiteAuditID = 1, AuditID = 1, SiteID = 1, AccountID = 1, Active = true },
            new SiteAudit { SiteAuditID = 2, AuditID = 2, SiteID = 1, AccountID = 1, Active = true },
            new SiteAudit { SiteAuditID = 3, AuditID = 3, SiteID = 1, AccountID = 1, Active = false }
        );
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetPaged(pageIndex: 0, pageSize: 10, showHidden: true);

        // Assert
        Assert.Equal(3, result.Count);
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
    public async Task GetAllAsync_WithData_ReturnsAllSiteAudits()
    {
        // Arrange
        _dbContext.SiteAudit.AddRange(
            new SiteAudit { SiteAuditID = 1, AuditID = 1, SiteID = 1, AccountID = 1, Active = true },
            new SiteAudit { SiteAuditID = 2, AuditID = 2, SiteID = 1, AccountID = 1, Active = true }
        );
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
    }

    #endregion

    #region GetAllAsync Paged Tests

    [Fact]
    public async Task GetAllAsync_Paged_ReturnsCorrectPageSize()
    {
        // Arrange
        for (int i = 1; i <= 10; i++)
        {
            _dbContext.SiteAudit.Add(new SiteAudit 
            { 
                SiteAuditID = i, 
                AuditID = i, 
                SiteID = 1, 
                AccountID = 1, 
                Active = true 
            });
        }
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetPagedAsync(pageIndex: 0, pageSize: 5);

        // Assert
        Assert.Equal(5, result.Count);
        Assert.Equal(10, result.TotalCount);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithShowHiddenFalse_ReturnsOnlyActiveRecords()
    {
        // Arrange
        _dbContext.SiteAudit.AddRange(
            new SiteAudit { SiteAuditID = 1, AuditID = 1, SiteID = 1, AccountID = 1, Active = true },
            new SiteAudit { SiteAuditID = 2, AuditID = 2, SiteID = 1, AccountID = 1, Active = false }
        );
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetPagedAsync(pageIndex: 0, pageSize: 10, showHidden: false);

        // Assert
        Assert.Equal(1, result.Count);
        Assert.All(result, item => Assert.True(item.Active));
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
    public void GetById_WithValidId_ReturnsSiteAudit()
    {
        // Arrange
        var entity = new SiteAudit 
        { 
            SiteAuditID = 1, 
            AuditID = 1, 
            SiteID = 1, 
            AccountID = 1, 
            Active = true 
        };
        _dbContext.SiteAudit.Add(entity);
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.SiteAuditID);
    }

    [Fact]
    public void GetById_WithNonExistentId_ReturnsNull()
    {
        // Act
        var result = _service.GetById(999);

        // Assert
        Assert.Null(result);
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
    public async Task GetByIdAsync_WithValidId_ReturnsSiteAudit()
    {
        // Arrange
        var entity = new SiteAudit 
        { 
            SiteAuditID = 1, 
            AuditID = 1, 
            SiteID = 1, 
            AccountID = 1, 
            Active = true 
        };
        _dbContext.SiteAudit.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.SiteAuditID);
    }

    #endregion

    #region GetByIds Tests

    [Fact]
    public void GetByIds_WithEmptyArray_ReturnsEmptyList()
    {
        // Act
        var result = _service.GetByIds(Array.Empty<int>());

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetByIds_WithValidIds_ReturnsMatchingSiteAudits()
    {
        // Arrange
        _dbContext.SiteAudit.AddRange(
            new SiteAudit { SiteAuditID = 1, AuditID = 1, SiteID = 1, AccountID = 1, Active = true },
            new SiteAudit { SiteAuditID = 2, AuditID = 2, SiteID = 1, AccountID = 1, Active = true },
            new SiteAudit { SiteAuditID = 3, AuditID = 3, SiteID = 1, AccountID = 1, Active = true }
        );
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetByIds(new[] { 1, 3 });

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, x => x.SiteAuditID == 1);
        Assert.Contains(result, x => x.SiteAuditID == 3);
    }

    [Fact]
    public void GetByIds_WithNonExistentIds_ReturnsEmptyList()
    {
        // Act
        var result = _service.GetByIds(new[] { 999, 998 });

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    #endregion

    #region Update Tests

    [Fact]
    public void Update_WithNonExistentId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new SiteAudit { SiteAuditID = 999, AuditID = 1, Active = true };

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(999, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public void Update_WithIdMismatch_ThrowsInvalidOperationException()
    {
        // Arrange
        var existingEntity = new SiteAudit 
        { 
            SiteAuditID = 1, 
            AuditID = 1, 
            SiteID = 1, 
            AccountID = 1, 
            Active = true 
        };
        _dbContext.SiteAudit.Add(existingEntity);
        _dbContext.SaveChanges();

        var updateEntity = new SiteAudit { SiteAuditID = 1, AuditID = 999, Active = true };

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, updateEntity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_WithNonExistentId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new SiteAudit { SiteAuditID = 999, AuditID = 1, Active = true };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(999, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithIdMismatch_ThrowsInvalidOperationException()
    {
        // Arrange
        var existingEntity = new SiteAudit 
        { 
            SiteAuditID = 1, 
            AuditID = 1, 
            SiteID = 1, 
            AccountID = 1, 
            Active = true 
        };
        _dbContext.SiteAudit.Add(existingEntity);
        await _dbContext.SaveChangesAsync();

        var updateEntity = new SiteAudit { SiteAuditID = 1, AuditID = 999, Active = true };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, updateEntity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    #endregion

    #region GetAuditSiteAudits Tests

    [Fact]
    public async Task GetAuditSiteAudits_WithNoData_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetAuditSiteAudits(pageNumber: 1, pageSize: 50);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAuditSiteAudits_WithInvalidPageNumber_UsesDefaultPageOne()
    {
        // Arrange
        SeedDataForGetAuditSiteAudits();

        // Act
        var result = await _service.GetAuditSiteAudits(pageNumber: 0, pageSize: 50);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task GetAuditSiteAudits_ReturnsCorrectPageSize()
    {
        // Arrange
        SeedDataForGetAuditSiteAudits();

        // Act
        var result = await _service.GetAuditSiteAudits(pageNumber: 1, pageSize: 1);

        // Assert
        Assert.Single(result);
    }

    [Fact]
    public async Task GetAuditSiteAudits_WithFilter_FiltersCorrectly()
    {
        // Arrange
        SeedDataForGetAuditSiteAudits();
        var filter = new SiteAuditFilterCriteria
        {
            IsComplete = true,
            ActiveOnly = true
        };

        // Act
        var result = await _service.GetAuditSiteAudits(filter, pageNumber: 1, pageSize: 50);

        // Assert
        Assert.NotNull(result);
        Assert.All(result, item => Assert.True(item.IsComplete));
    }

    [Fact]
    public async Task GetAuditSiteAudits_WithAccountFilter_ReturnsOnlyMatchingAccount()
    {
        // Arrange
        SeedDataForGetAuditSiteAudits();
        var filter = new SiteAuditFilterCriteria
        {
            AccountID = 1
        };

        // Act
        var result = await _service.GetAuditSiteAudits(filter, pageNumber: 1, pageSize: 50);

        // Assert
        Assert.NotNull(result);
        Assert.All(result, item => Assert.Equal(1, item.AccountID));
    }

    [Fact]
    public async Task GetAuditSiteAudits_WithSiteFilter_ReturnsOnlyMatchingSite()
    {
        // Arrange
        SeedDataForGetAuditSiteAudits();
        var filter = new SiteAuditFilterCriteria
        {
            SiteID = 1
        };

        // Act
        var result = await _service.GetAuditSiteAudits(filter, pageNumber: 1, pageSize: 50);

        // Assert
        Assert.NotNull(result);
        Assert.All(result, item => Assert.Equal(1, item.SiteID));
    }

    [Fact]
    public async Task GetAuditSiteAudits_WithDateRangeFilter_ReturnsOnlyMatchingDates()
    {
        // Arrange
        SeedDataForGetAuditSiteAudits();
        var fromDate = DateTime.Now.AddDays(-5);
        var toDate = DateTime.Now.AddDays(5);
        var filter = new SiteAuditFilterCriteria
        {
            FromDate = fromDate,
            ToDate = toDate
        };

        // Act
        var result = await _service.GetAuditSiteAudits(filter, pageNumber: 1, pageSize: 50);

        // Assert
        Assert.NotNull(result);
        Assert.All(result, item => 
        {
            Assert.True(item.AuditStartDate >= fromDate);
            Assert.True(item.AuditStartDate <= toDate);
        });
    }

    #endregion

    #region SiteAuditFilterCriteria Tests

    [Fact]
    public void SiteAuditFilterCriteria_GetEffectiveFromDate_WithFromDateSet_ReturnsFromDate()
    {
        // Arrange
        var expectedDate = DateTime.Now.AddDays(-10);
        var filter = new SiteAuditFilterCriteria
        {
            FromDate = expectedDate
        };

        // Act
        var result = filter.GetEffectiveFromDate();

        // Assert
        Assert.Equal(expectedDate, result);
    }

    [Fact]
    public void SiteAuditFilterCriteria_GetEffectiveFromDate_WithDaysBack_CalculatesCorrectDate()
    {
        // Arrange
        var filter = new SiteAuditFilterCriteria
        {
            DaysBack = 30
        };
        var expectedDate = DateTime.Now.AddDays(-30);

        // Act
        var result = filter.GetEffectiveFromDate();

        // Assert
        Assert.NotNull(result);
        Assert.True((expectedDate - result.Value).TotalSeconds < 1); // Allow for small time difference
    }

    [Fact]
    public void SiteAuditFilterCriteria_GetEffectiveFromDate_WithNoDates_ReturnsCalculatedDefault()
    {
        // Arrange
        var filter = new SiteAuditFilterCriteria();

        // Act
        var result = filter.GetEffectiveFromDate();

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public void SiteAuditFilterCriteria_DefaultValues_AreSetCorrectly()
    {
        // Arrange & Act
        var filter = new SiteAuditFilterCriteria();

        // Assert
        Assert.True(filter.ActiveOnly);
        Assert.Equal(3654, filter.DaysBack);
        Assert.Null(filter.IsComplete);
        Assert.Null(filter.FromDate);
        Assert.Null(filter.ToDate);
    }

    #endregion

    #region Helper Methods

    private void SeedDataForGetAuditSiteAudits()
    {
        var account = new Account { AccountID = 1, AccountName = "Test Account", Active = true };
        var site = new Site { SiteID = 1, SiteName = "Test Site", AccountID = 1, Active = true };
        var auditGroup = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test Group", Active = true };
        var audit = new Audit 
        { 
            AuditID = 1, 
            AuditTitle = "Test Audit",
            AuditGroupID = 1,
            TotalAuditScore = 100,
            Passmark = 70,
            Active = true
        };
        var siteAudit = new SiteAudit 
        { 
            SiteAuditID = 1, 
            AuditID = 1, 
            SiteID = 1, 
            AccountID = 1,
            AuditStartDate = DateTime.Now,
            IsComplete = true,
            Active = true 
        };

        _dbContext.Account.Add(account);
        _dbContext.Site.Add(site);
        _dbContext.AuditGroup.Add(auditGroup);
        _dbContext.Audit.Add(audit);
        _dbContext.SiteAudit.Add(siteAudit);
        _dbContext.SaveChanges();
    }

    #endregion
}