using AuditNow.Core.Data;
using AuditNow.Core.Events;
using AuditNow.Core.Models;
using AuditNow.Data;
using AuditNow.Services.Security;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AuditNow.Services.Tests.Security;

public class UserProfileServiceTests
{
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly Mock<AuditNowDbContext> _mockDbContext;
    private readonly UserProfileService _service;

    public UserProfileServiceTests()
    {
        _mockEventPublisher = new Mock<IEventPublisher>();
        
        var options = new DbContextOptionsBuilder<AuditNowDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _mockDbContext = new Mock<AuditNowDbContext>(options);
        
        _service = new UserProfileService(_mockEventPublisher.Object, _mockDbContext.Object);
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
        var entity = new UserProfile { UserProfileID = 1, UserProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<UserProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((UserProfile)null);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task Delete_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new UserProfile { UserProfileID = 1, UserProfileName = "Test Profile" };
        var existingEntity = new UserProfile { UserProfileID = 2, UserProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<UserProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task Delete_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new UserProfile { UserProfileID = 1, UserProfileName = "Test Profile", Active = true };
        var existingEntity = new UserProfile { UserProfileID = 1, UserProfileName = "Test Profile", Active = true };
        var mockSet = new Mock<DbSet<UserProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);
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
        var entity = new UserProfile { UserProfileID = 1, UserProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<UserProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((UserProfile)null);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new UserProfile { UserProfileID = 1, UserProfileName = "Test Profile" };
        var existingEntity = new UserProfile { UserProfileID = 2, UserProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<UserProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new UserProfile { UserProfileID = 1, UserProfileName = "Test Profile", Active = true };
        var existingEntity = new UserProfile { UserProfileID = 1, UserProfileName = "Test Profile", Active = true };
        var mockSet = new Mock<DbSet<UserProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

        // Act
        await _service.DeleteAsync(entity);

        // Assert
        Assert.False(existingEntity.Active);
        _mockDbContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityDeletedAsync(entity), Times.Once);
    }

    #endregion

    #region GetAll Tests

    [Fact]
    public void GetAll_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<UserProfile>
        {
            new UserProfile { UserProfileID = 1, UserProfileName = "Profile 1" },
            new UserProfile { UserProfileID = 2, UserProfileName = "Profile 2" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetAll_Paged_WithShowHiddenFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<UserProfile>
        {
            new UserProfile { UserProfileID = 1, UserProfileName = "Profile 1", Active = true },
            new UserProfile { UserProfileID = 2, UserProfileName = "Profile 2", Active = false },
            new UserProfile { UserProfileID = 3, UserProfileName = "Profile 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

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
        var data = new List<UserProfile>
        {
            new UserProfile { UserProfileID = 1, UserProfileName = "Profile 1", Active = true },
            new UserProfile { UserProfileID = 2, UserProfileName = "Profile 2", Active = false }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(0, 10, showHidden: true);

        // Assert
        Assert.Equal(2, result.Count);
    }

    #endregion

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<UserProfile>
        {
            new UserProfile { UserProfileID = 1, UserProfileName = "Profile 1" },
            new UserProfile { UserProfileID = 2, UserProfileName = "Profile 2" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithShowHiddenFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<UserProfile>
        {
            new UserProfile { UserProfileID = 1, UserProfileName = "Profile 1", Active = true },
            new UserProfile { UserProfileID = 2, UserProfileName = "Profile 2", Active = false },
            new UserProfile { UserProfileID = 3, UserProfileName = "Profile 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

        // Act
        var result = await _service.GetPagedAsync(0, 10, showHidden: false);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.True(item.Active));
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithShowHiddenTrue_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<UserProfile>
        {
            new UserProfile { UserProfileID = 1, UserProfileName = "Profile 1", Active = true },
            new UserProfile { UserProfileID = 2, UserProfileName = "Profile 2", Active = false }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

        // Act
        var result = await _service.GetPagedAsync(0, 10, showHidden: true);

        // Assert
        Assert.Equal(2, result.Count);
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
    public void GetById_WithValidId_ReturnsEntity()
    {
        // Arrange
        var expectedEntity = new UserProfile { UserProfileID = 1, UserProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<UserProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(expectedEntity);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

        // Act
        var result = _service.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.UserProfileID, result.UserProfileID);
        Assert.Equal(expectedEntity.UserProfileName, result.UserProfileName);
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
    public async Task GetByIdAsync_WithValidId_ReturnsEntity()
    {
        // Arrange
        var expectedEntity = new UserProfile { UserProfileID = 1, UserProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<UserProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(expectedEntity);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.UserProfileID, result.UserProfileID);
        Assert.Equal(expectedEntity.UserProfileName, result.UserProfileName);
    }

    #endregion

    #region GetByIds Tests

    [Fact]
    public void GetByIds_WithNullArray_ReturnsEmptyList()
    {
        // Act
        var result = _service.GetByIds(null);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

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
    public void GetByIds_WithValidIds_ReturnsMatchingEntities()
    {
        // Arrange
        var data = new List<UserProfile>
        {
            new UserProfile { UserProfileID = 1, UserProfileName = "Profile 1" },
            new UserProfile { UserProfileID = 2, UserProfileName = "Profile 2" },
            new UserProfile { UserProfileID = 3, UserProfileName = "Profile 3" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

        // Act
        var result = _service.GetByIds(new[] { 1, 3 });

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, r => r.UserProfileID == 1);
        Assert.Contains(result, r => r.UserProfileID == 3);
    }

    #endregion

    #region Update Tests

    [Fact]
    public void Update_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new UserProfile { UserProfileID = 1, UserProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<UserProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((UserProfile)null);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public void Update_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new UserProfile { UserProfileID = 2, UserProfileName = "Test Profile" };
        var existingEntity = new UserProfile { UserProfileID = 1, UserProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<UserProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public void Update_ValidEntity_SavesChanges()
    {
        // Arrange
        var entity = new UserProfile { UserProfileID = 1, UserProfileName = "Updated Profile" };
        var existingEntity = new UserProfile { UserProfileID = 1, UserProfileName = "Original Profile" };
        var mockSet = new Mock<DbSet<UserProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Returns(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<UserProfile>>(null);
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
        var entity = new UserProfile { UserProfileID = 1, UserProfileName = "Updated Profile" };
        var existingEntity = new UserProfile { UserProfileID = 1, UserProfileName = "Original Profile" };
        var mockSet = new Mock<DbSet<UserProfile>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        mockSet.Setup(m => m.Any(It.IsAny<System.Linq.Expressions.Expression<Func<UserProfile, bool>>>())).Returns(false);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Throws<DbUpdateConcurrencyException>();
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<UserProfile>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new UserProfile { UserProfileID = 1, UserProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<UserProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((UserProfile)null);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new UserProfile { UserProfileID = 2, UserProfileName = "Test Profile" };
        var existingEntity = new UserProfile { UserProfileID = 1, UserProfileName = "Test Profile" };
        var mockSet = new Mock<DbSet<UserProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_ValidEntity_SavesChanges()
    {
        // Arrange
        var entity = new UserProfile { UserProfileID = 1, UserProfileName = "Updated Profile" };
        var existingEntity = new UserProfile { UserProfileID = 1, UserProfileName = "Original Profile" };
        var mockSet = new Mock<DbSet<UserProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<UserProfile>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act
        var result = await _service.UpdateAsync(1, entity);

        // Assert
        Assert.Equal(1, result);
        _mockDbContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithConcurrencyException_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new UserProfile { UserProfileID = 1, UserProfileName = "Updated Profile" };
        var existingEntity = new UserProfile { UserProfileID = 1, UserProfileName = "Original Profile" };
        var mockSet = new Mock<DbSet<UserProfile>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        mockSet.Setup(m => m.Any(It.IsAny<System.Linq.Expressions.Expression<Func<UserProfile, bool>>>())).Returns(false);
        _mockDbContext.Setup(c => c.UserProfile).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).Throws<DbUpdateConcurrencyException>();
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<UserProfile>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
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