using AuditNow.Core.Events;
using AuditNow.Core.Models;
using AuditNow.Data;
using AuditNow.Services.ActionsImpl;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AuditNow.Services.Tests.ActionsImpl;

public class ActionsServiceTests
{
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly AuditNowDbContext _dbContext;
    private readonly ActionsService _service;

    public ActionsServiceTests()
    {
        _mockEventPublisher = new Mock<IEventPublisher>();
        
        var options = new DbContextOptionsBuilder<AuditNowDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _dbContext = new AuditNowDbContext(options);
        
        _service = new ActionsService(_mockEventPublisher.Object, _dbContext);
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
        var entity = new Actions { ActionsID = 999, ActionsName = "Test" };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task Delete_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var existingEntity = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Test",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.Actions.Add(existingEntity);
        _dbContext.SaveChanges();

        var entity = new Actions { ActionsID = 2, ActionsName = "Test" };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.Delete(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task Delete_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Test",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.Actions.Add(entity);
        _dbContext.SaveChanges();

        // Act
        await _service.Delete(entity);

        // Assert
        var updatedEntity = _dbContext.Actions.Find(1);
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
        var entity = new Actions { ActionsID = 999, ActionsName = "Test" };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("does not exist", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_WithMismatchedId_ThrowsArgumentException()
    {
        // Arrange
        var existingEntity = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Test",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.Actions.Add(existingEntity);
        await _dbContext.SaveChangesAsync();

        var entity = new Actions { ActionsID = 2, ActionsName = "Test" };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(entity));
        Assert.Contains("Entity ID mismatch", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_ValidEntity_SetsActiveToFalse()
    {
        // Arrange
        var entity = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Test",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.Actions.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        await _service.DeleteAsync(entity);

        // Assert
        var updatedEntity = await _dbContext.Actions.FindAsync(1);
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
        var entity = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Test Action",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.Actions.Add(entity);
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.ActionsID);
        Assert.Equal("Test Action", result.ActionsName);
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
        var entity = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Test Action",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.Actions.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.ActionsID);
        Assert.Equal("Test Action", result.ActionsName);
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
        var entity1 = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Action 1",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        var entity2 = new Actions 
        { 
            ActionsID = 2, 
            ActionsName = "Action 2",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.Actions.AddRange(entity1, entity2);
        _dbContext.SaveChanges();

        var ids = new int[] { 1, 2, 999 };

        // Act
        var result = _service.GetByIds(ids);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Contains(result, a => a.ActionsID == 1);
        Assert.Contains(result, a => a.ActionsID == 2);
    }

    #endregion

    #region GetAll Tests

    [Fact]
    public void GetAll_WithNoData_ReturnsEmptyList()
    {
        // Act
        var result = _service.GetAll();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetAll_WithData_ReturnsOrderedList()
    {
        // Arrange
        var entity1 = new Actions 
        { 
            ActionsID = 2, 
            ActionsName = "B Action",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        var entity2 = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "A Action",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.Actions.AddRange(entity1, entity2);
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal(1, result[0].ActionsID);
        Assert.Equal(2, result[1].ActionsID);
    }

    #endregion

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_WithNoData_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllAsync_WithData_ReturnsOrderedList()
    {
        // Arrange
        var entity1 = new Actions 
        { 
            ActionsID = 2, 
            ActionsName = "B Action",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        var entity2 = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "A Action",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.Actions.AddRange(entity1, entity2);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal(1, result[0].ActionsID);
        Assert.Equal(2, result[1].ActionsID);
    }

    #endregion

    #region GetAll Paged Tests

    [Fact]
    public void GetAll_Paged_FiltersInactiveByDefault()
    {
        // Arrange
        var activeEntity = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Active Action",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        var inactiveEntity = new Actions 
        { 
            ActionsID = 2, 
            ActionsName = "Inactive Action",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = false
        };
        _dbContext.Actions.AddRange(activeEntity, inactiveEntity);
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetPaged(0, 10, false);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.TotalCount);
        Assert.Single(result);
        Assert.True(result[0].Active);
    }

    [Fact]
    public void GetAll_Paged_IncludesInactiveWhenRequested()
    {
        // Arrange
        var activeEntity = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Active Action",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        var inactiveEntity = new Actions 
        { 
            ActionsID = 2, 
            ActionsName = "Inactive Action",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = false
        };
        _dbContext.Actions.AddRange(activeEntity, inactiveEntity);
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetPaged(0, 10, true);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetAll_Paged_RespectsPageSize()
    {
        // Arrange
        for (int i = 1; i <= 5; i++)
        {
            _dbContext.Actions.Add(new Actions 
            { 
                ActionsID = i, 
                ActionsName = $"Action {i}",
                IsActionTaken = true,
                IsGlobal = false,
                IsActionReassignment = false,
                IsActionReactivation = false,
                IsFeedbackAction = false,
                UpdatedBy = "TestUser",
                LastUpdated = DateTime.Now,
                Active = true
            });
        }
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetPaged(0, 2, true);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetAll_Paged_RespectsPageIndex()
    {
        // Arrange
        for (int i = 1; i <= 5; i++)
        {
            _dbContext.Actions.Add(new Actions 
            { 
                ActionsID = i, 
                ActionsName = $"Action {i}",
                IsActionTaken = true,
                IsGlobal = false,
                IsActionReassignment = false,
                IsActionReactivation = false,
                IsFeedbackAction = false,
                UpdatedBy = "TestUser",
                LastUpdated = DateTime.Now,
                Active = true
            });
        }
        _dbContext.SaveChanges();

        // Act
        var result = _service.GetPaged(1, 2, true);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(2, result.Count);
        Assert.Equal(3, result[0].ActionsID);
    }

    #endregion

    #region GetAllAsync Paged Tests

    [Fact]
    public async Task GetAllAsync_Paged_FiltersInactiveByDefault()
    {
        // Arrange
        var activeEntity = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Active Action",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        var inactiveEntity = new Actions 
        { 
            ActionsID = 2, 
            ActionsName = "Inactive Action",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = false
        };
        _dbContext.Actions.AddRange(activeEntity, inactiveEntity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetPagedAsync(0, 10, false);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.TotalCount);
        Assert.Single(result);
        Assert.True(result[0].Active);
    }

    [Fact]
    public async Task GetAllAsync_Paged_IncludesInactiveWhenRequested()
    {
        // Arrange
        var activeEntity = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Active Action",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        var inactiveEntity = new Actions 
        { 
            ActionsID = 2, 
            ActionsName = "Inactive Action",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = false
        };
        _dbContext.Actions.AddRange(activeEntity, inactiveEntity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetPagedAsync(0, 10, true);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_RespectsPageSize()
    {
        // Arrange
        for (int i = 1; i <= 5; i++)
        {
            _dbContext.Actions.Add(new Actions 
            { 
                ActionsID = i, 
                ActionsName = $"Action {i}",
                IsActionTaken = true,
                IsGlobal = false,
                IsActionReassignment = false,
                IsActionReactivation = false,
                IsFeedbackAction = false,
                UpdatedBy = "TestUser",
                LastUpdated = DateTime.Now,
                Active = true
            });
        }
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetPagedAsync(0, 2, true);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_Paged_RespectsPageIndex()
    {
        // Arrange
        for (int i = 1; i <= 5; i++)
        {
            _dbContext.Actions.Add(new Actions 
            { 
                ActionsID = i, 
                ActionsName = $"Action {i}",
                IsActionTaken = true,
                IsGlobal = false,
                IsActionReassignment = false,
                IsActionReactivation = false,
                IsFeedbackAction = false,
                UpdatedBy = "TestUser",
                LastUpdated = DateTime.Now,
                Active = true
            });
        }
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetPagedAsync(1, 2, true);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(2, result.Count);
        Assert.Equal(3, result[0].ActionsID);
    }

    #endregion

    #region Update Tests

    [Fact]
    public void Update_WithNonExistentId_ThrowsInvalidOperationException()
    {
        // Arrange
        var entity = new Actions 
        { 
            ActionsID = 999, 
            ActionsName = "Test",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(999, entity));
        Assert.Contains("Actions Not Found", exception.Message);
    }

    [Fact]
    public void Update_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var existingEntity = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Test",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.Actions.Add(existingEntity);
        _dbContext.SaveChanges();

        var updatedEntity = new Actions 
        { 
            ActionsID = 2, 
            ActionsName = "Updated",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(1, updatedEntity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public void Update_ValidEntity_UpdatesSuccessfully()
    {
        // Arrange
        var existingEntity = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Test",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.Actions.Add(existingEntity);
        _dbContext.SaveChanges();
        _dbContext.Entry(existingEntity).State = EntityState.Detached;

        var updatedEntity = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Updated Action",
            IsActionTaken = false,
            IsGlobal = true,
            IsActionReassignment = true,
            IsActionReactivation = true,
            IsFeedbackAction = true,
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
        var entity = new Actions 
        { 
            ActionsID = 999, 
            ActionsName = "Test",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(999, entity));
        Assert.Contains("Actions Not Found", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithMismatchedId_ThrowsInvalidOperationException()
    {
        // Arrange
        var existingEntity = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Test",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.Actions.Add(existingEntity);
        await _dbContext.SaveChangesAsync();

        var updatedEntity = new Actions 
        { 
            ActionsID = 2, 
            ActionsName = "Updated",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(1, updatedEntity));
        Assert.Contains("Does Not Match", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_ValidEntity_UpdatesSuccessfully()
    {
        // Arrange
        var existingEntity = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Test",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };
        _dbContext.Actions.Add(existingEntity);
        await _dbContext.SaveChangesAsync();
        _dbContext.Entry(existingEntity).State = EntityState.Detached;

        var updatedEntity = new Actions 
        { 
            ActionsID = 1, 
            ActionsName = "Updated Action",
            IsActionTaken = false,
            IsGlobal = true,
            IsActionReassignment = true,
            IsActionReactivation = true,
            IsFeedbackAction = true,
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

    #region Helper Method Tests

    [Fact]
    public void Exists_WithNonExistentId_ReturnsFalse()
    {
        // Note: This tests the private Exists method indirectly through Update
        // Arrange
        var entity = new Actions 
        { 
            ActionsID = 999, 
            ActionsName = "Test",
            IsActionTaken = true,
            IsGlobal = false,
            IsActionReassignment = false,
            IsActionReactivation = false,
            IsFeedbackAction = false,
            UpdatedBy = "TestUser",
            LastUpdated = DateTime.Now,
            Active = true
        };

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Update(999, entity));
        Assert.Contains("Actions Not Found", exception.Message);
    }

    #endregion

    public void Dispose()
    {
        _dbContext?.Dispose();
    }
}