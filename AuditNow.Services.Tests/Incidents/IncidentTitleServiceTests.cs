using AuditNow.Core.Events;
using AuditNow.Core.Models;
using AuditNow.Data;
using AuditNow.Services.Incidents;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace AuditNow.Services.Tests.Incidents;

public class IncidentTitleServiceTests
{
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly Mock<AuditNowDbContext> _mockDbContext;
    private readonly IncidentTitleService _service;

    public IncidentTitleServiceTests()
    {
        _mockEventPublisher = new Mock<IEventPublisher>();

        var options = new DbContextOptionsBuilder<AuditNowDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _mockDbContext = new Mock<AuditNowDbContext>(options);

        _service = new IncidentTitleService(_mockEventPublisher.Object, _mockDbContext.Object);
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
        var entity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Test Title" };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((IncidentTitle)null);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task Delete_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Test Title" };
        var existingEntity = new IncidentTitle { IncidentTitleID = 2, IncidentTitleName = "Test Title" };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("mismatch", exception.Message);
    }

    [Fact]
    public async Task Delete_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Test Title", Active = true };
        var existingEntity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Test Title", Active = true };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);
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
        var entity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Test Title" };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((IncidentTitle)null);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Test Title" };
        var existingEntity = new IncidentTitle { IncidentTitleID = 2, IncidentTitleName = "Test Title" };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("mismatch", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Test Title", Active = true };
        var existingEntity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Test Title", Active = true };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);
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
        var expectedEntity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Test Title" };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(expectedEntity);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act
        var result = _service.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.IncidentTitleID, result.IncidentTitleID);
        Assert.Equal(expectedEntity.IncidentTitleName, result.IncidentTitleName);
    }

    [Fact]
    public void GetById_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((IncidentTitle)null);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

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
        var expectedEntity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Test Title" };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(expectedEntity);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.IncidentTitleID, result.IncidentTitleID);
        Assert.Equal(expectedEntity.IncidentTitleName, result.IncidentTitleName);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((IncidentTitle)null);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetByIdAsync(999));
        Assert.Contains("not found", exception.Message);
    }

    #endregion

    #region GetByIds Tests

    [Fact]
    public void GetByIds_WithValidIds_ReturnsMatchingEntities()
    {
        // Arrange
        var entity1 = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Title 1" };
        var entity2 = new IncidentTitle { IncidentTitleID = 2, IncidentTitleName = "Title 2" };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.Find(1)).Returns(entity1);
        mockSet.Setup(m => m.Find(2)).Returns(entity2);
        mockSet.Setup(m => m.Find(3)).Returns((IncidentTitle)null);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act
        var result = _service.GetByIds(new[] { 1, 2, 3 });

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, e => e.IncidentTitleID == 1);
        Assert.Contains(result, e => e.IncidentTitleID == 2);
    }

    [Fact]
    public void GetByIds_WithNullArray_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _service.GetByIds(null));
    }

    #endregion

    #region GetAll Tests

    [Fact]
    public void GetAll_ReturnsAllEntitiesOrderedCorrectly()
    {
        // Arrange
        var data = new List<IncidentTitle>
        {
            new IncidentTitle { IncidentTitleID = 2, IncidentTitleName = "Title B" },
            new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Title A" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(1, result[0].IncidentTitleID);
        Assert.Equal(2, result[1].IncidentTitleID);
    }

    [Fact]
    public void GetAll_Paged_WithShowInActiveFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<IncidentTitle>
        {
            new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Title 1", Active = true },
            new IncidentTitle { IncidentTitleID = 2, IncidentTitleName = "Title 2", Active = false },
            new IncidentTitle { IncidentTitleID = 3, IncidentTitleName = "Title 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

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
        var data = new List<IncidentTitle>
        {
            new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Title 1", Active = true },
            new IncidentTitle { IncidentTitleID = 2, IncidentTitleName = "Title 2", Active = false },
            new IncidentTitle { IncidentTitleID = 3, IncidentTitleName = "Title 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(0, 10, showInActive: true);

        // Assert
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void GetAll_Paged_RespectsPageSizeAndIndex()
    {
        // Arrange
        var data = new List<IncidentTitle>
        {
            new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Title 1", Active = true },
            new IncidentTitle { IncidentTitleID = 2, IncidentTitleName = "Title 2", Active = true },
            new IncidentTitle { IncidentTitleID = 3, IncidentTitleName = "Title 3", Active = true },
            new IncidentTitle { IncidentTitleID = 4, IncidentTitleName = "Title 4", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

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
    public async Task GetAllAsync_ReturnsAllEntitiesOrderedCorrectly()
    {
        // Arrange
        var data = new List<IncidentTitle>
        {
            new IncidentTitle { IncidentTitleID = 2, IncidentTitleName = "Title B" },
            new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Title A" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(1, result[0].IncidentTitleID);
        Assert.Equal(2, result[1].IncidentTitleID);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithShowInActiveFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<IncidentTitle>
        {
            new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Title 1", Active = true },
            new IncidentTitle { IncidentTitleID = 2, IncidentTitleName = "Title 2", Active = false },
            new IncidentTitle { IncidentTitleID = 3, IncidentTitleName = "Title 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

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
        var data = new List<IncidentTitle>
        {
            new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Title 1", Active = true },
            new IncidentTitle { IncidentTitleID = 2, IncidentTitleName = "Title 2", Active = false },
            new IncidentTitle { IncidentTitleID = 3, IncidentTitleName = "Title 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act
        var result = await _service.GetPagedAsync(0, 10, showInActive: true);

        // Assert
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_RespectsPageSizeAndIndex()
    {
        // Arrange
        var data = new List<IncidentTitle>
        {
            new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Title 1", Active = true },
            new IncidentTitle { IncidentTitleID = 2, IncidentTitleName = "Title 2", Active = true },
            new IncidentTitle { IncidentTitleID = 3, IncidentTitleName = "Title 3", Active = true },
            new IncidentTitle { IncidentTitleID = 4, IncidentTitleName = "Title 4", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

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
        var entity = new IncidentTitle { IncidentTitleName = "Existing Title" };
        var data = new List<IncidentTitle>
        {
            new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Existing Title" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.Insert(entity));
        Assert.Contains("already exists", exception.Message);
    }

    [Fact]
    public async Task Insert_ValidEntity_ExecutesStoredProcedureAndPublishesEvent()
    {
        // Arrange
        var entity = new IncidentTitle 
        { 
            IncidentTitleName = "New Title",
            Description = "Description",
            Active = true,
            LastUpdated = DateTime.Now
        };
        var data = new List<IncidentTitle>().AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        var mockDatabase = new Mock<DatabaseFacade>(_mockDbContext.Object);
        mockDatabase.Setup(d => d.ExecuteSqlRaw(It.IsAny<string>(), It.IsAny<SqlParameter[]>()))
            .Returns(1)
            .Callback<string, object[]>((sql, parameters) =>
            {
                var outputParam = parameters.FirstOrDefault(p => p is SqlParameter sp && sp.ParameterName == "@IncidentTitleID") as SqlParameter;
                if (outputParam != null)
                {
                    outputParam.Value = 1;
                }
            });

        _mockDbContext.Setup(c => c.Database).Returns(mockDatabase.Object);

        // Act
        var result = await _service.Insert(entity);

        // Assert
        Assert.Equal(1, result);
        mockDatabase.Verify(d => d.ExecuteSqlRaw(It.Is<string>(s => s.Contains("sp_InsertIncidentTitle")), It.IsAny<SqlParameter[]>()), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityInserted(entity), Times.Once);
    }

    #endregion

    #region InsertAsync Tests

    [Fact]
    public async Task InsertAsync_WithDuplicateName_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new IncidentTitle { IncidentTitleName = "Existing Title" };
        var data = new List<IncidentTitle>
        {
            new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Existing Title" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.InsertAsync(entity));
        Assert.Contains("already exists", exception.Message);
    }

    [Fact]
    public async Task InsertAsync_ValidEntity_ExecutesStoredProcedureAndPublishesEvent()
    {
        // Arrange
        var entity = new IncidentTitle 
        { 
            IncidentTitleName = "New Title",
            Description = "Description",
            Active = true,
            LastUpdated = DateTime.Now
        };
        var data = new List<IncidentTitle>().AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        var mockDatabase = new Mock<DatabaseFacade>(_mockDbContext.Object);
        mockDatabase.Setup(d => d.ExecuteSqlRawAsync(It.IsAny<string>(), It.IsAny<SqlParameter[]>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(1)
            .Callback<string, IEnumerable<object>, CancellationToken>((sql, parameters, ct) =>
            {
                var outputParam = parameters.FirstOrDefault(p => p is SqlParameter sp && sp.ParameterName == "@IncidentTitleID") as SqlParameter;
                if (outputParam != null)
                {
                    outputParam.Value = 1;
                }
            });

        _mockDbContext.Setup(c => c.Database).Returns(mockDatabase.Object);

        // Act
        var result = await _service.InsertAsync(entity);

        // Assert
        Assert.Equal(1, result);
        mockDatabase.Verify(d => d.ExecuteSqlRawAsync(It.Is<string>(s => s.Contains("sp_InsertIncidentTitle")), It.IsAny<SqlParameter[]>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityInserted(entity), Times.Once);
    }

    #endregion

    #region Update Tests

    [Fact]
    public void Update_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Test Title" };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((IncidentTitle)null);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public void Update_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new IncidentTitle { IncidentTitleID = 2, IncidentTitleName = "Test Title" };
        var existingEntity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Test Title" };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public void Update_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var entity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Updated Title" };
        var existingEntity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Original Title" };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Returns(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<IncidentTitle>>(null);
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
        var entity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Updated Title" };
        var existingEntity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Original Title" };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Throws<DbUpdateConcurrencyException>();
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<IncidentTitle>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        var data = new List<IncidentTitle>().AsQueryable();
        var mockSetForExists = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSetForExists.Object);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Test Title" };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((IncidentTitle)null);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new IncidentTitle { IncidentTitleID = 2, IncidentTitleName = "Test Title" };
        var existingEntity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Test Title" };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var entity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Updated Title" };
        var existingEntity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Original Title" };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<IncidentTitle>>(null);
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
        var entity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Updated Title" };
        var existingEntity = new IncidentTitle { IncidentTitleID = 1, IncidentTitleName = "Original Title" };
        var mockSet = new Mock<DbSet<IncidentTitle>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new DbUpdateConcurrencyException());
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<IncidentTitle>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        var data = new List<IncidentTitle>().AsQueryable();
        var mockSetForExists = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.IncidentTitle).Returns(mockSetForExists.Object);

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