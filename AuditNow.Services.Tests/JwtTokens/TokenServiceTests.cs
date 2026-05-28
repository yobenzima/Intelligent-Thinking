using AuditNow.Core.Data;
using AuditNow.Core.Models;
using AuditNow.CrossCutting.Identity.Data;
using AuditNow.CrossCutting.Identity.Identity.User;
using AuditNow.CrossCutting.Identity.Models;
using AuditNow.Services.JwtTokens;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.JsonWebTokens;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace AuditNow.Services.Tests.JwtTokens;

public class TokenServiceTests
{
    private readonly Mock<AuditNowIdentityDbContext> _mockIdentityDbContext;
    private readonly Mock<IServiceProvider> _mockServiceProvider;
    private readonly Mock<IOptions<AppJwtSettings>> _mockJwtSettings;
    private readonly AppJwtSettings _jwtSettings;
    private readonly TokenService _service;

    public TokenServiceTests()
    {
        var options = new DbContextOptionsBuilder<AuditNowIdentityDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _mockIdentityDbContext = new Mock<AuditNowIdentityDbContext>(options);

        _mockServiceProvider = new Mock<IServiceProvider>();
        
        _jwtSettings = new AppJwtSettings
        {
            SecretKey = "ThisIsAVeryLongSecretKeyForTestingPurposesOnly12345678",
            Issuer = "TestIssuer",
            Audience = "TestAudience",
            ExpirationTimeInMinutes = 60,
            RefreshTokenExpirationInMinutes = 10080
        };
        
        _mockJwtSettings = new Mock<IOptions<AppJwtSettings>>();
        _mockJwtSettings.Setup(x => x.Value).Returns(_jwtSettings);

        _service = new TokenService(
            _mockIdentityDbContext.Object,
            _mockServiceProvider.Object,
            _mockJwtSettings.Object);
    }

    #region InsertTokenAsync Tests

    [Fact]
    public async Task InsertTokenAsync_WithValidToken_ReturnsTokenId()
    {
        // Arrange
        var token = new RefreshToken
        {
            Token = "test-token",
            UserId = Guid.NewGuid(),
            IpAddress = "192.168.1.1",
            CreationDate = DateTime.Now,
            ExpiryDate = DateTime.Now.AddDays(7),
            IsUsed = false,
            IsRevoked = false
        };

        var mockRepository = new Mock<IRepository<RefreshToken>>();
        mockRepository.Setup(r => r.InsertAsync(It.IsAny<RefreshToken>(), It.IsAny<bool>())).Returns(Task.CompletedTask);
        
        var mockTransaction = new Mock<IDbContextTransaction>();
        var mockDatabase = new Mock<Microsoft.EntityFrameworkCore.Infrastructure.DatabaseFacade>(_mockIdentityDbContext.Object);
        mockDatabase.Setup(d => d.BeginTransaction()).Returns(mockTransaction.Object);
        _mockIdentityDbContext.Setup(c => c.Database).Returns(mockDatabase.Object);

        _mockServiceProvider.Setup(sp => sp.GetService(typeof(IRepository<RefreshToken>)))
            .Returns(mockRepository.Object);

        // Act
        var result = await _service.InsertTokenAsync(token);

        // Assert
        Assert.NotEqual(Guid.Empty, result);
        Assert.Equal(token.Id, result);
        mockRepository.Verify(r => r.InsertAsync(It.Is<RefreshToken>(t => t.Id != Guid.Empty), It.IsAny<bool>()), Times.Once);
        mockTransaction.Verify(t => t.Commit(), Times.Once);
    }

    [Fact]
    public async Task InsertTokenAsync_WithNullRepository_ThrowsInvalidOperationException()
    {
        // Arrange
        var token = new RefreshToken
        {
            Token = "test-token",
            UserId = Guid.NewGuid()
        };

        _mockServiceProvider.Setup(sp => sp.GetService(typeof(IRepository<RefreshToken>)))
            .Returns(null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.InsertTokenAsync(token));
        Assert.Contains("IRepository<RefreshToken> service is not registered", exception.Message);
    }

    #endregion

    #region GenerateJwtToken Tests

