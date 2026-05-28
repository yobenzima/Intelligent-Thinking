using AuditNow.Core.Events;
using AuditNow.Core.Models;
using AuditNow.Data;
using AuditNow.Services.ActionsImpl;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AuditNow.Services.Tests.ActionsImpl;

public class ActionsQuestionCategoryServiceTests
{
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly AuditNowDbContext _dbContext;
    private readonly ActionsQuestionCategoryService _service;

    public ActionsQuestionCategoryServiceTests()
    {
        _mockEventPublisher = new Mock<IEventPublisher>();
        
        var options = new DbContextOptionsBuilder<AuditNowDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _dbContext = new AuditNowDbContext(options);
        
        _service = new ActionsQuestionCategoryService(_mockEventPublisher.Object, _dbContext);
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
        var entity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 999,
            QuestionCategoryID = 1,
            ActionsID = 1,
            IsActionMandatory = true,
            OrderBy = 1,
            Active = true
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task Delete_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var existingEntity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 1,
            ActionsID = 1,
            IsActionMandatory = true,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.ActionsQuestionCategory.Add(existingEntity);
        _dbContext.SaveChanges();

        var entity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 2,
            QuestionCategoryID = 1,
            ActionsID = 1,
            IsActionMandatory = true,
            OrderBy = 1,
            Active = true
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task Delete_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 1,
            ActionsID = 1,
            IsActionMandatory = true,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.ActionsQuestionCategory.Add(entity);
        _dbContext.SaveChanges();

        // Act
        await _service.Delete(entity);

        // Assert
        var updatedEntity = _dbContext.ActionsQuestionCategory.Find(1);
        Assert.False(updatedEntity.Active);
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
        var entity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 999,
            QuestionCategoryID = 1,
            ActionsID = 1,
            IsActionMandatory = true,
            OrderBy = 1,
            Active = true
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var existingEntity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 1,
            ActionsID = 1,
            IsActionMandatory = true,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.ActionsQuestionCategory.Add(existingEntity);
        await _dbContext.SaveChangesAsync();

        var entity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 2,
            QuestionCategoryID = 1,
            ActionsID = 1,
            IsActionMandatory = true,
            OrderBy = 1,
            Active = true
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 1,
            ActionsID = 1,
            IsActionMandatory = true,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.ActionsQuestionCategory.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        await _service.DeleteAsync(entity);

        // Assert
        var updatedEntity = await _dbContext.ActionsQuestionCategory.FindAsync(1);
        Assert.False(updatedEntity.Active);
        _mockEventPublisher.Verify(e => e.EntityUpdatedAsync(entity), Times.Once);
    }

    #endregion

    #region GetById Tests

