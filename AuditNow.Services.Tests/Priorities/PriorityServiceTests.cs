using AuditNow.Core.Data;
using AuditNow.Core.Events;
using AuditNow.Core.Models;
using AuditNow.Data;
using AuditNow.Services.Priorities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Query;

using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace AuditNow.Services.Tests.Priorities;

public class PriorityServiceTests
{
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly Mock<AuditNowDbContext> _mockDbContext;
    private readonly PriorityService _service;

    public PriorityServiceTests()
    {
        _mockEventPublisher = new Mock<IEventPublisher>();
        
        var options = new DbContextOptionsBuilder<AuditNowDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _mockDbContext = new Mock<AuditNowDbContext>(options);
        
        _service = new PriorityService(_mockEventPublisher.Object, _mockDbContext.Object);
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
        var entity = new Priority { PriorityID = 1, PriorityName = "Test Priority" };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((Priority)null);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task Delete_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new Priority { PriorityID = 1, PriorityName = "Test Priority" };
        var existingEntity = new Priority { PriorityID = 2, PriorityName = "Test Priority" };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task Delete_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new Priority { PriorityID = 1, PriorityName = "Test Priority", Active = true };
        var existingEntity = new Priority { PriorityID = 1, PriorityName = "Test Priority", Active = true };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);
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
        var entity = new Priority { PriorityID = 1, PriorityName = "Test Priority" };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((Priority)null);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new Priority { PriorityID = 1, PriorityName = "Test Priority" };
        var existingEntity = new Priority { PriorityID = 2, PriorityName = "Test Priority" };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new Priority { PriorityID = 1, PriorityName = "Test Priority", Active = true };
        var existingEntity = new Priority { PriorityID = 1, PriorityName = "Test Priority", Active = true };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);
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
    public void GetById_WithValidId_ReturnsEntity()
    {
        // Arrange
        var expectedEntity = new Priority { PriorityID = 1, PriorityName = "Test Priority" };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(expectedEntity);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act
        var result = _service.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.PriorityID, result.PriorityID);
        Assert.Equal(expectedEntity.PriorityName, result.PriorityName);
    }

    [Fact]
    public void GetById_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((Priority)null);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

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
        var expectedEntity = new Priority { PriorityID = 1, PriorityName = "Test Priority" };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(expectedEntity);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.PriorityID, result.PriorityID);
        Assert.Equal(expectedEntity.PriorityName, result.PriorityName);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((Priority)null);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetByIdAsync(999));
        Assert.Contains("not found", exception.Message);
    }

    #endregion

    #region GetByIds Tests

    [Fact]
    public void GetByIds_WithNullIds_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _service.GetByIds(null));
    }

    [Fact]
    public void GetByIds_WithValidIds_ReturnsMatchingEntities()
    {
        // Arrange
        var entity1 = new Priority { PriorityID = 1, PriorityName = "Priority 1" };
        var entity2 = new Priority { PriorityID = 2, PriorityName = "Priority 2" };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.Find(1)).Returns(entity1);
        mockSet.Setup(m => m.Find(2)).Returns(entity2);
        mockSet.Setup(m => m.Find(3)).Returns((Priority)null);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act
        var result = _service.GetByIds(new[] { 1, 2, 3 });

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, p => p.PriorityID == 1);
        Assert.Contains(result, p => p.PriorityID == 2);
    }

    [Fact]
    public void GetByIds_WithEmptyIds_ReturnsEmptyList()
    {
        // Arrange
        var mockSet = new Mock<DbSet<Priority>>();
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act
        var result = _service.GetByIds(Array.Empty<int>());

        // Assert
        Assert.Empty(result);
    }

    #endregion

    #region GetAll Tests

    [Fact]
    public void GetAll_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<Priority>
        {
            new Priority { PriorityID = 1, PriorityName = "Priority 1" },
            new Priority { PriorityID = 2, PriorityName = "Priority 2" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetAll_Paged_WithShowInActiveFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<Priority>
        {
            new Priority { PriorityID = 1, PriorityName = "Priority 1", Active = true },
            new Priority { PriorityID = 2, PriorityName = "Priority 2", Active = false },
            new Priority { PriorityID = 3, PriorityName = "Priority 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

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
        var data = new List<Priority>
        {
            new Priority { PriorityID = 1, PriorityName = "Priority 1", Active = true },
            new Priority { PriorityID = 2, PriorityName = "Priority 2", Active = false },
            new Priority { PriorityID = 3, PriorityName = "Priority 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(0, 10, showInActive: true);

        // Assert
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void GetAll_Paged_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var data = new List<Priority>
        {
            new Priority { PriorityID = 1, PriorityName = "Priority 1", Active = true },
            new Priority { PriorityID = 2, PriorityName = "Priority 2", Active = true },
            new Priority { PriorityID = 3, PriorityName = "Priority 3", Active = true },
            new Priority { PriorityID = 4, PriorityName = "Priority 4", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(1, 2, showInActive: true);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(4, result.TotalCount);
        Assert.Equal(1, result.PageIndex);
    }

    #endregion

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<Priority>
        {
            new Priority { PriorityID = 1, PriorityName = "Priority 1" },
            new Priority { PriorityID = 2, PriorityName = "Priority 2" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithShowInActiveFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<Priority>
        {
            new Priority { PriorityID = 1, PriorityName = "Priority 1", Active = true },
            new Priority { PriorityID = 2, PriorityName = "Priority 2", Active = false },
            new Priority { PriorityID = 3, PriorityName = "Priority 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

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
        var data = new List<Priority>
        {
            new Priority { PriorityID = 1, PriorityName = "Priority 1", Active = true },
            new Priority { PriorityID = 2, PriorityName = "Priority 2", Active = false },
            new Priority { PriorityID = 3, PriorityName = "Priority 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act
        var result = await _service.GetPagedAsync(0, 10, showInActive: true);

        // Assert
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var data = new List<Priority>
        {
            new Priority { PriorityID = 1, PriorityName = "Priority 1", Active = true },
            new Priority { PriorityID = 2, PriorityName = "Priority 2", Active = true },
            new Priority { PriorityID = 3, PriorityName = "Priority 3", Active = true },
            new Priority { PriorityID = 4, PriorityName = "Priority 4", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act
        var result = await _service.GetPagedAsync(1, 2, showInActive: true);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(4, result.TotalCount);
        Assert.Equal(1, result.PageIndex);
    }

    #endregion

    #region Insert Tests

    [Fact]
    public async Task Insert_WithDuplicateName_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new Priority { PriorityName = "Existing Priority" };
        var data = new List<Priority>
        {
            new Priority { PriorityID = 1, PriorityName = "Existing Priority" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.Insert(entity));
        Assert.Contains("already exists", exception.Message);
    }

    [Fact]
    public async Task Insert_ValidEntity_ReturnsNewId()
    {
        // Arrange
        var entity = new Priority 
        { 
            PriorityName = "New Priority",
            Description = "Test Description",
            TimeToEscalate = 100,
            RiskPriorityTypeID = 1,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            Active = true
        };
        var data = new List<Priority>().AsQueryable();
        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);
        
        var mockDatabase = new Mock<DatabaseFacade>(_mockDbContext.Object);
        mockDatabase.Setup(d => d.ExecuteSqlRaw(It.IsAny<string>(), It.IsAny<SqlParameter[]>()))
            .Returns(1)
            .Callback<string, object[]>((sql, parameters) =>
            {
                var outputParam = parameters.FirstOrDefault(p => p is SqlParameter sp && sp.ParameterName == "@PriorityID") as SqlParameter;
                if (outputParam != null)
                    outputParam.Value = 1;
            });
        _mockDbContext.Setup(c => c.Database).Returns(mockDatabase.Object);

        // Act
        var result = await _service.Insert(entity);

        // Assert
        Assert.Equal(1, result);
        _mockEventPublisher.Verify(e => e.EntityInserted(entity), Times.Once);
    }

    [Fact]
    public async Task Insert_WithNullPriorityName_DoesNotCheckForDuplicate()
    {
        // Arrange
        var entity = new Priority 
        { 
            PriorityName = null,
            Description = "Test Description",
            TimeToEscalate = 100,
            RiskPriorityTypeID = 1,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            Active = true
        };
        var data = new List<Priority>().AsQueryable();
        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);
        
        var mockDatabase = new Mock<DatabaseFacade>(_mockDbContext.Object);
        mockDatabase.Setup(d => d.ExecuteSqlRaw(It.IsAny<string>(), It.IsAny<SqlParameter[]>()))
            .Returns(1)
            .Callback<string, object[]>((sql, parameters) =>
            {
                var outputParam = parameters.FirstOrDefault(p => p is SqlParameter sp && sp.ParameterName == "@PriorityID") as SqlParameter;
                if (outputParam != null)
                    outputParam.Value = 1;
            });
        _mockDbContext.Setup(c => c.Database).Returns(mockDatabase.Object);

        // Act
        var result = await _service.Insert(entity);

        // Assert
        Assert.Equal(1, result);
    }

    #endregion

    #region InsertAsync Tests

    [Fact]
    public async Task InsertAsync_WithDuplicateName_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new Priority { PriorityName = "Existing Priority" };
        var data = new List<Priority>
        {
            new Priority { PriorityID = 1, PriorityName = "Existing Priority" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.InsertAsync(entity));
        Assert.Contains("already exists", exception.Message);
    }

    [Fact]
    public async Task InsertAsync_ValidEntity_ReturnsNewId()
    {
        // Arrange
        var entity = new Priority 
        { 
            PriorityName = "New Priority",
            Description = "Test Description",
            TimeToEscalate = 100,
            RiskPriorityTypeID = 1,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            Active = true
        };
        var data = new List<Priority>().AsQueryable();
        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);
        
        var mockDatabase = new Mock<DatabaseFacade>(_mockDbContext.Object);
        mockDatabase.Setup(d => d.ExecuteSqlRawAsync(It.IsAny<string>(), It.IsAny<SqlParameter[]>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(1)
            .Callback<string, IEnumerable<object>, CancellationToken>((sql, parameters, token) =>
            {
                var outputParam = parameters.FirstOrDefault(p => p is SqlParameter sp && sp.ParameterName == "@PriorityID") as SqlParameter;
                if (outputParam != null)
                    outputParam.Value = 1;
            });
        _mockDbContext.Setup(c => c.Database).Returns(mockDatabase.Object);

        // Act
        var result = await _service.InsertAsync(entity);

        // Assert
        Assert.Equal(1, result);
        _mockEventPublisher.Verify(e => e.EntityInserted(entity), Times.Once);
    }

    #endregion

    #region Update Tests

    [Fact]
    public void Update_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new Priority { PriorityID = 1, PriorityName = "Test Priority" };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((Priority)null);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public void Update_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new Priority { PriorityID = 2, PriorityName = "Test Priority" };
        var existingEntity = new Priority { PriorityID = 1, PriorityName = "Test Priority" };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public void Update_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var entity = new Priority { PriorityID = 1, PriorityName = "Updated Priority" };
        var existingEntity = new Priority { PriorityID = 1, PriorityName = "Original Priority" };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Returns(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Priority>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act
        var result = _service.Update(1, entity);

        // Assert
        Assert.Equal(1, result);
        _mockDbContext.Verify(c => c.SaveChanges(), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdated(entity), Times.Once);
    }

    [Fact]
    public void Update_WithConcurrencyException_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new Priority { PriorityID = 1, PriorityName = "Updated Priority" };
        var existingEntity = new Priority { PriorityID = 1, PriorityName = "Original Priority" };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        mockSet.Setup(m => m.Any(It.IsAny<System.Linq.Expressions.Expression<Func<Priority, bool>>>())).Returns(false);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Throws(new DbUpdateConcurrencyException());
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Priority>>(null);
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
        var entity = new Priority { PriorityID = 1, PriorityName = "Test Priority" };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((Priority)null);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new Priority { PriorityID = 2, PriorityName = "Test Priority" };
        var existingEntity = new Priority { PriorityID = 1, PriorityName = "Test Priority" };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var entity = new Priority { PriorityID = 1, PriorityName = "Updated Priority" };
        var existingEntity = new Priority { PriorityID = 1, PriorityName = "Original Priority" };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Priority>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act
        var result = await _service.UpdateAsync(1, entity);

        // Assert
        Assert.Equal(1, result);
        _mockDbContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdated(entity), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithConcurrencyException_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new Priority { PriorityID = 1, PriorityName = "Updated Priority" };
        var existingEntity = new Priority { PriorityID = 1, PriorityName = "Original Priority" };
        var mockSet = new Mock<DbSet<Priority>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        mockSet.Setup(m => m.Any(It.IsAny<System.Linq.Expressions.Expression<Func<Priority, bool>>>())).Returns(false);
        _mockDbContext.Setup(c => c.Priority).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new DbUpdateConcurrencyException());
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Priority>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
    }

    #endregion

    #region Helper Methods

    private Mock<DbSet<T>> CreateMockDbSet<T>(IQueryable<T> data) where T : class
    {
        var mockSet = new Mock<DbSet<T>>();
        mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<T>(data.Provider));
        mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
        mockSet.As<IAsyncEnumerable<T>>().Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
            .Returns(new TestAsyncEnumerator<T>(data.GetEnumerator()));
        return mockSet;
    }

    #endregion
}

#region Test Helpers for Async Queries

internal class TestAsyncQueryProvider<TEntity> : IAsyncQueryProvider
{
    private readonly IQueryProvider _inner;

    internal TestAsyncQueryProvider(IQueryProvider inner)
    {
        _inner = inner;
    }

    public IQueryable CreateQuery(System.Linq.Expressions.Expression expression)
    {
        return new TestAsyncEnumerable<TEntity>(expression);
    }

    public IQueryable<TElement> CreateQuery<TElement>(System.Linq.Expressions.Expression expression)
    {
        return new TestAsyncEnumerable<TElement>(expression);
    }

    public object Execute(System.Linq.Expressions.Expression expression)
    {
        return _inner.Execute(expression);
    }

    public TResult Execute<TResult>(System.Linq.Expressions.Expression expression)
    {
        return _inner.Execute<TResult>(expression);
    }

    public TResult ExecuteAsync<TResult>(System.Linq.Expressions.Expression expression, CancellationToken cancellationToken = default)
    {
        var resultType = typeof(TResult).GetGenericArguments()[0];
        var executionResult = typeof(IQueryProvider)
            .GetMethod(
                name: nameof(IQueryProvider.Execute),
                genericParameterCount: 1,
                types: new[] { typeof(System.Linq.Expressions.Expression) })
            .MakeGenericMethod(resultType)
            .Invoke(this, new[] { expression });

        return (TResult)typeof(Task).GetMethod(nameof(Task.FromResult))
            ?.MakeGenericMethod(resultType)
            .Invoke(null, new[] { executionResult });
    }
}

internal class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
{
    public TestAsyncEnumerable(IEnumerable<T> enumerable)
        : base(enumerable)
    { }

    public TestAsyncEnumerable(System.Linq.Expressions.Expression expression)
        : base(expression)
    { }

    public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
    {
        return new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());
    }

    IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<T>(this);
}

internal class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
{
    private readonly IEnumerator<T> _inner;

    public TestAsyncEnumerator(IEnumerator<T> inner)
    {
        _inner = inner;
    }

    public T Current => _inner.Current;

    public ValueTask<bool> MoveNextAsync()
    {
        return ValueTask.FromResult(_inner.MoveNext());
    }

    public ValueTask DisposeAsync()
    {
        _inner.Dispose();
        return ValueTask.CompletedTask;
    }
}

#endregion