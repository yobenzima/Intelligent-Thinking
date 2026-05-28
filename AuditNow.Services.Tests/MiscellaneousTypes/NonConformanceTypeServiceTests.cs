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

public class NonConformanceTypeServiceTests
{
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly Mock<AuditNowDbContext> _mockDbContext;
    private readonly NonConformanceTypeService _service;

    public NonConformanceTypeServiceTests()
    {
        _mockEventPublisher = new Mock<IEventPublisher>();
        
        var options = new DbContextOptionsBuilder<AuditNowDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _mockDbContext = new Mock<AuditNowDbContext>(options);
        
        _service = new NonConformanceTypeService(_mockEventPublisher.Object, _mockDbContext.Object);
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
        var entity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type" };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((NonConformanceType)null);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task Delete_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type" };
        var existingEntity = new NonConformanceType { NonConformanceTypeID = 2, NonConformanceTypeName = "Test Type" };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task Delete_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type", Active = true };
        var existingEntity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type", Active = true };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);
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
        var entity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type" };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((NonConformanceType)null);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type" };
        var existingEntity = new NonConformanceType { NonConformanceTypeID = 2, NonConformanceTypeName = "Test Type" };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type", Active = true };
        var existingEntity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type", Active = true };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);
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
        var expectedEntity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type" };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(expectedEntity);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act
        var result = _service.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.NonConformanceTypeID, result.NonConformanceTypeID);
        Assert.Equal(expectedEntity.NonConformanceTypeName, result.NonConformanceTypeName);
    }

    [Fact]
    public void GetById_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((NonConformanceType)null);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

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
        var expectedEntity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type" };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(expectedEntity);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.NonConformanceTypeID, result.NonConformanceTypeID);
        Assert.Equal(expectedEntity.NonConformanceTypeName, result.NonConformanceTypeName);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((NonConformanceType)null);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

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
        var entity1 = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Type 1" };
        var entity2 = new NonConformanceType { NonConformanceTypeID = 2, NonConformanceTypeName = "Type 2" };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.Find(1)).Returns(entity1);
        mockSet.Setup(m => m.Find(2)).Returns(entity2);
        mockSet.Setup(m => m.Find(3)).Returns((NonConformanceType)null);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act
        var result = _service.GetByIds(new[] { 1, 2, 3 });

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, r => r.NonConformanceTypeID == 1);
        Assert.Contains(result, r => r.NonConformanceTypeID == 2);
    }

    [Fact]
    public void GetByIds_WithNoMatchingIds_ReturnsEmptyList()
    {
        // Arrange
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((NonConformanceType)null);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act
        var result = _service.GetByIds(new[] { 99, 100 });

        // Assert
        Assert.Empty(result);
    }

    #endregion

    #region GetAll Tests

    [Fact]
    public void GetAll_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<NonConformanceType>
        {
            new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Type 1" },
            new NonConformanceType { NonConformanceTypeID = 2, NonConformanceTypeName = "Type 2" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetAll_Paged_WithShowInActiveFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<NonConformanceType>
        {
            new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Type 1", Active = true },
            new NonConformanceType { NonConformanceTypeID = 2, NonConformanceTypeName = "Type 2", Active = false },
            new NonConformanceType { NonConformanceTypeID = 3, NonConformanceTypeName = "Type 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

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
        var data = new List<NonConformanceType>
        {
            new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Type 1", Active = true },
            new NonConformanceType { NonConformanceTypeID = 2, NonConformanceTypeName = "Type 2", Active = false },
            new NonConformanceType { NonConformanceTypeID = 3, NonConformanceTypeName = "Type 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(0, 10, showInActive: true);

        // Assert
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void GetAll_Paged_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var data = new List<NonConformanceType>
        {
            new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Type 1", Active = true },
            new NonConformanceType { NonConformanceTypeID = 2, NonConformanceTypeName = "Type 2", Active = true },
            new NonConformanceType { NonConformanceTypeID = 3, NonConformanceTypeName = "Type 3", Active = true },
            new NonConformanceType { NonConformanceTypeID = 4, NonConformanceTypeName = "Type 4", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(1, 2, showInActive: false);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(4, result.TotalCount);
        Assert.Equal(1, result.PageIndex);
        Assert.Equal(2, result.PageSize);
    }

    #endregion

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<NonConformanceType>
        {
            new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Type 1" },
            new NonConformanceType { NonConformanceTypeID = 2, NonConformanceTypeName = "Type 2" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithShowInActiveFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<NonConformanceType>
        {
            new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Type 1", Active = true },
            new NonConformanceType { NonConformanceTypeID = 2, NonConformanceTypeName = "Type 2", Active = false },
            new NonConformanceType { NonConformanceTypeID = 3, NonConformanceTypeName = "Type 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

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
        var data = new List<NonConformanceType>
        {
            new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Type 1", Active = true },
            new NonConformanceType { NonConformanceTypeID = 2, NonConformanceTypeName = "Type 2", Active = false },
            new NonConformanceType { NonConformanceTypeID = 3, NonConformanceTypeName = "Type 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act
        var result = await _service.GetPagedAsync(0, 10, showInActive: true);

        // Assert
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var data = new List<NonConformanceType>
        {
            new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Type 1", Active = true },
            new NonConformanceType { NonConformanceTypeID = 2, NonConformanceTypeName = "Type 2", Active = true },
            new NonConformanceType { NonConformanceTypeID = 3, NonConformanceTypeName = "Type 3", Active = true },
            new NonConformanceType { NonConformanceTypeID = 4, NonConformanceTypeName = "Type 4", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act
        var result = await _service.GetPagedAsync(1, 2, showInActive: false);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(4, result.TotalCount);
        Assert.Equal(1, result.PageIndex);
        Assert.Equal(2, result.PageSize);
    }

    #endregion

    #region Insert Tests

    [Fact]
    public async Task Insert_WithDuplicateName_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new NonConformanceType { NonConformanceTypeName = "Existing Type" };
        var data = new List<NonConformanceType>
        {
            new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Existing Type" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.Insert(entity));
        Assert.Contains("already exists", exception.Message);
    }

    [Fact]
    public async Task Insert_ValidEntity_ReturnsNewId()
    {
        // Arrange
        var entity = new NonConformanceType 
        { 
            NonConformanceTypeName = "New Type",
            Active = true,
            LastUpdated = DateTime.Now
        };
        var data = new List<NonConformanceType>().AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);
        
        var mockDatabase = new Mock<Microsoft.EntityFrameworkCore.Infrastructure.DatabaseFacade>(_mockDbContext.Object);
        mockDatabase.Setup(d => d.ExecuteSqlRaw(It.IsAny<string>(), It.IsAny<object[]>()))
            .Callback<string, object[]>((sql, parameters) =>
            {
                var outputParam = parameters.FirstOrDefault(p => p is Microsoft.Data.SqlClient.SqlParameter sp && sp.Direction == System.Data.ParameterDirection.Output) as Microsoft.Data.SqlClient.SqlParameter;
                if (outputParam != null)
                    outputParam.Value = 1;
            })
            .Returns(1);
        _mockDbContext.Setup(c => c.Database).Returns(mockDatabase.Object);

        // Act
        var result = await _service.Insert(entity);

        // Assert
        Assert.Equal(1, result);
        _mockEventPublisher.Verify(e => e.EntityInserted(entity), Times.Once);
    }

    [Fact]
    public async Task Insert_WhenExecutionFails_ReturnsNegativeOne()
    {
        // Arrange
        var entity = new NonConformanceType 
        { 
            NonConformanceTypeName = "New Type",
            Active = true,
            LastUpdated = DateTime.Now
        };
        var data = new List<NonConformanceType>().AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);
        
        var mockDatabase = new Mock<Microsoft.EntityFrameworkCore.Infrastructure.DatabaseFacade>(_mockDbContext.Object);
        mockDatabase.Setup(d => d.ExecuteSqlRaw(It.IsAny<string>(), It.IsAny<object[]>())).Returns(0);
        _mockDbContext.Setup(c => c.Database).Returns(mockDatabase.Object);

        // Act
        var result = await _service.Insert(entity);

        // Assert
        Assert.Equal(-1, result);
        _mockEventPublisher.Verify(e => e.EntityInserted(It.IsAny<NonConformanceType>()), Times.Never);
    }

    #endregion

    #region InsertAsync Tests

    [Fact]
    public async Task InsertAsync_WithDuplicateName_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new NonConformanceType { NonConformanceTypeName = "Existing Type" };
        var data = new List<NonConformanceType>
        {
            new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Existing Type" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.InsertAsync(entity));
        Assert.Contains("already exists", exception.Message);
    }

    [Fact]
    public async Task InsertAsync_ValidEntity_ReturnsNewId()
    {
        // Arrange
        var entity = new NonConformanceType 
        { 
            NonConformanceTypeName = "New Type",
            Active = true,
            LastUpdated = DateTime.Now
        };
        var data = new List<NonConformanceType>().AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);
        
        var mockDatabase = new Mock<Microsoft.EntityFrameworkCore.Infrastructure.DatabaseFacade>(_mockDbContext.Object);
        mockDatabase.Setup(d => d.ExecuteSqlRawAsync(It.IsAny<string>(), It.IsAny<object[]>(), default))
            .Callback<string, object[], System.Threading.CancellationToken>((sql, parameters, ct) =>
            {
                var outputParam = parameters.FirstOrDefault(p => p is Microsoft.Data.SqlClient.SqlParameter sp && sp.Direction == System.Data.ParameterDirection.Output) as Microsoft.Data.SqlClient.SqlParameter;
                if (outputParam != null)
                    outputParam.Value = 1;
            })
            .ReturnsAsync(1);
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
        var entity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type" };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((NonConformanceType)null);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public void Update_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new NonConformanceType { NonConformanceTypeID = 2, NonConformanceTypeName = "Test Type" };
        var existingEntity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type" };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public void Update_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var entity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Updated Type" };
        var existingEntity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Original Type" };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Returns(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<NonConformanceType>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act
        var result = _service.Update(1, entity);

        // Assert
        Assert.Equal(1, result);
        _mockDbContext.Verify(c => c.SaveChanges(), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdated(entity), Times.Once);
    }

    [Fact]
    public void Update_WhenConcurrencyExceptionAndEntityNotExists_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type" };
        var existingEntity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type" };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.Find(1)).Returns(existingEntity);
        mockSet.Setup(m => m.Any(It.IsAny<System.Linq.Expressions.Expression<Func<NonConformanceType, bool>>>())).Returns(false);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Throws<DbUpdateConcurrencyException>();
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<NonConformanceType>>(null);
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
        var entity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type" };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((NonConformanceType)null);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new NonConformanceType { NonConformanceTypeID = 2, NonConformanceTypeName = "Test Type" };
        var existingEntity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type" };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var entity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Updated Type" };
        var existingEntity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Original Type" };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<NonConformanceType>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act
        var result = await _service.UpdateAsync(1, entity);

        // Assert
        Assert.Equal(1, result);
        _mockDbContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdated(entity), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenConcurrencyExceptionAndEntityNotExists_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type" };
        var existingEntity = new NonConformanceType { NonConformanceTypeID = 1, NonConformanceTypeName = "Test Type" };
        var mockSet = new Mock<DbSet<NonConformanceType>>();
        mockSet.Setup(m => m.FindAsync(1)).ReturnsAsync(existingEntity);
        mockSet.Setup(m => m.Any(It.IsAny<System.Linq.Expressions.Expression<Func<NonConformanceType, bool>>>())).Returns(false);
        _mockDbContext.Setup(c => c.NonConformanceType).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new DbUpdateConcurrencyException());
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<NonConformanceType>>(null);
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