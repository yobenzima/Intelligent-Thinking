using AuditNow.Core;
using AuditNow.Core.Events;
using AuditNow.Core.Models;
using AuditNow.Data;
using AuditNow.Services.MiscellaneousTypes;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AuditNow.Services.Tests.MiscellaneousTypes;

public class IncidentTypeServiceTests
{
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly Mock<AuditNowDbContext> _mockDbContext;
    private readonly IncidentTypeService _service;

    public IncidentTypeServiceTests()
    {
        _mockEventPublisher = new Mock<IEventPublisher>();
        
        var options = new DbContextOptionsBuilder<AuditNowDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _mockDbContext = new Mock<AuditNowDbContext>(options);
        
        _service = new IncidentTypeService(_mockEventPublisher.Object, _mockDbContext.Object);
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
        var entity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Test Incident" };
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((IncidentType)null);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task Delete_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Test Incident" };
        var existingEntity = new IncidentType { IncidentTypeID = 2, IncidentTypeName = "Test Incident" };
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task Delete_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Test Incident", Active = true };
        var existingEntity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Test Incident", Active = true };
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Returns(1);

        // Act
        await _service.Delete(entity);

        // Assert
        Assert.False(existingEntity.Active);
        _mockDbContext.Verify(c => c.SaveChanges(), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdated(entity), Times.Once);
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
        var entity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Test Incident" };
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((IncidentType)null);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Test Incident" };
        var existingEntity = new IncidentType { IncidentTypeID = 2, IncidentTypeName = "Test Incident" };
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Test Incident", Active = true };
        var existingEntity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Test Incident", Active = true };
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

        // Act
        await _service.DeleteAsync(entity);

        // Assert
        Assert.False(existingEntity.Active);
        _mockDbContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdatedAsync(entity), Times.Once);
    }

    #endregion

    #region GetById Tests

    [Fact]
    public void GetById_WithValidId_ReturnsEntity()
    {
        // Arrange
        var expectedEntity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Test Incident" };
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(expectedEntity);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act
        var result = _service.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.IncidentTypeID, result.IncidentTypeID);
        Assert.Equal(expectedEntity.IncidentTypeName, result.IncidentTypeName);
    }

    [Fact]
    public void GetById_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((IncidentType)null);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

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
        var expectedEntity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Test Incident" };
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(expectedEntity);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.IncidentTypeID, result.IncidentTypeID);
        Assert.Equal(expectedEntity.IncidentTypeName, result.IncidentTypeName);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((IncidentType)null);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetByIdAsync(999));
        Assert.Contains("not found", exception.Message);
    }

    #endregion

    #region GetByIds Tests

    [Fact]
    public void GetByIds_WithValidIds_ReturnsEntities()
    {
        // Arrange
        var entity1 = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Incident 1" };
        var entity2 = new IncidentType { IncidentTypeID = 2, IncidentTypeName = "Incident 2" };
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.Find(1)).Returns(entity1);
        mockSet.Setup(m => m.Find(2)).Returns(entity2);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act
        var result = _service.GetByIds(new[] { 1, 2 });

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetByIds_WithMixedValidInvalidIds_ReturnsOnlyValidEntities()
    {
        // Arrange
        var entity1 = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Incident 1" };
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.Find(1)).Returns(entity1);
        mockSet.Setup(m => m.Find(999)).Returns((IncidentType)null);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act
        var result = _service.GetByIds(new[] { 1, 999 });

        // Assert
        Assert.Single(result);
        Assert.Equal(1, result[0].IncidentTypeID);
    }

    [Fact]
    public void GetByIds_WithNullIds_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _service.GetByIds(null));
    }

    #endregion

    #region GetAll Tests

    [Fact]
    public void GetAll_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<IncidentType>
        {
            new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Incident 1" },
            new IncidentType { IncidentTypeID = 2, IncidentTypeName = "Incident 2" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetAll_Paged_WithShowInActiveFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<IncidentType>
        {
            new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Incident 1", Active = true },
            new IncidentType { IncidentTypeID = 2, IncidentTypeName = "Incident 2", Active = false },
            new IncidentType { IncidentTypeID = 3, IncidentTypeName = "Incident 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(0, 10, showInActive: false);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.True(item.Active));
    }

    [Fact]
    public void GetAll_Paged_WithShowInActiveTrue_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<IncidentType>
        {
            new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Incident 1", Active = true },
            new IncidentType { IncidentTypeID = 2, IncidentTypeName = "Incident 2", Active = false },
            new IncidentType { IncidentTypeID = 3, IncidentTypeName = "Incident 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(0, 10, showInActive: true);

        // Assert
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void GetAll_Paged_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var data = new List<IncidentType>
        {
            new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Incident 1", Active = true },
            new IncidentType { IncidentTypeID = 2, IncidentTypeName = "Incident 2", Active = true },
            new IncidentType { IncidentTypeID = 3, IncidentTypeName = "Incident 3", Active = true },
            new IncidentType { IncidentTypeID = 4, IncidentTypeName = "Incident 4", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(1, 2, showInActive: true);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(3, result[0].IncidentTypeID);
        Assert.Equal(4, result[1].IncidentTypeID);
    }

    #endregion

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<IncidentType>
        {
            new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Incident 1" },
            new IncidentType { IncidentTypeID = 2, IncidentTypeName = "Incident 2" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithShowInActiveFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<IncidentType>
        {
            new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Incident 1", Active = true },
            new IncidentType { IncidentTypeID = 2, IncidentTypeName = "Incident 2", Active = false },
            new IncidentType { IncidentTypeID = 3, IncidentTypeName = "Incident 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act
        var result = await _service.GetPagedAsync(0, 10, showInActive: false);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.True(item.Active));
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithShowInActiveTrue_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<IncidentType>
        {
            new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Incident 1", Active = true },
            new IncidentType { IncidentTypeID = 2, IncidentTypeName = "Incident 2", Active = false },
            new IncidentType { IncidentTypeID = 3, IncidentTypeName = "Incident 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act
        var result = await _service.GetPagedAsync(0, 10, showInActive: true);

        // Assert
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var data = new List<IncidentType>
        {
            new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Incident 1", Active = true },
            new IncidentType { IncidentTypeID = 2, IncidentTypeName = "Incident 2", Active = true },
            new IncidentType { IncidentTypeID = 3, IncidentTypeName = "Incident 3", Active = true },
            new IncidentType { IncidentTypeID = 4, IncidentTypeName = "Incident 4", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act
        var result = await _service.GetPagedAsync(1, 2, showInActive: true);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(3, result[0].IncidentTypeID);
        Assert.Equal(4, result[1].IncidentTypeID);
    }

    #endregion

    #region Update Tests

    [Fact]
    public void Update_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Test Incident" };
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((IncidentType)null);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public void Update_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new IncidentType { IncidentTypeID = 2, IncidentTypeName = "Test Incident" };
        var existingEntity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Test Incident" };
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public void Update_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var entity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Updated Incident" };
        var existingEntity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Original Incident" };
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Returns(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<IncidentType>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act
        var result = _service.Update(1, entity);

        // Assert
        Assert.Equal(1, result);
        _mockDbContext.Verify(c => c.SaveChanges(), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdated(entity), Times.Once);
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Test Incident" };
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((IncidentType)null);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new IncidentType { IncidentTypeID = 2, IncidentTypeName = "Test Incident" };
        var existingEntity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Test Incident" };
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var entity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Updated Incident" };
        var existingEntity = new IncidentType { IncidentTypeID = 1, IncidentTypeName = "Original Incident" };
        var mockSet = new Mock<DbSet<IncidentType>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.IncidentType).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<IncidentType>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act
        var result = await _service.UpdateAsync(1, entity);

        // Assert
        Assert.Equal(1, result);
        _mockDbContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdated(entity), Times.Once);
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