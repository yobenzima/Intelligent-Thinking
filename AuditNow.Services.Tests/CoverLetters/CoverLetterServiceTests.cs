using AuditNow.Core.Data;
using AuditNow.Core.Events;
using AuditNow.Core.Models;
using AuditNow.Data;
using AuditNow.Services.CoverLetters;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace AuditNow.Services.Tests.CoverLetters;

public class CoverLetterServiceTests
{
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly Mock<AuditNowDbContext> _mockDbContext;
    private readonly CoverLetterService _service;

    public CoverLetterServiceTests()
    {
        _mockEventPublisher = new Mock<IEventPublisher>();
        
        var options = new DbContextOptionsBuilder<AuditNowDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _mockDbContext = new Mock<AuditNowDbContext>(options);
        
        _service = new CoverLetterService(_mockEventPublisher.Object, _mockDbContext.Object);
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
        var entity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Test Cover Letter" };
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((CoverLetter)null);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task Delete_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Test Cover Letter" };
        var existingEntity = new CoverLetter { CoverLetterID = 2, CoverLetterName = "Test Cover Letter", Active = true };
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task Delete_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Test Cover Letter", Active = true };
        var existingEntity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Test Cover Letter", Active = true };
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);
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
        var entity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Test Cover Letter" };
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((CoverLetter)null);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var entity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Test Cover Letter" };
        var existingEntity = new CoverLetter { CoverLetterID = 2, CoverLetterName = "Test Cover Letter", Active = true };
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Test Cover Letter", Active = true };
        var existingEntity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Test Cover Letter", Active = true };
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);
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
        var expectedEntity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Test Cover Letter" };
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(expectedEntity);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act
        var result = _service.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.CoverLetterID, result.CoverLetterID);
        Assert.Equal(expectedEntity.CoverLetterName, result.CoverLetterName);
    }

    [Fact]
    public void GetById_WithNonExistentId_ReturnsNull()
    {
        // Arrange
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((CoverLetter)null);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act
        var result = _service.GetById(999);

        // Assert
        Assert.Null(result);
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
        var expectedEntity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Test Cover Letter" };
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(expectedEntity);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.CoverLetterID, result.CoverLetterID);
        Assert.Equal(expectedEntity.CoverLetterName, result.CoverLetterName);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ReturnsNull()
    {
        // Arrange
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((CoverLetter)null);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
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
    public void GetByIds_WithEmptyArray_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => _service.GetByIds(Array.Empty<int>()));
    }

    [Fact]
    public void GetByIds_WithValidIds_ReturnsMatchingEntities()
    {
        // Arrange
        var data = new List<CoverLetter>
        {
            new CoverLetter { CoverLetterID = 1, CoverLetterName = "Cover Letter 1" },
            new CoverLetter { CoverLetterID = 2, CoverLetterName = "Cover Letter 2" },
            new CoverLetter { CoverLetterID = 3, CoverLetterName = "Cover Letter 3" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act
        var result = _service.GetByIds(new[] { 1, 3 });

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, c => c.CoverLetterID == 1);
        Assert.Contains(result, c => c.CoverLetterID == 3);
    }

    #endregion

    #region GetAll Tests

    [Fact]
    public void GetAll_ReturnsAllEntities()
    {
        // Arrange
        var data = new List<CoverLetter>
        {
            new CoverLetter { CoverLetterID = 1, CoverLetterName = "Cover Letter 1" },
            new CoverLetter { CoverLetterID = 2, CoverLetterName = "Cover Letter 2" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetAll_Paged_WithShowHiddenFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<CoverLetter>
        {
            new CoverLetter { CoverLetterID = 1, CoverLetterName = "Cover Letter 1", Active = true },
            new CoverLetter { CoverLetterID = 2, CoverLetterName = "Cover Letter 2", Active = false },
            new CoverLetter { CoverLetterID = 3, CoverLetterName = "Cover Letter 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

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
        var data = new List<CoverLetter>
        {
            new CoverLetter { CoverLetterID = 1, CoverLetterName = "Cover Letter 1", Active = true },
            new CoverLetter { CoverLetterID = 2, CoverLetterName = "Cover Letter 2", Active = false },
            new CoverLetter { CoverLetterID = 3, CoverLetterName = "Cover Letter 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(0, 10, showHidden: true);

        // Assert
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void GetAll_Paged_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var data = new List<CoverLetter>
        {
            new CoverLetter { CoverLetterID = 1, CoverLetterName = "Cover Letter 1", Active = true },
            new CoverLetter { CoverLetterID = 2, CoverLetterName = "Cover Letter 2", Active = true },
            new CoverLetter { CoverLetterID = 3, CoverLetterName = "Cover Letter 3", Active = true },
            new CoverLetter { CoverLetterID = 4, CoverLetterName = "Cover Letter 4", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act
        var result = _service.GetPaged(1, 2, showHidden: true);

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
        var data = new List<CoverLetter>
        {
            new CoverLetter { CoverLetterID = 1, CoverLetterName = "Cover Letter 1" },
            new CoverLetter { CoverLetterID = 2, CoverLetterName = "Cover Letter 2" }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithShowHiddenFalse_ReturnsOnlyActiveEntities()
    {
        // Arrange
        var data = new List<CoverLetter>
        {
            new CoverLetter { CoverLetterID = 1, CoverLetterName = "Cover Letter 1", Active = true },
            new CoverLetter { CoverLetterID = 2, CoverLetterName = "Cover Letter 2", Active = false },
            new CoverLetter { CoverLetterID = 3, CoverLetterName = "Cover Letter 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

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
        var data = new List<CoverLetter>
        {
            new CoverLetter { CoverLetterID = 1, CoverLetterName = "Cover Letter 1", Active = true },
            new CoverLetter { CoverLetterID = 2, CoverLetterName = "Cover Letter 2", Active = false },
            new CoverLetter { CoverLetterID = 3, CoverLetterName = "Cover Letter 3", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act
        var result = await _service.GetPagedAsync(0, 10, showHidden: true);

        // Assert
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var data = new List<CoverLetter>
        {
            new CoverLetter { CoverLetterID = 1, CoverLetterName = "Cover Letter 1", Active = true },
            new CoverLetter { CoverLetterID = 2, CoverLetterName = "Cover Letter 2", Active = true },
            new CoverLetter { CoverLetterID = 3, CoverLetterName = "Cover Letter 3", Active = true },
            new CoverLetter { CoverLetterID = 4, CoverLetterName = "Cover Letter 4", Active = true }
        }.AsQueryable();

        var mockSet = CreateMockDbSet(data);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act
        var result = await _service.GetPagedAsync(1, 2, showHidden: true);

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
        var entity = new CoverLetter 
        { 
            CoverLetterName = "New Cover Letter",
            CoverLetterText = "Test text",
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };

        var mockDatabase = new Mock<DatabaseFacade>(_mockDbContext.Object);
        _mockDbContext.Setup(c => c.Database).Returns(mockDatabase.Object);
        
        mockDatabase.Setup(d => d.ExecuteSqlRaw(It.IsAny<string>(), It.IsAny<SqlParameter[]>()))
            .Callback<string, object[]>((sql, parameters) =>
            {
                var outputParam = parameters.OfType<SqlParameter>().FirstOrDefault(p => p.Direction == System.Data.ParameterDirection.Output);
                if (outputParam != null)
                {
                    outputParam.Value = 1;
                }
            })
            .Returns(1);

        // Act
        var result = await _service.Insert(entity);

        // Assert
        Assert.Equal(1, result);
        _mockEventPublisher.Verify(e => e.EntityInserted(entity), Times.Once);
    }

    [Fact]
    public async Task Insert_FailedExecution_ReturnsNegativeOne()
    {
        // Arrange
        var entity = new CoverLetter 
        { 
            CoverLetterName = "New Cover Letter",
            CoverLetterText = "Test text",
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };

        var mockDatabase = new Mock<DatabaseFacade>(_mockDbContext.Object);
        _mockDbContext.Setup(c => c.Database).Returns(mockDatabase.Object);
        
        mockDatabase.Setup(d => d.ExecuteSqlRaw(It.IsAny<string>(), It.IsAny<SqlParameter[]>()))
            .Returns(0);

        // Act
        var result = await _service.Insert(entity);

        // Assert
        Assert.Equal(-1, result);
        _mockEventPublisher.Verify(e => e.EntityInserted(entity), Times.Never);
    }

    #endregion

    #region InsertAsync Tests

    [Fact]
    public async Task InsertAsync_ValidEntity_ReturnsNewId()
    {
        // Arrange
        var entity = new CoverLetter 
        { 
            CoverLetterName = "New Cover Letter",
            CoverLetterText = "Test text",
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };

        var mockDatabase = new Mock<DatabaseFacade>(_mockDbContext.Object);
        _mockDbContext.Setup(c => c.Database).Returns(mockDatabase.Object);
        
        mockDatabase.Setup(d => d.ExecuteSqlRawAsync(It.IsAny<string>(), It.IsAny<SqlParameter[]>(), It.IsAny<CancellationToken>()))
            .Callback<string, IEnumerable<object>, CancellationToken>((sql, parameters, ct) =>
            {
                var outputParam = parameters.OfType<SqlParameter>().FirstOrDefault(p => p.Direction == System.Data.ParameterDirection.Output);
                if (outputParam != null)
                {
                    outputParam.Value = 1;
                }
            })
            .ReturnsAsync(1);

        // Act
        var result = await _service.InsertAsync(entity);

        // Assert
        Assert.Equal(1, result);
        _mockEventPublisher.Verify(e => e.EntityInserted(entity), Times.Once);
    }

    [Fact]
    public async Task InsertAsync_FailedExecution_ReturnsNegativeOne()
    {
        // Arrange
        var entity = new CoverLetter 
        { 
            CoverLetterName = "New Cover Letter",
            CoverLetterText = "Test text",
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };

        var mockDatabase = new Mock<DatabaseFacade>(_mockDbContext.Object);
        _mockDbContext.Setup(c => c.Database).Returns(mockDatabase.Object);
        
        mockDatabase.Setup(d => d.ExecuteSqlRawAsync(It.IsAny<string>(), It.IsAny<SqlParameter[]>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        // Act
        var result = await _service.InsertAsync(entity);

        // Assert
        Assert.Equal(-1, result);
        _mockEventPublisher.Verify(e => e.EntityInserted(entity), Times.Never);
    }

    #endregion

    #region Update Tests

    [Fact]
    public void Update_WithNonExistentEntity_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Test Cover Letter" };
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns((CoverLetter)null);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public void Update_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new CoverLetter { CoverLetterID = 2, CoverLetterName = "Test Cover Letter" };
        var existingEntity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Test Cover Letter" };
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public void Update_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var entity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Updated Cover Letter" };
        var existingEntity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Original Cover Letter" };
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Returns(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<CoverLetter>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act
        var result = _service.Update(1, entity);

        // Assert
        Assert.Equal(1, result);
        _mockDbContext.Verify(c => c.SaveChanges(), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdated(entity), Times.Once);
    }

    [Fact]
    public void Update_ConcurrencyException_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Updated Cover Letter" };
        var existingEntity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Original Cover Letter" };
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns(existingEntity);
        mockSet.Setup(m => m.Any(It.IsAny<System.Linq.Expressions.Expression<Func<CoverLetter, bool>>>())).Returns(false);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChanges()).Throws<DbUpdateConcurrencyException>();
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<CoverLetter>>(null);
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
        var entity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Test Cover Letter" };
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((CoverLetter)null);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new CoverLetter { CoverLetterID = 2, CoverLetterName = "Test Cover Letter" };
        var existingEntity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Test Cover Letter" };
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_ValidEntity_SavesChangesAndPublishesEvent()
    {
        // Arrange
        var entity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Updated Cover Letter" };
        var existingEntity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Original Cover Letter" };
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<CoverLetter>>(null);
        _mockDbContext.Setup(c => c.Entry(entity)).Returns(mockEntry.Object);

        // Act
        var result = await _service.UpdateAsync(1, entity);

        // Assert
        Assert.Equal(1, result);
        _mockDbContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        _mockEventPublisher.Verify(e => e.EntityUpdated(entity), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ConcurrencyException_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Updated Cover Letter" };
        var existingEntity = new CoverLetter { CoverLetterID = 1, CoverLetterName = "Original Cover Letter" };
        var mockSet = new Mock<DbSet<CoverLetter>>();
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync(existingEntity);
        mockSet.Setup(m => m.Any(It.IsAny<System.Linq.Expressions.Expression<Func<CoverLetter, bool>>>())).Returns(false);
        _mockDbContext.Setup(c => c.CoverLetter).Returns(mockSet.Object);
        _mockDbContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new DbUpdateConcurrencyException());
        var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<CoverLetter>>(null);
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