using AuditNow.Core;
using AuditNow.Core.Events;
using AuditNow.Core.Models;
using AuditNow.Data;
using AuditNow.Services.DistributionLists;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AuditNow.Services.Tests.DistributionLists;

public class DistributionListServiceTests
{
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly Mock<AuditNowDbContext> _mockDbContext;
    private readonly DistributionListService _service;

    public DistributionListServiceTests()
    {
        _mockEventPublisher = new Mock<IEventPublisher>();

        var tOptions = new DbContextOptionsBuilder<AuditNowDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _mockDbContext = new Mock<AuditNowDbContext>(tOptions);

        _service = new DistributionListService(_mockEventPublisher.Object, _mockDbContext.Object);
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
        var tEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Test List" };
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((DistributionList)null);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act & Assert
        var tException = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(tEntity));
        Assert.Contains("does not exist", tException.Message);
    }

    [Fact]
    public async Task Delete_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var tEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Test List" };
        var tExistingEntity = new DistributionList { DistributionListID = 2, DistributionListName = "Test List" };
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(tExistingEntity);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act & Assert
        var tException = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(tEntity));
        Assert.Contains("Entity ID mismatch", tException.Message);
    }

    [Fact]
    public async Task Delete_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var tEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Test List", Active = true };
        var tExistingEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Test List", Active = true };
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(tExistingEntity);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Returns(1);

        // Act
        await _service.Delete(tEntity);

        // Assert
        Assert.False(tExistingEntity.Active);
        _mockDbContext.Verify(c => c.SaveChanges(), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdated(tEntity), Times.Once);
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
        var tEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Test List" };
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((DistributionList)null);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act & Assert
        var tException = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(tEntity));
        Assert.Contains("does not exist", tException.Message);
    }

    [Fact]
    public async Task DeleteAsync_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var tEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Test List" };
        var tExistingEntity = new DistributionList { DistributionListID = 2, DistributionListName = "Test List" };
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(tExistingEntity);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act & Assert
        var tException = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(tEntity));
        Assert.Contains("Entity ID mismatch", tException.Message);
    }

    [Fact]
    public async Task DeleteAsync_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var tEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Test List", Active = true };
        var tExistingEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Test List", Active = true };
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(tExistingEntity);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

        // Act
        await _service.DeleteAsync(tEntity);

        // Assert
        Assert.False(tExistingEntity.Active);
        _mockDbContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdatedAsync(tEntity), Times.Once);
    }

    #endregion

    #region GetById Tests

    [Fact]
    public void GetById_WithValidId_ReturnsEntity()
    {
        // Arrange
        var tExpectedEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Test List" };
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(tExpectedEntity);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act
        var tResult = _service.GetById(1);

        // Assert
        Assert.NotNull(tResult);
        Assert.Equal(tExpectedEntity.DistributionListID, tResult.DistributionListID);
        Assert.Equal(tExpectedEntity.DistributionListName, tResult.DistributionListName);
    }

    [Fact]
    public void GetById_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((DistributionList)null);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act & Assert
        var tException = Assert.Throws<KeyNotFoundException>(() => _service.GetById(999));
        Assert.Contains("not found", tException.Message);
    }

    #endregion

    #region GetByIdAsync Tests

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsEntity()
    {
        // Arrange
        var tExpectedEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Test List" };
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(tExpectedEntity);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act
        var tResult = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(tResult);
        Assert.Equal(tExpectedEntity.DistributionListID, tResult.DistributionListID);
        Assert.Equal(tExpectedEntity.DistributionListName, tResult.DistributionListName);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((DistributionList)null);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act & Assert
        var tException = await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetByIdAsync(999));
        Assert.Contains("not found", tException.Message);
    }

    #endregion

    #region GetByIds Tests

    [Fact]
    public void GetByIds_WithNullArray_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _service.GetByIds(null));
    }

    [Fact]
    public void GetByIds_WithValidIds_ReturnsMatchingEntities()
    {
        // Arrange
        var tEntity1 = new DistributionList { DistributionListID = 1, DistributionListName = "List 1" };
        var tEntity2 = new DistributionList { DistributionListID = 2, DistributionListName = "List 2" };
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.Find(1)).Returns(tEntity1);
        tMockSet.Setup(m => m.Find(2)).Returns(tEntity2);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act
        var tResult = _service.GetByIds(new[] { 1, 2 });

        // Assert
        Assert.Equal(2, tResult.Count);
    }

    [Fact]
    public void GetByIds_WithSomeNonExistentIds_ReturnsOnlyExistingEntities()
    {
        // Arrange
        var tEntity1 = new DistributionList { DistributionListID = 1, DistributionListName = "List 1" };
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.Find(1)).Returns(tEntity1);
        tMockSet.Setup(m => m.Find(999)).Returns((DistributionList)null);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act
        var tResult = _service.GetByIds(new[] { 1, 999 });

        // Assert
        Assert.Single(tResult);
        Assert.Equal(1, tResult[0].DistributionListID);
    }

    #endregion

    #region GetAll Tests

    [Fact]
    public void GetAll_ReturnsAllEntities()
    {
        // Arrange
        var tData = new List<DistributionList>
        {
            new DistributionList { DistributionListID = 1, DistributionListName = "List 1" },
            new DistributionList { DistributionListID = 2, DistributionListName = "List 2" }
        }.AsQueryable();

        var tMockSet = CreateMockDbSet(tData);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act
        var tResult = _service.GetAll();

        // Assert
        Assert.Equal(2, tResult.Count);
    }

    [Fact]
    public void GetAll_Paged_WithShowInActiveFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var tData = new List<DistributionList>
        {
            new DistributionList { DistributionListID = 1, DistributionListName = "List 1", Active = true },
            new DistributionList { DistributionListID = 2, DistributionListName = "List 2", Active = false },
            new DistributionList { DistributionListID = 3, DistributionListName = "List 3", Active = true }
        }.AsQueryable();

        var tMockSet = CreateMockDbSet(tData);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act
        var tResult = _service.GetPaged(0, 10, showInActive: false);

        // Assert
        Assert.Equal(2, tResult.Count);
        Assert.All(tResult, item => Assert.True(item.Active));
    }

    [Fact]
    public void GetAll_Paged_WithShowInActiveTrue_ReturnsAllEntities()
    {
        // Arrange
        var tData = new List<DistributionList>
        {
            new DistributionList { DistributionListID = 1, DistributionListName = "List 1", Active = true },
            new DistributionList { DistributionListID = 2, DistributionListName = "List 2", Active = false }
        }.AsQueryable();

        var tMockSet = CreateMockDbSet(tData);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act
        var tResult = _service.GetPaged(0, 10, showInActive: true);

        // Assert
        Assert.Equal(2, tResult.Count);
    }

    [Fact]
    public void GetAll_Paged_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var tData = new List<DistributionList>
        {
            new DistributionList { DistributionListID = 1, DistributionListName = "List 1", Active = true },
            new DistributionList { DistributionListID = 2, DistributionListName = "List 2", Active = true },
            new DistributionList { DistributionListID = 3, DistributionListName = "List 3", Active = true }
        }.AsQueryable();

        var tMockSet = CreateMockDbSet(tData);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act
        var tResult = _service.GetPaged(0, 2, showInActive: false);

        // Assert
        Assert.Equal(2, tResult.Count);
        Assert.Equal(3, tResult.TotalCount);
    }

    #endregion

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_ReturnsAllEntities()
    {
        // Arrange
        var tData = new List<DistributionList>
        {
            new DistributionList { DistributionListID = 1, DistributionListName = "List 1" },
            new DistributionList { DistributionListID = 2, DistributionListName = "List 2" }
        }.AsQueryable();

        var tMockSet = CreateMockDbSet(tData);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act
        var tResult = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, tResult.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithShowInActiveFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var tData = new List<DistributionList>
        {
            new DistributionList { DistributionListID = 1, DistributionListName = "List 1", Active = true },
            new DistributionList { DistributionListID = 2, DistributionListName = "List 2", Active = false },
            new DistributionList { DistributionListID = 3, DistributionListName = "List 3", Active = true }
        }.AsQueryable();

        var tMockSet = CreateMockDbSet(tData);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act
        var tResult = await _service.GetPagedAsync(0, 10, showInActive: false);

        // Assert
        Assert.Equal(2, tResult.Count);
        Assert.All(tResult, item => Assert.True(item.Active));
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithShowInActiveTrue_ReturnsAllEntities()
    {
        // Arrange
        var tData = new List<DistributionList>
        {
            new DistributionList { DistributionListID = 1, DistributionListName = "List 1", Active = true },
            new DistributionList { DistributionListID = 2, DistributionListName = "List 2", Active = false }
        }.AsQueryable();

        var tMockSet = CreateMockDbSet(tData);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act
        var tResult = await _service.GetPagedAsync(0, 10, showInActive: true);

        // Assert
        Assert.Equal(2, tResult.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var tData = new List<DistributionList>
        {
            new DistributionList { DistributionListID = 1, DistributionListName = "List 1", Active = true },
            new DistributionList { DistributionListID = 2, DistributionListName = "List 2", Active = true },
            new DistributionList { DistributionListID = 3, DistributionListName = "List 3", Active = true }
        }.AsQueryable();

        var tMockSet = CreateMockDbSet(tData);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act
        var tResult = await _service.GetPagedAsync(0, 2, showInActive: false);

        // Assert
        Assert.Equal(2, tResult.Count);
        Assert.Equal(3, tResult.TotalCount);
    }

    #endregion

    #region Update Tests

    [Fact]
    public void Update_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var tEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Test List" };
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((DistributionList)null);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act & Assert
        var tException = Assert.Throws<InvalidOperationException>(() => _service.Update(1, tEntity));
        Assert.Contains("Not Found", tException.Message);
    }

    [Fact]
    public void Update_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var tEntity = new DistributionList { DistributionListID = 2, DistributionListName = "Test List" };
        var tExistingEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Test List" };
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(tExistingEntity);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act & Assert
        var tException = Assert.Throws<InvalidOperationException>(() => _service.Update(1, tEntity));
        Assert.Contains("Does Not Match", tException.Message);
    }

    [Fact]
    public void Update_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var tEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Updated List" };
        var tExistingEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Original List" };
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(tExistingEntity);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Returns(1);
        var tMockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<DistributionList>>(null);
        _mockDbContext.Setup(c => c.Entry(tEntity)).Returns(tMockEntry.Object);

        // Act
        var tResult = _service.Update(1, tEntity);

        // Assert
        Assert.Equal(1, tResult);
        _mockDbContext.Verify(c => c.SaveChanges(), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdated(tEntity), Times.Once);
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var tEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Test List" };
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((DistributionList)null);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act & Assert
        var tException = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, tEntity));
        Assert.Contains("Not Found", tException.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var tEntity = new DistributionList { DistributionListID = 2, DistributionListName = "Test List" };
        var tExistingEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Test List" };
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(tExistingEntity);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);

        // Act & Assert
        var tException = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, tEntity));
        Assert.Contains("Does Not Match", tException.Message);
    }

    [Fact]
    public async Task UpdateAsync_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var tEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Updated List" };
        var tExistingEntity = new DistributionList { DistributionListID = 1, DistributionListName = "Original List" };
        var tMockSet = new Mock<DbSet<DistributionList>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(tExistingEntity);
        _mockDbContext.Setup(c => c.DistributionList).Returns(tMockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);
        var tMockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<DistributionList>>(null);
        _mockDbContext.Setup(c => c.Entry(tEntity)).Returns(tMockEntry.Object);

        // Act
        var tResult = await _service.UpdateAsync(1, tEntity);

        // Assert
        Assert.Equal(1, tResult);
        _mockDbContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdated(tEntity), Times.Once);
    }

    #endregion

    #region Helper Methods

    private Mock<DbSet<T>> CreateMockDbSet<T>(IQueryable<T> tData) where T : class
    {
        var tMockSet = new Mock<DbSet<T>>();
        tMockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(tData.Provider);
        tMockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(tData.Expression);
        tMockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(tData.ElementType);
        tMockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(tData.GetEnumerator());
        return tMockSet;
    }

    #endregion
}