    [Fact]
    public void GenerateJwtToken_WithValidUser_ReturnsValidToken()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "test@example.com",
            UserName = "test@example.com"
        };

        var userRoles = new List<IdentityUserRole<Guid>>
        {
            new IdentityUserRole<Guid> { UserId = userId, RoleId = Guid.NewGuid() }
        };

        var roles = new List<ApplicationRole>
        {
            new ApplicationRole { Id = userRoles[0].RoleId, Name = "Admin" }
        };

        var mockUserRolesSet = CreateMockDbSet(userRoles.AsQueryable());
        var mockRolesSet = CreateMockDbSet(roles.Cast<ApplicationRole>().AsQueryable());

        _mockIdentityDbContext.Setup(c => c.UserRoles).Returns(mockUserRolesSet.Object);
        _mockIdentityDbContext.Setup(c => c.Roles).Returns(mockRolesSet.Object);

        // Act
        var result = _service.GenerateJwtToken(user);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);

        // Verify token can be read
        var handler = new JsonWebTokenHandler();
        var jsonToken = handler.ReadJsonWebToken(result);
        
        Assert.Equal(userId.ToString(), jsonToken.Subject);
        Assert.Equal(user.Email, jsonToken.Claims.First(c => c.Type == ClaimTypes.Email).Value);
        Assert.Contains(jsonToken.Claims, c => c.Type == ClaimTypes.Role && c.Value == "Admin");
    }

    [Fact]
    public void GenerateJwtToken_WithUserNoRoles_ReturnsTokenWithoutRoleClaims()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "test@example.com",
            UserName = "test@example.com"
        };

        var mockUserRolesSet = CreateMockDbSet(new List<IdentityUserRole<Guid>>().AsQueryable());
        var mockRolesSet = CreateMockDbSet(new List<ApplicationRole>().AsQueryable());

        _mockIdentityDbContext.Setup(c => c.UserRoles).Returns(mockUserRolesSet.Object);
        _mockIdentityDbContext.Setup(c => c.Roles).Returns(mockRolesSet.Object);

        // Act
        var result = _service.GenerateJwtToken(user);

        // Assert
        Assert.NotNull(result);
        var handler = new JsonWebTokenHandler();
        var jsonToken = handler.ReadJsonWebToken(result);
        
        Assert.DoesNotContain(jsonToken.Claims, c => c.Type == ClaimTypes.Role);
    }

    [Fact]
    public void GenerateJwtToken_WithMultipleRoles_ReturnsTokenWithAllRoles()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "test@example.com",
            UserName = "test@example.com"
        };

        var role1Id = Guid.NewGuid();
        var role2Id = Guid.NewGuid();

        var userRoles = new List<IdentityUserRole<Guid>>
        {
            new IdentityUserRole<Guid> { UserId = userId, RoleId = role1Id },
            new IdentityUserRole<Guid> { UserId = userId, RoleId = role2Id }
        };

        var roles = new List<ApplicationRole>
        {
            new ApplicationRole { Id = role1Id, Name = "Admin" },
            new ApplicationRole { Id = role2Id, Name = "User" }
        };

        var mockUserRolesSet = CreateMockDbSet(userRoles.AsQueryable());
        var mockRolesSet = CreateMockDbSet(roles.Cast<ApplicationRole>().AsQueryable());

        _mockIdentityDbContext.Setup(c => c.UserRoles).Returns(mockUserRolesSet.Object);
        _mockIdentityDbContext.Setup(c => c.Roles).Returns(mockRolesSet.Object);

        // Act
        var result = _service.GenerateJwtToken(user);

        // Assert
        var handler = new JsonWebTokenHandler();
        var jsonToken = handler.ReadJsonWebToken(result);
        var roleClaims = jsonToken.Claims.Where(c => c.Type == ClaimTypes.Role).ToList();
        
        Assert.Equal(2, roleClaims.Count);
        Assert.Contains(roleClaims, c => c.Value == "Admin");
        Assert.Contains(roleClaims, c => c.Value == "User");
    }

    #endregion

    #region GenerateRefreshToken Tests

    [Fact]
    public void GenerateRefreshToken_WithValidParameters_ReturnsRefreshToken()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var ipAddress = "192.168.1.1";

        // Act
        var result = _service.GenerateRefreshToken(userId, ipAddress);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(userId, result.UserId);
        Assert.Equal(ipAddress, result.IpAddress);
        Assert.False(result.IsUsed);
        Assert.False(result.IsRevoked);
        Assert.NotNull(result.Token);
        Assert.NotEmpty(result.Token);
        Assert.True(result.ExpiryDate > DateTime.Now);
        Assert.Equal(_jwtSettings.RefreshTokenExpirationInMinutes, 
            (result.ExpiryDate - result.CreationDate).TotalMinutes, 1);
    }

    [Fact]
    public void GenerateRefreshToken_GeneratesUniqueTokens()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var ipAddress = "192.168.1.1";

        // Act
        var token1 = _service.GenerateRefreshToken(userId, ipAddress);
        var token2 = _service.GenerateRefreshToken(userId, ipAddress);

        // Assert
        Assert.NotEqual(token1.Token, token2.Token);
    }

    #endregion

    #region GenerateJwtTokens Tests

    [Fact]
    public void GenerateJwtTokens_WithValidUser_ReturnsBothTokens()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "test@example.com",
            UserName = "test@example.com"
        };

        var mockUserRolesSet = CreateMockDbSet(new List<IdentityUserRole<Guid>>().AsQueryable());
        var mockRolesSet = CreateMockDbSet(new List<ApplicationRole>().AsQueryable());

        _mockIdentityDbContext.Setup(c => c.UserRoles).Returns(mockUserRolesSet.Object);
        _mockIdentityDbContext.Setup(c => c.Roles).Returns(mockRolesSet.Object);

        var mockHttpContext = new Mock<HttpContext>();
        var mockRequest = new Mock<HttpRequest>();
        var mockConnection = new Mock<ConnectionInfo>();
        
        mockRequest.Setup(r => r.Headers).Returns(new HeaderDictionary());
        mockConnection.Setup(c => c.RemoteIpAddress).Returns(System.Net.IPAddress.Parse("192.168.1.1"));
        mockHttpContext.Setup(c => c.Request).Returns(mockRequest.Object);
        mockHttpContext.Setup(c => c.Connection).Returns(mockConnection.Object);

        var mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
        mockHttpContextAccessor.Setup(a => a.HttpContext).Returns(mockHttpContext.Object);

        _mockServiceProvider.Setup(sp => sp.GetService(typeof(IHttpContextAccessor)))
            .Returns(mockHttpContextAccessor.Object);

        // Act
        var result = _service.GenerateJwtTokens(user);

        // Assert
        Assert.NotNull(result.AccessToken);
        Assert.NotEmpty(result.AccessToken);
        Assert.NotNull(result.RefreshToken);
        Assert.Equal(userId, result.RefreshToken.UserId);
        Assert.Equal("192.168.1.1", result.RefreshToken.IpAddress);
    }

    [Fact]
    public void GenerateJwtTokens_WithXForwardedForHeader_UsesForwardedIp()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "test@example.com",
            UserName = "test@example.com"
        };

        var mockUserRolesSet = CreateMockDbSet(new List<IdentityUserRole<Guid>>().AsQueryable());
        var mockRolesSet = CreateMockDbSet(new List<ApplicationRole>().AsQueryable());

        _mockIdentityDbContext.Setup(c => c.UserRoles).Returns(mockUserRolesSet.Object);
        _mockIdentityDbContext.Setup(c => c.Roles).Returns(mockRolesSet.Object);

        var mockHttpContext = new Mock<HttpContext>();
        var mockRequest = new Mock<HttpRequest>();
        var headers = new HeaderDictionary
        {
            { "X-Forwarded-For", "10.0.0.1" }
        };
        
        mockRequest.Setup(r => r.Headers).Returns(headers);
        mockHttpContext.Setup(c => c.Request).Returns(mockRequest.Object);

        var mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
        mockHttpContextAccessor.Setup(a => a.HttpContext).Returns(mockHttpContext.Object);

        _mockServiceProvider.Setup(sp => sp.GetService(typeof(IHttpContextAccessor)))
            .Returns(mockHttpContextAccessor.Object);

        // Act
        var result = _service.GenerateJwtTokens(user);

        // Assert
        Assert.Equal("10.0.0.1", result.RefreshToken.IpAddress);
    }

    [Fact]
    public void GenerateJwtTokens_WithNoHttpContext_UsesUnknownIpAddress()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "test@example.com",
            UserName = "test@example.com"
        };

        var mockUserRolesSet = CreateMockDbSet(new List<IdentityUserRole<Guid>>().AsQueryable());
        var mockRolesSet = CreateMockDbSet(new List<ApplicationRole>().AsQueryable());

        _mockIdentityDbContext.Setup(c => c.UserRoles).Returns(mockUserRolesSet.Object);
        _mockIdentityDbContext.Setup(c => c.Roles).Returns(mockRolesSet.Object);

        _mockServiceProvider.Setup(sp => sp.GetService(typeof(IHttpContextAccessor)))
            .Returns(null);

        // Act
        var result = _service.GenerateJwtTokens(user);

        // Assert
        Assert.Equal("unknown", result.RefreshToken.IpAddress);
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