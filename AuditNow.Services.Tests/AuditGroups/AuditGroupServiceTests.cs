using AuditNow.Core.Data;
using AuditNow.Core.Events;
using AuditNow.Core.Models;
using AuditNow.Data;
using AuditNow.Services.AuditGroups;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AuditNow.Services.Tests.AuditGroups;

public class AuditGroupServiceTests
{
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly Mock<AuditNowDbContext> _mockDbContext;
    private readonly AuditGroupService _service;

    public AuditGroupServiceTests()
    {
        _mockEventPublisher = new Mock<IEventPublisher>();
        
        var options = new DbContextOptionsBuilder<AuditNowDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _mockDbContext = new Mock<AuditNowDbContext>(options);
        
        _service = new AuditGroupService(_mockEventPublisher.Object, _mockDbContext.Object);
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
        var entity = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test" };
        var mockSet = new Mock<DbSet<AuditGroup>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((AuditGroup)null);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task Delete_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test" };
        var existingEntity = new AuditGroup { AuditGroupID = 2, AuditGroupName = "Test" };
        var mockSet = new Mock<DbSet<AuditGroup>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task Delete_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test", Active = true };
        var existingEntity = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test", Active = true };
        var mockSet = new Mock<DbSet<AuditGroup>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Returns(1);

        // Act
        await _service.Delete(entity);

        // Assert
        Assert.False(existingEntity.Active);
        _mockDbContext.Verify(c => c.SaveChanges(), Times.Once);
        _mockEventPublisher.Verify(e => e.Publish(It.Is<EntityUpdatedEvent<AuditGroup>>(evt => evt.Entity == entity)), Times.Once);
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
        var entity = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test" };
        var mockSet = new Mock<DbSet<AuditGroup>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((AuditGroup)null);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test", Active = true };
        var existingEntity = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test", Active = true };
        var mockSet = new Mock<DbSet<AuditGroup>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

        // Act
        await _service.DeleteAsync(entity);

        // Assert
        Assert.False(existingEntity.Active);
        _mockDbContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        _mockEventPublisher.Verify(e => e.PublishAsync(It.Is<EntityUpdatedEvent<AuditGroup>>(evt => evt.Entity == entity)), Times.Once);
    }

    #endregion

    #region GetById Tests

    [Fact]
    public void GetById_WithValidId_ReturnsEntity()
    {
        // Arrange
        var expectedEntity = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test" };
        var mockSet = new Mock<DbSet<AuditGroup>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(expectedEntity);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);

        // Act
        var result = _service.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.AuditGroupID, result.AuditGroupID);
        Assert.Equal(expectedEntity.AuditGroupName, result.AuditGroupName);
    }

    [Fact]
    public void GetById_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var mockSet = new Mock<DbSet<AuditGroup>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((AuditGroup)null);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<KeyNotFoundException>(() => _service.GetById(999));
        Assert.Contains("not found", exception.Message);
    }

    #endregion

    #region GetByIdAsync Tests

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsEntity()
    {
        // Arrange
        var expectedEntity = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test" };
        var mockSet = new Mock<DbSet<AuditGroup>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(expectedEntity);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.AuditGroupID, result.AuditGroupID);
        Assert.Equal(expectedEntity.AuditGroupName, result.AuditGroupName);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var mockSet = new Mock<DbSet<AuditGroup>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((AuditGroup)null);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetByIdAsync(999));
        Assert.Contains("not found", exception.Message);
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
        var entity1 = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test1" };
        var entity2 = new AuditGroup { AuditGroupID = 2, AuditGroupName = "Test2" };
        var mockSet = new Mock<DbSet<AuditGroup>>();
        mockSet.Setup(m => m.Find(1)).Returns(entity1);
        mockSet.Setup(m => m.Find(2)).Returns(entity2);
        mockSet.Setup(m => m.Find(3)).Returns((AuditGroup)null);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);

        // Act
        var result = _service.GetByIds(new[] { 1, 2, 3 });

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, e => e.AuditGroupID == 1);
        Assert.Contains(result, e => e.AuditGroupID == 2);
    }

    #endregion

    #region GetAll Tests

    [Fact]
    public void GetAll_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<AuditGroup>
        {
            new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test1" },
            new AuditGroup { AuditGroupID = 2, AuditGroupName = "Test2" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetAll_Paged_WithShowInActiveFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<AuditGroup>
        {
            new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test1", Active = true },
            new AuditGroup { AuditGroupID = 2, AuditGroupName = "Test2", Active = false },
            new AuditGroup { AuditGroupID = 3, AuditGroupName = "Test3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(0, 10, showInActive: false);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.True(item.Active));
    }

    [Fact]
    public void GetAll_Paged_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var data = new List<AuditGroup>();
        for (int i = 1; i <= 25; i++)
        {
            data.Add(new AuditGroup { AuditGroupID = i, AuditGroupName = $"Test{i}", Active = true });
        }
        var queryableData = data.AsQueryable();

        var mockSet = CreateMockDbSet(queryableData);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(pageIndex: 1, pageSize: 10, showInActive: false);

        // Assert
        Assert.Equal(10, result.Count);
        Assert.Equal(25, result.TotalCount);
        Assert.Equal(1, result.PageIndex);
        Assert.Equal(10, result.PageSize);
    }

    #endregion

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<AuditGroup>
        {
            new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test1" },
            new AuditGroup { AuditGroupID = 2, AuditGroupName = "Test2" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithShowInActiveFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<AuditGroup>
        {
            new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test1", Active = true },
            new AuditGroup { AuditGroupID = 2, AuditGroupName = "Test2", Active = false },
            new AuditGroup { AuditGroupID = 3, AuditGroupName = "Test3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);

        // Act
        var result = await _service.GetPagedAsync(0, 10, showInActive: false);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.True(item.Active));
    }

    #endregion

    #region Update Tests

    [Fact]
    public void Update_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Commercial Audits" };
        var mockSet = new Mock<DbSet<AuditGroup>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((AuditGroup)null);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public void Update_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new AuditGroup { AuditGroupID = 2, AuditGroupName = "Test" };
        var existingEntity = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test" };
        var mockSet = new Mock<DbSet<AuditGroup>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public void Update_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var entity = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Updated" };
        var existingEntity = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Original" };
        var mockSet = new Mock<DbSet<AuditGroup>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Returns(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<AuditGroup>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act
        var result = _service.Update(1, entity);

        // Assert
        Assert.Equal(1, result);
        _mockDbContext.Verify(c => c.SaveChanges(), Times.Once);
        _mockEventPublisher.Verify(e => e.Publish(It.Is<EntityUpdatedEvent<AuditGroup>>(evt => evt.Entity == entity)), Times.Once);
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Test" };
        var mockSet = new Mock<DbSet<AuditGroup>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((AuditGroup)null);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var entity = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Updated" };
        var existingEntity = new AuditGroup { AuditGroupID = 1, AuditGroupName = "Original" };
        var mockSet = new Mock<DbSet<AuditGroup>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.AuditGroup).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<AuditGroup>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act
        var result = await _service.UpdateAsync(1, entity);

        // Assert
        Assert.Equal(1, result);
        _mockDbContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        _mockEventPublisher.Verify(e => e.Publish(It.Is<EntityUpdatedEvent<AuditGroup>>(evt => evt.Entity == entity)), Times.Once);
    }

    #endregion

    #region Helper Methods

    private Mock<DbSet<T>> CreateMockDbSet<T>(IQueryable<T> data) where T : class
    {
        var mockSet = new Mock<DbSet<T>>();
        mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
        return mockSet;
    }

    #endregion
}