using AuditNow.Core.Data;
using AuditNow.Core.Events;
using AuditNow.Core.Models;
using AuditNow.Data;
using AuditNow.Services.Risks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace AuditNow.Services.Tests.Risks;

public class RiskServiceTests
{
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly Mock<AuditNowDbContext> _mockDbContext;
    private readonly RiskService _service;

    public RiskServiceTests()
    {
        _mockEventPublisher = new Mock<IEventPublisher>();
        
        var options = new DbContextOptionsBuilder<AuditNowDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _mockDbContext = new Mock<AuditNowDbContext>(options);
        
        _service = new RiskService(_mockEventPublisher.Object, _mockDbContext.Object);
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
        var entity = new Risk { RiskID = 1, RiskName = "Test Risk" };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((Risk)null);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task Delete_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new Risk { RiskID = 1, RiskName = "Test Risk" };
        var existingEntity = new Risk { RiskID = 2, RiskName = "Existing Risk", Active = true };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("ID mismatch", exception.Message);
    }

    [Fact]
    public async Task Delete_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new Risk { RiskID = 1, RiskName = "Test Risk", Active = true };
        var existingEntity = new Risk { RiskID = 1, RiskName = "Test Risk", Active = true };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);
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
        var entity = new Risk { RiskID = 1, RiskName = "Test Risk" };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((Risk)null);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new Risk { RiskID = 1, RiskName = "Test Risk" };
        var existingEntity = new Risk { RiskID = 2, RiskName = "Existing Risk", Active = true };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("ID mismatch", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new Risk { RiskID = 1, RiskName = "Test Risk", Active = true };
        var existingEntity = new Risk { RiskID = 1, RiskName = "Test Risk", Active = true };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);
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
        var expectedEntity = new Risk { RiskID = 1, RiskName = "Test Risk" };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(expectedEntity);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act
        var result = _service.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.RiskID, result.RiskID);
        Assert.Equal(expectedEntity.RiskName, result.RiskName);
    }

    [Fact]
    public void GetById_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((Risk)null);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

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
        var expectedEntity = new Risk { RiskID = 1, RiskName = "Test Risk" };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(expectedEntity);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.RiskID, result.RiskID);
        Assert.Equal(expectedEntity.RiskName, result.RiskName);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((Risk)null);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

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
        var entity1 = new Risk { RiskID = 1, RiskName = "Risk 1" };
        var entity2 = new Risk { RiskID = 2, RiskName = "Risk 2" };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.Find(1)).Returns(entity1);
        mockSet.Setup(m => m.Find(2)).Returns(entity2);
        mockSet.Setup(m => m.Find(3)).Returns((Risk)null);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act
        var result = _service.GetByIds(new[] { 1, 2, 3 });

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, r => r.RiskID == 1);
        Assert.Contains(result, r => r.RiskID == 2);
    }

    #endregion

    #region GetAll Tests

    [Fact]
    public void GetAll_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<Risk>
        {
            new Risk { RiskID = 1, RiskName = "Risk 1" },
            new Risk { RiskID = 2, RiskName = "Risk 2" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetAll_Paged_WithShowInActiveFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<Risk>
        {
            new Risk { RiskID = 1, RiskName = "Risk 1", Active = true },
            new Risk { RiskID = 2, RiskName = "Risk 2", Active = false },
            new Risk { RiskID = 3, RiskName = "Risk 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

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
        var data = new List<Risk>
        {
            new Risk { RiskID = 1, RiskName = "Risk 1", Active = true },
            new Risk { RiskID = 2, RiskName = "Risk 2", Active = false },
            new Risk { RiskID = 3, RiskName = "Risk 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(0, 10, showInActive: true);

        // Assert
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void GetAll_Paged_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var data = new List<Risk>
        {
            new Risk { RiskID = 1, RiskName = "Risk 1", Active = true },
            new Risk { RiskID = 2, RiskName = "Risk 2", Active = true },
            new Risk { RiskID = 3, RiskName = "Risk 3", Active = true },
            new Risk { RiskID = 4, RiskName = "Risk 4", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(1, 2, showInActive: false);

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
        var data = new List<Risk>
        {
            new Risk { RiskID = 1, RiskName = "Risk 1" },
            new Risk { RiskID = 2, RiskName = "Risk 2" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithShowInActiveFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<Risk>
        {
            new Risk { RiskID = 1, RiskName = "Risk 1", Active = true },
            new Risk { RiskID = 2, RiskName = "Risk 2", Active = false },
            new Risk { RiskID = 3, RiskName = "Risk 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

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
        var data = new List<Risk>
        {
            new Risk { RiskID = 1, RiskName = "Risk 1", Active = true },
            new Risk { RiskID = 2, RiskName = "Risk 2", Active = false },
            new Risk { RiskID = 3, RiskName = "Risk 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act
        var result = await _service.GetPagedAsync(0, 10, showInActive: true);

        // Assert
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var data = new List<Risk>
        {
            new Risk { RiskID = 1, RiskName = "Risk 1", Active = true },
            new Risk { RiskID = 2, RiskName = "Risk 2", Active = true },
            new Risk { RiskID = 3, RiskName = "Risk 3", Active = true },
            new Risk { RiskID = 4, RiskName = "Risk 4", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act
        var result = await _service.GetPagedAsync(1, 2, showInActive: false);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(4, result.TotalCount);
        Assert.Equal(1, result.PageIndex);
    }

    #endregion

    #region Insert Tests

    [Fact]
    public async Task Insert_ValidEntity_ReturnsNewId()
    {
        // Arrange
        var entity = new Risk 
        { 
            RiskName = "New Risk", 
            Description = "Description",
            RiskPriorityTypeID = 1,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            Active = true
        };

        var mockDatabase = new Mock<DatabaseFacade>(_mockDbContext.Object);
        var outputParam = new SqlParameter("@RiskID", SqlDbType.Int) 
        { 
            Direction = ParameterDirection.Output,
            Value = 5
        };

        mockDatabase.Setup(d => d.ExecuteSqlRaw(
            It.IsAny<string>(), 
            It.IsAny<SqlParameter[]>()))
            .Callback<string, object[]>((sql, parameters) =>
            {
                var riskIdParam = parameters.FirstOrDefault(p => ((SqlParameter)p).ParameterName == "@RiskID") as SqlParameter;
                if(riskIdParam != null)
                    riskIdParam.Value = 5;
            })
            .Returns(1);

        _mockDbContext.Setup(c => c.Database).Returns(mockDatabase.Object);

        // Act
        var result = await _service.Insert(entity);

        // Assert
        Assert.Equal(5, result);
        _mockEventPublisher.Verify(e => e.EntityInserted(entity), Times.Once);
    }

    [Fact]
    public async Task Insert_WhenExecutionFails_ReturnsNegativeOne()
    {
        // Arrange
        var entity = new Risk 
        { 
            RiskName = "New Risk",
            Description = "Description",
            RiskPriorityTypeID = 1,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            Active = true
        };

        var mockDatabase = new Mock<DatabaseFacade>(_mockDbContext.Object);
        mockDatabase.Setup(d => d.ExecuteSqlRaw(
            It.IsAny<string>(), 
            It.IsAny<SqlParameter[]>()))
            .Returns(0);

        _mockDbContext.Setup(c => c.Database).Returns(mockDatabase.Object);

        // Act
        var result = await _service.Insert(entity);

        // Assert
        Assert.Equal(-1, result);
        _mockEventPublisher.Verify(e => e.EntityInserted(It.IsAny<Risk>()), Times.Never);
    }

    #endregion

    #region InsertAsync Tests

    [Fact]
    public async Task InsertAsync_ValidEntity_ReturnsNewId()
    {
        // Arrange
        var entity = new Risk 
        { 
            RiskName = "New Risk",
            Description = "Description",
            RiskPriorityTypeID = 1,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            Active = true
        };

        var mockDatabase = new Mock<DatabaseFacade>(_mockDbContext.Object);
        mockDatabase.Setup(d => d.ExecuteSqlRawAsync(
            It.IsAny<string>(), 
            It.IsAny<SqlParameter[]>(),
            It.IsAny<CancellationToken>()))
            .Callback<string, IEnumerable<object>, CancellationToken>((sql, parameters, token) =>
            {
                var riskIdParam = parameters.FirstOrDefault(p => ((SqlParameter)p).ParameterName == "@RiskID") as SqlParameter;
                if(riskIdParam != null)
                    riskIdParam.Value = 5;
            })
            .ReturnsAsync(1);

        _mockDbContext.Setup(c => c.Database).Returns(mockDatabase.Object);

        // Act
        var result = await _service.InsertAsync(entity);

        // Assert
        Assert.Equal(5, result);
        _mockEventPublisher.Verify(e => e.EntityInserted(entity), Times.Once);
    }

    [Fact]
    public async Task InsertAsync_WhenExecutionFails_ReturnsNegativeOne()
    {
        // Arrange
        var entity = new Risk 
        { 
            RiskName = "New Risk",
            Description = "Description",
            RiskPriorityTypeID = 1,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            Active = true
        };

        var mockDatabase = new Mock<DatabaseFacade>(_mockDbContext.Object);
        mockDatabase.Setup(d => d.ExecuteSqlRawAsync(
            It.IsAny<string>(), 
            It.IsAny<SqlParameter[]>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        _mockDbContext.Setup(c => c.Database).Returns(mockDatabase.Object);

        // Act
        var result = await _service.InsertAsync(entity);

        // Assert
        Assert.Equal(-1, result);
        _mockEventPublisher.Verify(e => e.EntityInserted(It.IsAny<Risk>()), Times.Never);
    }

    #endregion

    #region Update Tests

    [Fact]
    public void Update_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new Risk { RiskID = 1, RiskName = "Test Risk" };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((Risk)null);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public void Update_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new Risk { RiskID = 2, RiskName = "Test Risk" };
        var existingEntity = new Risk { RiskID = 1, RiskName = "Test Risk" };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public void Update_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var entity = new Risk { RiskID = 1, RiskName = "Updated Risk" };
        var existingEntity = new Risk { RiskID = 1, RiskName = "Original Risk" };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Returns(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Risk>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act
        var result = _service.Update(1, entity);

        // Assert
        Assert.Equal(1, result);
        _mockDbContext.Verify(c => c.SaveChanges(), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdated(entity), Times.Once);
    }

    [Fact]
    public void Update_WithConcurrencyException_AndEntityDoesNotExist_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new Risk { RiskID = 1, RiskName = "Test Risk" };
        var existingEntity = new Risk { RiskID = 1, RiskName = "Test Risk" };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        mockSet.Setup(m => m.Any(It.IsAny<System.Linq.Expressions.Expression<Func<Risk, bool>>>())).Returns(false);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Throws<DbUpdateConcurrencyException>();
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Risk>>(null);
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
        var entity = new Risk { RiskID = 1, RiskName = "Test Risk" };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((Risk)null);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new Risk { RiskID = 2, RiskName = "Test Risk" };
        var existingEntity = new Risk { RiskID = 1, RiskName = "Test Risk" };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var entity = new Risk { RiskID = 1, RiskName = "Updated Risk" };
        var existingEntity = new Risk { RiskID = 1, RiskName = "Original Risk" };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Risk>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act
        var result = await _service.UpdateAsync(1, entity);

        // Assert
        Assert.Equal(1, result);
        _mockDbContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdated(entity), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithConcurrencyException_AndEntityDoesNotExist_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new Risk { RiskID = 1, RiskName = "Test Risk" };
        var existingEntity = new Risk { RiskID = 1, RiskName = "Test Risk" };
        var mockSet = new Mock<DbSet<Risk>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        mockSet.Setup(m => m.Any(It.IsAny<System.Linq.Expressions.Expression<Func<Risk, bool>>>())).Returns(false);
        _mockDbContext.Setup(c => c.Risk).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new DbUpdateConcurrencyException());
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Risk>>(null);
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