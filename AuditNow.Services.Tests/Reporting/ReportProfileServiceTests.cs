using AuditNow.Core.Data;
using AuditNow.Core.Events;
using AuditNow.Core.Models;
using AuditNow.Data;
using AuditNow.Services.Reporting;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AuditNow.Services.Tests.Reporting;

public class ReportProfileServiceTests
{
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly Mock<AuditNowDbContext> _mockDbContext;
    private readonly ReportProfileService _service;

    public ReportProfileServiceTests()
    {
        _mockEventPublisher = new Mock<IEventPublisher>();
        
        var options = new DbContextOptionsBuilder<AuditNowDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _mockDbContext = new Mock<AuditNowDbContext>(options);
        
        _service = new ReportProfileService(_mockEventPublisher.Object, _mockDbContext.Object);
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
        var entity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((ReportProfile)null);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task Delete_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new ReportProfile { ReportProfileID = 2, ReportProfileName = "Test Profile" };
        var existingEntity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Test Profile", Active = true };
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task Delete_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Test Profile", Active = true };
        var existingEntity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Test Profile", Active = true };
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Returns(1);

        // Act
        await _service.Delete(entity);

        // Assert
        Assert.False(existingEntity.Active);
        _mockDbContext.Verify(c => c.SaveChanges(), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityDeleted(entity), Times.Once);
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
        var entity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((ReportProfile)null);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new ReportProfile { ReportProfileID = 2, ReportProfileName = "Test Profile" };
        var existingEntity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Test Profile", Active = true };
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Test Profile", Active = true };
        var existingEntity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Test Profile", Active = true };
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

        // Act
        await _service.DeleteAsync(entity);

        // Assert
        Assert.False(existingEntity.Active);
        _mockDbContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityDeletedAsync(entity), Times.Once);
    }

    #endregion

    #region GetById Tests

    [Fact]
    public void GetById_WithZeroId_ReturnsNull()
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
    public void GetById_WithValidId_ReturnsEntity()
    {
        // Arrange
        var expectedEntity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(expectedEntity);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act
        var result = _service.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.ReportProfileID, result.ReportProfileID);
        Assert.Equal(expectedEntity.ReportProfileName, result.ReportProfileName);
    }

    [Fact]
    public void GetById_WithNonExistentId_ReturnsNull()
    {
        // Arrange
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((ReportProfile)null);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act
        var result = _service.GetById(999);

        // Assert
        Assert.Null(result);
    }

    #endregion

    #region GetByIdAsync Tests

    [Fact]
    public async Task GetByIdAsync_WithZeroId_ReturnsNull()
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
    public async Task GetByIdAsync_WithValidId_ReturnsEntity()
    {
        // Arrange
        var expectedEntity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(expectedEntity);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.ReportProfileID, result.ReportProfileID);
        Assert.Equal(expectedEntity.ReportProfileName, result.ReportProfileName);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ReturnsNull()
    {
        // Arrange
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((ReportProfile)null);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    #endregion

    #region GetAll Tests

    [Fact]
    public void GetAll_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<ReportProfile>
        {
            new ReportProfile { ReportProfileID = 1, ReportProfileName = "Profile 1" },
            new ReportProfile { ReportProfileID = 2, ReportProfileName = "Profile 2" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetAll_ReturnsOrderedEntities()
    {
        // Arrange
        var data = new List<ReportProfile>
        {
            new ReportProfile { ReportProfileID = 3, ReportProfileName = "C Profile" },
            new ReportProfile { ReportProfileID = 1, ReportProfileName = "B Profile" },
            new ReportProfile { ReportProfileID = 2, ReportProfileName = "A Profile" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal(1, result[0].ReportProfileID);
        Assert.Equal(2, result[1].ReportProfileID);
        Assert.Equal(3, result[2].ReportProfileID);
    }

    [Fact]
    public void GetAll_Paged_WithShowHiddenFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<ReportProfile>
        {
            new ReportProfile { ReportProfileID = 1, ReportProfileName = "Profile 1", Active = true },
            new ReportProfile { ReportProfileID = 2, ReportProfileName = "Profile 2", Active = false },
            new ReportProfile { ReportProfileID = 3, ReportProfileName = "Profile 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(0, 10, showHidden: false);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.True(item.Active));
    }

    [Fact]
    public void GetAll_Paged_WithShowHiddenTrue_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<ReportProfile>
        {
            new ReportProfile { ReportProfileID = 1, ReportProfileName = "Profile 1", Active = true },
            new ReportProfile { ReportProfileID = 2, ReportProfileName = "Profile 2", Active = false },
            new ReportProfile { ReportProfileID = 3, ReportProfileName = "Profile 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(0, 10, showHidden: true);

        // Assert
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void GetAll_Paged_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var data = new List<ReportProfile>
        {
            new ReportProfile { ReportProfileID = 1, ReportProfileName = "Profile 1", Active = true },
            new ReportProfile { ReportProfileID = 2, ReportProfileName = "Profile 2", Active = true },
            new ReportProfile { ReportProfileID = 3, ReportProfileName = "Profile 3", Active = true },
            new ReportProfile { ReportProfileID = 4, ReportProfileName = "Profile 4", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(1, 2, showHidden: false);

        // Assert
        Assert.Equal(2, result.PageSize);
        Assert.Equal(1, result.PageIndex);
        Assert.Equal(4, result.TotalCount);
    }

    #endregion

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<ReportProfile>
        {
            new ReportProfile { ReportProfileID = 1, ReportProfileName = "Profile 1" },
            new ReportProfile { ReportProfileID = 2, ReportProfileName = "Profile 2" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOrderedEntities()
    {
        // Arrange
        var data = new List<ReportProfile>
        {
            new ReportProfile { ReportProfileID = 3, ReportProfileName = "C Profile" },
            new ReportProfile { ReportProfileID = 1, ReportProfileName = "B Profile" },
            new ReportProfile { ReportProfileID = 2, ReportProfileName = "A Profile" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal(1, result[0].ReportProfileID);
        Assert.Equal(2, result[1].ReportProfileID);
        Assert.Equal(3, result[2].ReportProfileID);
    }

    [Fact]
    public async Task GetAllAsync_Paged_ReturnsPagedList()
    {
        // Arrange
        var data = new List<ReportProfile>
        {
            new ReportProfile { ReportProfileID = 1, ReportProfileName = "Profile 1" },
            new ReportProfile { ReportProfileID = 2, ReportProfileName = "Profile 2" },
            new ReportProfile { ReportProfileID = 3, ReportProfileName = "Profile 3" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act
        var result = await _service.GetPagedAsync(0, 10);

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal(0, result.PageIndex);
        Assert.Equal(10, result.PageSize);
    }

    #endregion

    #region GetByIds Tests

    [Fact]
    public void GetByIds_WithValidIds_ReturnsMatchingEntities()
    {
        // Arrange
        var data = new List<ReportProfile>
        {
            new ReportProfile { ReportProfileID = 1, ReportProfileName = "Profile 1" },
            new ReportProfile { ReportProfileID = 2, ReportProfileName = "Profile 2" },
            new ReportProfile { ReportProfileID = 3, ReportProfileName = "Profile 3" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act
        var result = _service.GetByIds(new[] { 1, 3 });

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, r => r.ReportProfileID == 1);
        Assert.Contains(result, r => r.ReportProfileID == 3);
    }

    [Fact]
    public void GetByIds_WithEmptyArray_ReturnsEmptyList()
    {
        // Arrange
        var data = new List<ReportProfile>().AsQueryable();
        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act
        var result = _service.GetByIds(Array.Empty<int>());

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void GetByIds_WithNonExistentIds_ReturnsEmptyList()
    {
        // Arrange
        var data = new List<ReportProfile>
        {
            new ReportProfile { ReportProfileID = 1, ReportProfileName = "Profile 1" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act
        var result = _service.GetByIds(new[] { 999, 888 });

        // Assert
        Assert.Empty(result);
    }

    #endregion

    #region Update Tests

    [Fact]
    public void Update_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((ReportProfile)null);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public void Update_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new ReportProfile { ReportProfileID = 2, ReportProfileName = "Test Profile" };
        var existingEntity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public void Update_ValidEntity_SavesChanges()
    {
        // Arrange
        var entity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Updated Profile" };
        var existingEntity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Original Profile" };
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Returns(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<ReportProfile>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act
        var result = _service.Update(1, entity);

        // Assert
        Assert.Equal(1, result);
        _mockDbContext.Verify(c => c.SaveChanges(), Times.Once);
    }

    [Fact]
    public void Update_WithConcurrencyException_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Updated Profile" };
        var existingEntity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Original Profile" };
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        mockSet.Setup(m => m.Any(It.IsAny<System.Linq.Expressions.Expression<Func<ReportProfile, bool>>>())).Returns(false);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Throws<DbUpdateConcurrencyException>();
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<ReportProfile>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((ReportProfile)null);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new ReportProfile { ReportProfileID = 2, ReportProfileName = "Test Profile" };
        var existingEntity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var entity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Updated Profile" };
        var existingEntity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Original Profile" };
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<ReportProfile>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act
        var result = await _service.UpdateAsync(1, entity);

        // Assert
        Assert.Equal(1, result);
        _mockDbContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdatedAsync(entity), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithConcurrencyException_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Updated Profile" };
        var existingEntity = new ReportProfile { ReportProfileID = 1, ReportProfileName = "Original Profile" };
        var mockSet = new Mock<DbSet<ReportProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        mockSet.Setup(m => m.Any(It.IsAny<System.Linq.Expressions.Expression<Func<ReportProfile, bool>>>())).Returns(false);
        _mockDbContext.Setup(c => c.ReportProfile).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new DbUpdateConcurrencyException());
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<ReportProfile>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Not Found", exception.Message);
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