    [Fact]
    public void GetById_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Act & Assert
        var exception = Assert.Throws<KeyNotFoundException>(() => _service.GetById(999));
        Assert.Contains("Entity with tId 999 not found", exception.Message);
    }

    [Fact]
    public void GetById_WithValidId_ReturnsEntity()
    {
        // Arrange
        var entity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 10,
            ActionsID = 20,
            IsActionMandatory = true,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.ActionsQuestionCategory.Add(entity);
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.ActionQuestionCategoryID);
        Assert.Equal(10, result.QuestionCategoryID);
        Assert.Equal(20, result.ActionsID);
        Assert.True(result.IsActionMandatory);
    }

    #endregion

    #region GetByIdAsync Tests

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetByIdAsync(999));
        Assert.Contains("Entity with tId 999 not found", exception.Message);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsEntity()
    {
        // Arrange
        var entity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 10,
            ActionsID = 20,
            IsActionMandatory = true,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.ActionsQuestionCategory.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.ActionQuestionCategoryID);
        Assert.Equal(10, result.QuestionCategoryID);
        Assert.Equal(20, result.ActionsID);
        Assert.True(result.IsActionMandatory);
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
    public void GetByIds_WithEmptyArray_ReturnsEmptyList()
    {
        // Arrange
        var ids = new int[] { };

        // Act
        var result = _service.GetByIds(ids);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetByIds_WithValidIds_ReturnsMatchingEntities()
    {
        // Arrange
        var entity1 = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 10,
            ActionsID = 20,
            IsActionMandatory = true,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        var entity2 = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 2,
            QuestionCategoryID = 11,
            ActionsID = 21,
            IsActionMandatory = false,
            OrderBy = 2,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.ActionsQuestionCategory.AddRange(entity1, entity2);
        _dbContext.SaveChanges();

        var ids = new int[] { 1, 2 };

        // Act
        var result = _service.GetByIds(ids);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Contains(result, e => e.ActionQuestionCategoryID == 1);
        Assert.Contains(result, e => e.ActionQuestionCategoryID == 2);
    }

    [Fact]
    public void GetByIds_WithNonExistentIds_ReturnsEmptyList()
    {
        // Arrange
        var ids = new int[] { 999, 1000 };

        // Act
        var result = _service.GetByIds(ids);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetByIds_WithMixedValidAndInvalidIds_ReturnsOnlyValidEntities()
    {
        // Arrange
        var entity1 = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 10,
            ActionsID = 20,
            IsActionMandatory = true,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.ActionsQuestionCategory.Add(entity1);
        _dbContext.SaveChanges();

        var ids = new int[] { 1, 999 };

        // Act
        var result = _service.GetByIds(ids);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal(1, result.First().ActionQuestionCategoryID);
    }

    #endregion

    #region GetAll Tests

    [Fact]
    public void GetAll_WithNoEntities_ReturnsEmptyList()
    {
        // Act
        var result = _service.GetAll();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetAll_WithEntities_ReturnsAllEntities()
    {
        // Arrange
        var entity1 = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 10,
            ActionsID = 20,
            IsActionMandatory = true,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        var entity2 = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 2,
            QuestionCategoryID = 11,
            ActionsID = 21,
            IsActionMandatory = false,
            OrderBy = 2,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.ActionsQuestionCategory.AddRange(entity1, entity2);
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetAll_EntitiesOrderedCorrectly()
    {
        // Arrange
        var entity1 = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 2,
            QuestionCategoryID = 11,
            ActionsID = 21,
            IsActionMandatory = false,
            OrderBy = 2,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        var entity2 = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 10,
            ActionsID = 20,
            IsActionMandatory = true,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.ActionsQuestionCategory.AddRange(entity1, entity2);
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal(1, result[0].ActionQuestionCategoryID);
        Assert.Equal(2, result[1].ActionQuestionCategoryID);
    }

    #endregion

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_WithNoEntities_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllAsync_WithEntities_ReturnsAllEntities()
    {
        // Arrange
        var entity1 = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 10,
            ActionsID = 20,
            IsActionMandatory = true,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        var entity2 = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 2,
            QuestionCategoryID = 11,
            ActionsID = 21,
            IsActionMandatory = false,
            OrderBy = 2,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.ActionsQuestionCategory.AddRange(entity1, entity2);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_EntitiesOrderedCorrectly()
    {
        // Arrange
        var entity1 = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 2,
            QuestionCategoryID = 11,
            ActionsID = 21,
            IsActionMandatory = false,
            OrderBy = 2,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        var entity2 = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 10,
            ActionsID = 20,
            IsActionMandatory = true,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.ActionsQuestionCategory.AddRange(entity1, entity2);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal(1, result[0].ActionQuestionCategoryID);
        Assert.Equal(2, result[1].ActionQuestionCategoryID);
    }

    #endregion

    #region GetAll (Paged) Tests

    [Fact]
    public void GetAll_Paged_ReturnsCorrectPage()
    {
        // Arrange
        for (int i = 1; i <= 10; i++)
        {
            var entity = new ActionsQuestionCategory 
            { 
                ActionQuestionCategoryID = i,
                QuestionCategoryID = i,
                ActionsID = i,
                IsActionMandatory = true,
                OrderBy = i,
                UpdatedBy = "TestUser",
                LastUpdated = DateTime.Now,
                Active = true
            };
            _dbContext.ActionsQuestionCategory.Add(entity);
        }
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetPaged(pageIndex: 0, pageSize: 5);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.Count);
        Assert.Equal(10, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
    }

    [Fact]
    public void GetAll_Paged_WithShowInActiveFalse_FiltersInactiveEntities()
    {
        // Arrange
        for (int i = 1; i <= 10; i++)
        {
            var entity = new ActionsQuestionCategory 
            { 
                ActionQuestionCategoryID = i,
                QuestionCategoryID = i,
                ActionsID = i,
                IsActionMandatory = true,
                OrderBy = i,
                UpdatedBy = "TestUser",
                LastUpdated = DateTime.Now,
                Active = i % 2 == 0 // Only even IDs are active
            };
            _dbContext.ActionsQuestionCategory.Add(entity);
        }
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetPaged(pageIndex: 0, pageSize: 10, showInActive: false);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.Count);
        Assert.Equal(5, result.TotalCount);
        Assert.All(result, e => Assert.True(e.Active));
    }

    [Fact]
    public void GetAll_Paged_WithShowInActiveTrue_IncludesInactiveEntities()
    {
        // Arrange
        for (int i = 1; i <= 10; i++)
        {
            var entity = new ActionsQuestionCategory 
            { 
                ActionQuestionCategoryID = i,
                QuestionCategoryID = i,
                ActionsID = i,
                IsActionMandatory = true,
                OrderBy = i,
                UpdatedBy = "TestUser",
                LastUpdated = DateTime.Now,
                Active = i % 2 == 0
            };
            _dbContext.ActionsQuestionCategory.Add(entity);
        }
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetPaged(pageIndex: 0, pageSize: 10, showInActive: true);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(10, result.Count);
        Assert.Equal(10, result.TotalCount);
    }

    #endregion

    #region GetAllAsync (Paged) Tests

    [Fact]
    public async Task GetAllAsync_Paged_ReturnsCorrectPage()
    {
        // Arrange
        for (int i = 1; i <= 10; i++)
        {
            var entity = new ActionsQuestionCategory 
            { 
                ActionQuestionCategoryID = i,
                QuestionCategoryID = i,
                ActionsID = i,
                IsActionMandatory = true,
                OrderBy = i,
                UpdatedBy = "TestUser",
                LastUpdated = DateTime.Now,
                Active = true
            };
            _dbContext.ActionsQuestionCategory.Add(entity);
        }
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetPagedAsync(pageIndex: 0, pageSize: 5);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.Count);
        Assert.Equal(10, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithShowInActiveFalse_FiltersInactiveEntities()
    {
        // Arrange
        for (int i = 1; i <= 10; i++)
        {
            var entity = new ActionsQuestionCategory 
            { 
                ActionQuestionCategoryID = i,
                QuestionCategoryID = i,
                ActionsID = i,
                IsActionMandatory = true,
                OrderBy = i,
                UpdatedBy = "TestUser",
                LastUpdated = DateTime.Now,
                Active = i % 2 == 0
            };
            _dbContext.ActionsQuestionCategory.Add(entity);
        }
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetPagedAsync(pageIndex: 0, pageSize: 10, showInActive: false);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.Count);
        Assert.Equal(5, result.TotalCount);
        Assert.All(result, e => Assert.True(e.Active));
    }

    [Fact]
    public async Task GetAllAsync_Paged_WithShowInActiveTrue_IncludesInactiveEntities()
    {
        // Arrange
        for (int i = 1; i <= 10; i++)
        {
            var entity = new ActionsQuestionCategory 
            { 
                ActionQuestionCategoryID = i,
                QuestionCategoryID = i,
                ActionsID = i,
                IsActionMandatory = true,
                OrderBy = i,
                UpdatedBy = "TestUser",
                LastUpdated = DateTime.Now,
                Active = i % 2 == 0
            };
            _dbContext.ActionsQuestionCategory.Add(entity);
        }
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetPagedAsync(pageIndex: 0, pageSize: 10, showInActive: true);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(10, result.Count);
        Assert.Equal(10, result.TotalCount);
    }

    [Fact]
    public async Task GetAllAsync_Paged_SecondPage_ReturnsCorrectItems()
    {
        // Arrange
        for (int i = 1; i <= 10; i++)
        {
            var entity = new ActionsQuestionCategory 
            { 
                ActionQuestionCategoryID = i,
                QuestionCategoryID = i,
                ActionsID = i,
                IsActionMandatory = true,
                OrderBy = i,
                UpdatedBy = "TestUser",
                LastUpdated = DateTime.Now,
                Active = true
            };
            _dbContext.ActionsQuestionCategory.Add(entity);
        }
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetPagedAsync(pageIndex: 1, pageSize: 5);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.Count);
        Assert.Equal(6, result.First().ActionQuestionCategoryID);
        Assert.Equal(10, result.Last().ActionQuestionCategoryID);
    }

    #endregion

    #region Update Tests

    [Fact]
    public void Update_WithNonExistentId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 999,
            QuestionCategoryID = 1,
            ActionsID = 1,
            IsActionMandatory = true,
            OrderBy = 1,
            Active = true
        };

        // Act & Assert
        var exception = Assert.ThrowsAsync<InvalidOperationException>(() => _service.Update(999, entity));
        Assert.Contains("Not Found", exception.ToString());
    }

    [Fact]
    public void Update_WithMismatchedIds_ThrowsInvalidOperationException()
    {
        // Arrange
        var existingEntity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 10,
            ActionsID = 20,
            IsActionMandatory = true,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.ActionsQuestionCategory.Add(existingEntity);
        _dbContext.SaveChanges();

        var entity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 2,
            QuestionCategoryID = 10,
            ActionsID = 20,
            IsActionMandatory = true,
            OrderBy = 1,
            Active = true
        };

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public void Update_ValidEntity_UpdatesSuccessfully()
    {
        // Arrange
        var existingEntity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 10,
            ActionsID = 20,
            IsActionMandatory = true,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.ActionsQuestionCategory.Add(existingEntity);
        _dbContext.SaveChanges();

        // Detach the entity to simulate a fresh update
        _dbContext.Entry(existingEntity).State = EntityState.Detached;

        var updatedEntity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 15,
            ActionsID = 25,
            IsActionMandatory = false,
            OrderBy = 2,
            UpdatedBy = "UpdatedUser",
            LastUpdated = DateTime.Now,
            Active = true
        };

        // Act
        var result = _service.Update(1, updatedEntity);

        // Assert
        Assert.True(result > 0);
        _mockEventPublisher.Verify(e => e.EntityUpdated(updatedEntity), Times.Once);
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_WithNonExistentId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 999,
            QuestionCategoryID = 1,
            ActionsID = 1,
            IsActionMandatory = true,
            OrderBy = 1,
            Active = true
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(999, entity));
        Assert.Contains("Not Found", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithMismatchedIds_ThrowsInvalidOperationException()
    {
        // Arrange
        var existingEntity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 10,
            ActionsID = 20,
            IsActionMandatory = true,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.ActionsQuestionCategory.Add(existingEntity);
        await _dbContext.SaveChangesAsync();

        var entity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 2,
            QuestionCategoryID = 10,
            ActionsID = 20,
            IsActionMandatory = true,
            OrderBy = 1,
            Active = true
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, entity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_ValidEntity_UpdatesSuccessfully()
    {
        // Arrange
        var existingEntity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 10,
            ActionsID = 20,
            IsActionMandatory = true,
            OrderBy = 1,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.ActionsQuestionCategory.Add(existingEntity);
        await _dbContext.SaveChangesAsync();

        // Detach the entity to simulate a fresh update
        _dbContext.Entry(existingEntity).State = EntityState.Detached;

        var updatedEntity = new ActionsQuestionCategory 
        { 
            ActionQuestionCategoryID = 1,
            QuestionCategoryID = 15,
            ActionsID = 25,
            IsActionMandatory = false,
            OrderBy = 2,
            UpdatedBy = "UpdatedUser",
            LastUpdated = DateTime.Now,
            Active = true
        };

        // Act
        var result = await _service.UpdateAsync(1, updatedEntity);

        // Assert
        Assert.True(result > 0);
        _mockEventPublisher.Verify(e => e.EntityUpdated(updatedEntity), Times.Once);
    }

    #endregion
}