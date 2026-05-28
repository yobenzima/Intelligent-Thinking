using AuditNow.Core.Data;
using AuditNow.Core.Events;
using AuditNow.Core.Models;
using AuditNow.Data;
using AuditNow.Services.Incidents;
using Microsoft.EntityFrameworkCore;
using Moq;  
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AuditNow.Services.Tests.Incidents;

public class IncidentServiceTests
{
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly Mock<AuditNowDbContext> _mockDbContext;
    private readonly IncidentService _service;

    public IncidentServiceTests()
    {
        _mockEventPublisher = new Mock<IEventPublisher>();
        
        var options = new DbContextOptionsBuilder<AuditNowDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _mockDbContext = new Mock<AuditNowDbContext>(options);
        
        _service = new IncidentService(_mockEventPublisher.Object, _mockDbContext.Object);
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
        var tEntity = new Incident { IncidentID = 1, Title = "Test Incident" };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((Incident)null);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act & Assert
        var tException = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(tEntity));
        Assert.Contains("does not exist", tException.Message);
    }

    [Fact]
    public async Task Delete_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var tEntity = new Incident { IncidentID = 1, Title = "Test Incident" };
        var tExistingEntity = new Incident { IncidentID = 2, Title = "Test Incident" };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(tExistingEntity);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act & Assert
        var tException = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(tEntity));
        Assert.Contains("Entity ID mismatch", tException.Message);
    }

    [Fact]
    public async Task Delete_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var tEntity = new Incident { IncidentID = 1, Title = "Test Incident", Active = true };
        var tExistingEntity = new Incident { IncidentID = 1, Title = "Test Incident", Active = true };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(tExistingEntity);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);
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
        var tEntity = new Incident { IncidentID = 1, Title = "Test Incident" };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((Incident)null);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act & Assert
        var tException = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(tEntity));
        Assert.Contains("does not exist", tException.Message);
    }

    [Fact]
    public async Task DeleteAsync_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var tEntity = new Incident { IncidentID = 1, Title = "Test Incident" };
        var tExistingEntity = new Incident { IncidentID = 2, Title = "Test Incident" };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(tExistingEntity);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act & Assert
        var tException = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(tEntity));
        Assert.Contains("Entity ID mismatch", tException.Message);
    }

    [Fact]
    public async Task DeleteAsync_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var tEntity = new Incident { IncidentID = 1, Title = "Test Incident", Active = true };
        var tExistingEntity = new Incident { IncidentID = 1, Title = "Test Incident", Active = true };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(tExistingEntity);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);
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
        var tExpectedEntity = new Incident { IncidentID = 1, Title = "Test Incident" };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(tExpectedEntity);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act
        var tResult = _service.GetById(1);

        // Assert
        Assert.NotNull(tResult);
        Assert.Equal(tExpectedEntity.IncidentID, tResult.IncidentID);
        Assert.Equal(tExpectedEntity.Title, tResult.Title);
    }

    [Fact]
    public void GetById_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((Incident)null);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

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
        var tExpectedEntity = new Incident { IncidentID = 1, Title = "Test Incident" };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(tExpectedEntity);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act
        var tResult = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(tResult);
        Assert.Equal(tExpectedEntity.IncidentID, tResult.IncidentID);
        Assert.Equal(tExpectedEntity.Title, tResult.Title);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((Incident)null);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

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
        var tEntity1 = new Incident { IncidentID = 1, Title = "Incident 1" };
        var tEntity2 = new Incident { IncidentID = 2, Title = "Incident 2" };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.Find(1)).Returns(tEntity1);
        tMockSet.Setup(m => m.Find(2)).Returns(tEntity2);
        tMockSet.Setup(m => m.Find(3)).Returns((Incident)null);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act
        var tResult = _service.GetByIds(new[] { 1, 2, 3 });

        // Assert
        Assert.Equal(2, tResult.Count);
        Assert.Contains(tResult, i => i.IncidentID == 1);
        Assert.Contains(tResult, i => i.IncidentID == 2);
    }

    #endregion

    #region GetAll Tests

    [Fact]
    public void GetAll_ReturnsAllEntities()
    {
        // Arrange
        var tData = new List<Incident>
        {
            new Incident { IncidentID = 1, Title = "Incident 1" },
            new Incident { IncidentID = 2, Title = "Incident 2" }
        }.AsQueryable();

        var tMockSet = CreateMockDbSet(tData);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act
        var tResult = _service.GetAll();

        // Assert
        Assert.Equal(2, tResult.Count);
    }

    [Fact]
    public void GetAll_Paged_WithShowInActiveFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var tData = new List<Incident>
        {
            new Incident { IncidentID = 1, Title = "Incident 1", Active = true },
            new Incident { IncidentID = 2, Title = "Incident 2", Active = false },
            new Incident { IncidentID = 3, Title = "Incident 3", Active = true }
        }.AsQueryable();

        var tMockSet = CreateMockDbSet(tData);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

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
        var tData = new List<Incident>
        {
            new Incident { IncidentID = 1, Title = "Incident 1", Active = true },
            new Incident { IncidentID = 2, Title = "Incident 2", Active = false },
            new Incident { IncidentID = 3, Title = "Incident 3", Active = true }
        }.AsQueryable();

        var tMockSet = CreateMockDbSet(tData);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act
        var tResult = _service.GetPaged(0, 10, showInActive: true);

        // Assert
        Assert.Equal(3, tResult.Count);
    }

    [Fact]
    public void GetAll_Paged_ReturnsCorrectPage()
    {
        // Arrange
        var tData = new List<Incident>
        {
            new Incident { IncidentID = 1, Title = "Incident 1", Active = true },
            new Incident { IncidentID = 2, Title = "Incident 2", Active = true },
            new Incident { IncidentID = 3, Title = "Incident 3", Active = true },
            new Incident { IncidentID = 4, Title = "Incident 4", Active = true }
        }.AsQueryable();

        var tMockSet = CreateMockDbSet(tData);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act
        var tResult = _service.GetPaged(1, 2, showInActive: false);

        // Assert
        Assert.Equal(2, tResult.Count);
        Assert.Equal(4, tResult.TotalCount);
        Assert.Equal(1, tResult.PageIndex);
    }

    #endregion

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_ReturnsAllEntities()
    {
        // Arrange
        var tData = new List<Incident>
        {
            new Incident { IncidentID = 1, Title = "Incident 1" },
            new Incident { IncidentID = 2, Title = "Incident 2" }
        }.AsQueryable();

        var tMockSet = CreateMockDbSet(tData);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act
        var tResult = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, tResult.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithShowInActiveFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var tData = new List<Incident>
        {
            new Incident { IncidentID = 1, Title = "Incident 1", Active = true },
            new Incident { IncidentID = 2, Title = "Incident 2", Active = false },
            new Incident { IncidentID = 3, Title = "Incident 3", Active = true }
        }.AsQueryable();

        var tMockSet = CreateMockDbSet(tData);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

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
        var tData = new List<Incident>
        {
            new Incident { IncidentID = 1, Title = "Incident 1", Active = true },
            new Incident { IncidentID = 2, Title = "Incident 2", Active = false },
            new Incident { IncidentID = 3, Title = "Incident 3", Active = true }
        }.AsQueryable();

        var tMockSet = CreateMockDbSet(tData);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act
        var tResult = await _service.GetPagedAsync(0, 10, showInActive: true);

        // Assert
        Assert.Equal(3, tResult.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_ReturnsCorrectPage()
    {
        // Arrange
        var tData = new List<Incident>
        {
            new Incident { IncidentID = 1, Title = "Incident 1", Active = true },
            new Incident { IncidentID = 2, Title = "Incident 2", Active = true },
            new Incident { IncidentID = 3, Title = "Incident 3", Active = true },
            new Incident { IncidentID = 4, Title = "Incident 4", Active = true }
        }.AsQueryable();

        var tMockSet = CreateMockDbSet(tData);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act
        var tResult = await _service.GetPagedAsync(1, 2, showInActive: false);

        // Assert
        Assert.Equal(2, tResult.Count);
        Assert.Equal(4, tResult.TotalCount);
        Assert.Equal(1, tResult.PageIndex);
    }

    #endregion

    #region Update Tests

    [Fact]
    public void Update_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var tEntity = new Incident { IncidentID = 1, Title = "Test Incident" };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((Incident)null);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act & Assert
        var tException = Assert.Throws<InvalidOperationException>(() => _service.Update(1, tEntity));
        Assert.Contains("Not Found", tException.Message);
    }

    [Fact]
    public void Update_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var tEntity = new Incident { IncidentID = 2, Title = "Test Incident" };
        var tExistingEntity = new Incident { IncidentID = 1, Title = "Test Incident" };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(tExistingEntity);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act & Assert
        var tException = Assert.Throws<InvalidOperationException>(() => _service.Update(1, tEntity));
        Assert.Contains("Does Not Match", tException.Message);
    }

    [Fact]
    public void Update_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var tEntity = new Incident { IncidentID = 1, Title = "Updated Incident" };
        var tExistingEntity = new Incident { IncidentID = 1, Title = "Original Incident" };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(tExistingEntity);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Returns(1);
        var tMockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Incident>>(null);
        _mockDbContext.Setup(c => c.Entry(tEntity)).Returns(tMockEntry.Object);

        // Act
        var tResult = _service.Update(1, tEntity);

        // Assert
        Assert.Equal(1, tResult);
        _mockDbContext.Verify(c => c.SaveChanges(), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdated(tEntity), Times.Once);
    }

    [Fact]
    public void Update_WithConcurrencyException_ThrowsInvalidOperationException()
    {
        // Arrange
        var tEntity = new Incident { IncidentID = 1, Title = "Updated Incident" };
        var tExistingEntity = new Incident { IncidentID = 1, Title = "Original Incident" };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(tExistingEntity);
        tMockSet.Setup(m => m.Any(It.IsAny<System.Linq.Expressions.Expression<Func<Incident, bool>>>())).Returns(false);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Throws<DbUpdateConcurrencyException>();
        var tMockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Incident>>(null);
        _mockDbContext.Setup(c => c.Entry(tEntity)).Returns(tMockEntry.Object);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => _service.Update(1, tEntity));
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var tEntity = new Incident { IncidentID = 1, Title = "Test Incident" };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((Incident)null);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act & Assert
        var tException = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, tEntity));
        Assert.Contains("Not Found", tException.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var tEntity = new Incident { IncidentID = 2, Title = "Test Incident" };
        var tExistingEntity = new Incident { IncidentID = 1, Title = "Test Incident" };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(tExistingEntity);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);

        // Act & Assert
        var tException = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, tEntity));
        Assert.Contains("Does Not Match", tException.Message);
    }

    [Fact]
    public async Task UpdateAsync_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var tEntity = new Incident { IncidentID = 1, Title = "Updated Incident" };
        var tExistingEntity = new Incident { IncidentID = 1, Title = "Original Incident" };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(tExistingEntity);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);
        var tMockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Incident>>(null);
        _mockDbContext.Setup(c => c.Entry(tEntity)).Returns(tMockEntry.Object);

        // Act
        var tResult = await _service.UpdateAsync(1, tEntity);

        // Assert
        Assert.Equal(1, tResult);
        _mockDbContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdated(tEntity), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithConcurrencyException_ThrowsInvalidOperationException()
    {
        // Arrange
        var tEntity = new Incident { IncidentID = 1, Title = "Updated Incident" };
        var tExistingEntity = new Incident { IncidentID = 1, Title = "Original Incident" };
        var tMockSet = new Mock<DbSet<Incident>>();
        tMockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(tExistingEntity);
        tMockSet.Setup(m => m.Any(It.IsAny<System.Linq.Expressions.Expression<Func<Incident, bool>>>())).Returns(false);
        _mockDbContext.Setup(c => c.Incident).Returns(tMockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new DbUpdateConcurrencyException());
        var tMockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Incident>>(null);
        _mockDbContext.Setup(c => c.Entry(tEntity)).Returns(tMockEntry.Object);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, tEntity));
    }

    #endregion

    #region Helper Methods

    private Mock<DbSet<T>> CreateMockDbSet<T>(IQueryable<T> data) where T : class
    {
        var tMockSet = new Mock<DbSet<T>>();
        tMockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(data.Provider);
        tMockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
        tMockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
        tMockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
        return tMockSet;
    }

    #endregion
}