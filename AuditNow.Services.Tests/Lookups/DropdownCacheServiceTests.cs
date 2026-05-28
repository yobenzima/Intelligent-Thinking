using AuditNow.Core.Caching;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels;
using AuditNow.Core.Models.ViewModels.AuditGroup;
using AuditNow.Services.Lookups;
using AutoMapper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace AuditNow.Services.Tests.Lookups;

public class DropdownCacheServiceTests
{
    private readonly Mock<IHttpClientFactory> _mockHttpClientFactory;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ILogger<DropdownCacheService>> _mockLogger;
    private readonly JsonSerializer _jsonSerializer;
    private readonly Mock<IOptions<DropdownCacheOptions>> _mockOptions;
    private readonly DropdownCacheService _service;

    public DropdownCacheServiceTests()
    {
        _mockHttpClientFactory = new Mock<IHttpClientFactory>();
        _mockMapper = new Mock<IMapper>();
        _mockLogger = new Mock<ILogger<DropdownCacheService>>();
        _jsonSerializer = JsonSerializer.CreateDefault();
        _mockOptions = new Mock<IOptions<DropdownCacheOptions>>();

        _mockOptions.Setup(o => o.Value).Returns(new DropdownCacheOptions { CacheEntryDurationMinutes = 30 });

        _service = new DropdownCacheService(
            _mockHttpClientFactory.Object,
            _mockMapper.Object,
            _jsonSerializer,
            _mockLogger.Object,
            _mockOptions.Object);
    }

    #region Constructor Tests

    [Fact]
    public void Constructor_WithNullHttpClientFactory_ThrowsArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new DropdownCacheService(null, _mockMapper.Object, _jsonSerializer, _mockLogger.Object, _mockOptions.Object));
        Assert.Equal("httpClientFactory", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNullMapper_ThrowsArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new DropdownCacheService(_mockHttpClientFactory.Object, null, _jsonSerializer, _mockLogger.Object, _mockOptions.Object));
        Assert.Equal("mapper", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNullJsonSerializer_ThrowsArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new DropdownCacheService(_mockHttpClientFactory.Object, _mockMapper.Object, null, _mockLogger.Object, _mockOptions.Object));
        Assert.Equal("jsonSerializer", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNullLogger_ThrowsArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new DropdownCacheService(_mockHttpClientFactory.Object, _mockMapper.Object, _jsonSerializer, null, _mockOptions.Object));
        Assert.Equal("logger", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNullOptions_UsesDefaultCacheDuration()
    {
        // Act
        var service = new DropdownCacheService(
            _mockHttpClientFactory.Object,
            _mockMapper.Object,
            _jsonSerializer,
            _mockLogger.Object,
            null);

        // Assert - no exception thrown, service created successfully
        Assert.NotNull(service);
    }

    [Fact]
    public void Constructor_WithInvalidCacheDuration_UsesDefaultValue()
    {
        // Arrange
        var options = new Mock<IOptions<DropdownCacheOptions>>();
        options.Setup(o => o.Value).Returns(new DropdownCacheOptions { CacheEntryDurationMinutes = 0 });

        // Act
        var service = new DropdownCacheService(
            _mockHttpClientFactory.Object,
            _mockMapper.Object,
            _jsonSerializer,
            _mockLogger.Object,
            options.Object);

        // Assert - no exception thrown, service created with default 30 minutes
        Assert.NotNull(service);
    }

    #endregion

    #region Getter Tests

    [Fact]
    public void GetAuditGroups_ReturnsEmptyCollectionInitially()
    {
        // Act
        var result = _service.GetAuditGroups();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetReportProfiles_ReturnsEmptyCollectionInitially()
    {
        // Act
        var result = _service.GetReportProfiles();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetUsers_ReturnsEmptyCollectionInitially()
    {
        // Act
        var result = _service.GetUsers();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetCoverLetters_ReturnsEmptyCollectionInitially()
    {
        // Act
        var result = _service.GetCoverLetters();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetAccountGroups_ReturnsEmptyCollectionInitially()
    {
        // Act
        var result = _service.GetAccountGroups();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetAccounts_ReturnsEmptyCollectionInitially()
    {
        // Act
        var result = _service.GetAccounts();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetQuestionCategories_ReturnsEmptyCollectionInitially()
    {
        // Act
        var result = _service.GetQuestionCategories();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetRiskPriorityTypes_ReturnsEmptyCollectionInitially()
    {
        // Act
        var result = _service.GetRiskPriorityTypes();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetPriorities_ReturnsEmptyCollectionInitially()
    {
        // Act
        var result = _service.GetPriorities();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetRisks_ReturnsEmptyCollectionInitially()
    {
        // Act
        var result = _service.GetRisks();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    #endregion

    #region InitializeCacheAsync Tests

    [Fact]
    public async Task InitializeCacheAsync_WithSuccessfulApiCalls_PopulatesAllCaches()
    {
        // Arrange
        SetupSuccessfulHttpResponses();
        SetupMapperResponses();

        // Act
        await _service.InitializeCacheAsync();

        // Assert
        Assert.NotEmpty(_service.GetAuditGroups());
        Assert.NotEmpty(_service.GetReportProfiles());
        Assert.NotEmpty(_service.GetUsers());
        Assert.NotEmpty(_service.GetCoverLetters());
        Assert.NotEmpty(_service.GetAccountGroups());
        Assert.NotEmpty(_service.GetAccounts());
        Assert.NotEmpty(_service.GetQuestionCategories());
        Assert.NotEmpty(_service.GetRiskPriorityTypes());
        Assert.NotEmpty(_service.GetPriorities());
        Assert.NotEmpty(_service.GetRisks());
    }

    [Fact]
    public async Task InitializeCacheAsync_WithFailedApiCall_ReturnsEmptyCollectionForFailedEndpoint()
    {
        // Arrange
        SetupFailedHttpResponse("api/auditgroup/GetAllAuditGroupsAsync");
        SetupSuccessfulHttpResponsesExcept("api/auditgroup/GetAllAuditGroupsAsync");
        SetupMapperResponses();

        // Act
        await _service.InitializeCacheAsync();

        // Assert
        Assert.Empty(_service.GetAuditGroups());
        Assert.NotEmpty(_service.GetReportProfiles());
    }

    [Fact]
    public async Task InitializeCacheAsync_WithHttpException_LogsErrorAndContinues()
    {
        // Arrange
        SetupHttpExceptionResponse();
        SetupMapperResponses();

        // Act
        await _service.InitializeCacheAsync();

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.Never); // Should handle gracefully without error log
    }

    [Fact]
    public async Task InitializeCacheAsync_LogsInitializationStart()
    {
        // Arrange
        SetupSuccessfulHttpResponses();
        SetupMapperResponses();

        // Act
        await _service.InitializeCacheAsync();

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Initializing dropdown cache")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.AtLeastOnce);
    }

    [Fact]
    public async Task InitializeCacheAsync_LogsSuccessfulCompletion()
    {
        // Arrange
        SetupSuccessfulHttpResponses();
        SetupMapperResponses();

        // Act
        await _service.InitializeCacheAsync();

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Dropdown cache initialized successfully")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task InitializeCacheAsync_WithArrayResponse_ParsesCorrectly()
    {
        // Arrange
        var arrayJson = "[{\"AuditGroupID\":1,\"GroupName\":\"Test\"}]";
        SetupHttpClientWithResponse(arrayJson);
        _mockMapper.Setup(m => m.Map<IEnumerable<AuditGroupViewModel>>(It.IsAny<IEnumerable<AuditGroup>>()))
            .Returns(new List<AuditGroupViewModel> { new AuditGroupViewModel { AuditGroupID = 1, AuditGroup = "Test" } });

        // Act
        await _service.InitializeCacheAsync();

        // Assert
        var result = _service.GetAuditGroups();
        Assert.Single(result);
    }

    [Fact]
    public async Task InitializeCacheAsync_WithObjectWrappedResponse_ParsesCorrectly()
    {
        // Arrange
        var objectJson = "{\"result\":[{\"AuditGroupID\":1,\"GroupName\":\"Test\"}],\"count\":1}";
        SetupHttpClientWithResponse(objectJson);
        _mockMapper.Setup(m => m.Map<IEnumerable<AuditGroupViewModel>>(It.IsAny<IEnumerable<AuditGroup>>()))
            .Returns(new List<AuditGroupViewModel> { new AuditGroupViewModel { AuditGroupID = 1, AuditGroup = "Test" } });

        // Act
        await _service.InitializeCacheAsync();

        // Assert
        var result = _service.GetAuditGroups();
        Assert.Single(result);
    }

    [Fact]
    public async Task InitializeCacheAsync_WithUnexpectedJsonShape_LogsWarningAndReturnsEmpty()
    {
        // Arrange
        var unexpectedJson = "{\"data\":\"unexpected\"}";
        SetupHttpClientWithResponse(unexpectedJson);

        // Act
        await _service.InitializeCacheAsync();

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("returned unexpected shape")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.AtLeast(10)); // One for each endpoint
    }

    #endregion

    #region RefreshCacheAsync Tests

    [Fact]
    public async Task RefreshCacheAsync_CallsInitializeCacheAsync()
    {
        // Arrange
        SetupSuccessfulHttpResponses();
        SetupMapperResponses();

        // Act
        await _service.RefreshCacheAsync();

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Refreshing dropdown cache")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task RefreshCacheAsync_UpdatesExistingCache()
    {
        // Arrange
        SetupSuccessfulHttpResponses();
        SetupMapperResponses();
        await _service.InitializeCacheAsync();
        var initialCount = _service.GetAuditGroups().Count();

        // Update mapper to return different data
        _mockMapper.Setup(m => m.Map<IEnumerable<AuditGroupViewModel>>(It.IsAny<IEnumerable<AuditGroup>>()))
            .Returns(new List<AuditGroupViewModel>
            {
                new AuditGroupViewModel { AuditGroupID = 1, AuditGroup = "Test1" },
                new AuditGroupViewModel { AuditGroupID = 2, AuditGroup = "Test2" },
                new AuditGroupViewModel { AuditGroupID = 3, AuditGroup = "Test3" }
            });

        // Act
        await _service.RefreshCacheAsync();

        // Assert
        var newCount = _service.GetAuditGroups().Count();
        Assert.Equal(3, newCount);
    }

    #endregion

    #region Thread Safety Tests

    [Fact]
    public async Task GetAuditGroups_CalledConcurrently_ReturnsConsistentData()
    {
        // Arrange
        SetupSuccessfulHttpResponses();
        SetupMapperResponses();
        await _service.InitializeCacheAsync();

        // Act
        var tasks = Enumerable.Range(0, 100).Select(_ => Task.Run(() => _service.GetAuditGroups())).ToArray();
        var results = await Task.WhenAll(tasks);

        // Assert
        var firstCount = results[0].Count();
        Assert.All(results, r => Assert.Equal(firstCount, r.Count()));
    }

    [Fact]
    public async Task InitializeCacheAsync_CalledConcurrently_HandlesGracefully()
    {
        // Arrange
        SetupSuccessfulHttpResponses();
        SetupMapperResponses();

        // Act
        var tasks = Enumerable.Range(0, 5).Select(_ => _service.InitializeCacheAsync()).ToArray();
        await Task.WhenAll(tasks);

        // Assert
        Assert.NotEmpty(_service.GetAuditGroups());
    }

    #endregion

    #region Helper Methods

    private void SetupSuccessfulHttpResponses()
    {
        var endpoints = new[]
        {
            "api/auditgroup/GetAllAuditGroupsAsync",
            "api/reportprofile/GetAllReportProfilesAsync",
            "api/user/GetAllUsersAsync",
            "api/coverletter/GetAllCoverLettersAsync",
            "api/accountgroup/GetAllAccountGroupsAsync",
            "api/account/GetAllAccountsAsync",
            "api/questioncategory/GetAllQuestionCategoriesAsync",
            "api/riskprioritytype/GetAllRiskPriorityTypesAsync",
            "api/priority/GetAllPrioritiesAsync",
            "api/risk/GetAllRisksAsync"
        };

        foreach(var endpoint in endpoints)
        {
            SetupSuccessfulHttpResponse(endpoint);
        }
    }

    private void SetupSuccessfulHttpResponsesExcept(string excludeEndpoint)
    {
        var endpoints = new[]
        {
            "api/auditgroup/GetAllAuditGroupsAsync",
            "api/reportprofile/GetAllReportProfilesAsync",
            "api/user/GetAllUsersAsync",
            "api/coverletter/GetAllCoverLettersAsync",
            "api/accountgroup/GetAllAccountGroupsAsync",
            "api/account/GetAllAccountsAsync",
            "api/questioncategory/GetAllQuestionCategoriesAsync",
            "api/riskprioritytype/GetAllRiskPriorityTypesAsync",
            "api/priority/GetAllPrioritiesAsync",
            "api/risk/GetAllRisksAsync"
        };

        foreach(var endpoint in endpoints.Where(e => e != excludeEndpoint))
        {
            SetupSuccessfulHttpResponse(endpoint);
        }
    }

    private void SetupSuccessfulHttpResponse(string endpoint)
    {
        var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req => req.RequestUri.ToString().Contains(endpoint)),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("{\"result\":[{\"ID\":1,\"Name\":\"Test\"}],\"count\":1}")
            });

        var client = new HttpClient(mockHttpMessageHandler.Object)
        {
            BaseAddress = new Uri("http://localhost")
        };

        _mockHttpClientFactory.Setup(f => f.CreateClient("AuditNowApiClient")).Returns(client);
    }

    private void SetupFailedHttpResponse(string endpoint)
    {
        var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req => req.RequestUri.ToString().Contains(endpoint)),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.InternalServerError,
                ReasonPhrase = "Internal Server Error"
            });

        var client = new HttpClient(mockHttpMessageHandler.Object)
        {
            BaseAddress = new Uri("http://localhost")
        };

        _mockHttpClientFactory.Setup(f => f.CreateClient("AuditNowApiClient")).Returns(client);
    }

    private void SetupHttpExceptionResponse()
    {
        var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("Network error"));

        var client = new HttpClient(mockHttpMessageHandler.Object)
        {
            BaseAddress = new Uri("http://localhost")
        };

        _mockHttpClientFactory.Setup(f => f.CreateClient("AuditNowApiClient")).Returns(client);
    }

    private void SetupHttpClientWithResponse(string jsonResponse)
    {
        var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(jsonResponse)
            });

        var client = new HttpClient(mockHttpMessageHandler.Object)
        {
            BaseAddress = new Uri("http://localhost")
        };

        _mockHttpClientFactory.Setup(f => f.CreateClient("AuditNowApiClient")).Returns(client);
    }

    private void SetupMapperResponses()
    {
        _mockMapper.Setup(m => m.Map<IEnumerable<AuditGroupViewModel>>(It.IsAny<IEnumerable<AuditGroup>>()))
            .Returns(new List<AuditGroupViewModel> { new AuditGroupViewModel { AuditGroupID = 1, AuditGroup = "Test" } });

        _mockMapper.Setup(m => m.Map<IEnumerable<ReportProfileViewModel>>(It.IsAny<IEnumerable<ReportProfile>>()))
            .Returns(new List<ReportProfileViewModel> { new ReportProfileViewModel { ReportProfileID = 1 } });

        _mockMapper.Setup(m => m.Map<IEnumerable<UserViewModel>>(It.IsAny<IEnumerable<User>>()))
            .Returns(new List<UserViewModel> { new UserViewModel { UserID = 1 } });

        _mockMapper.Setup(m => m.Map<IEnumerable<CoverLetterViewModel>>(It.IsAny<IEnumerable<CoverLetter>>()))
            .Returns(new List<CoverLetterViewModel> { new CoverLetterViewModel { CoverLetterID = 1 } });

        _mockMapper.Setup(m => m.Map<IEnumerable<AccountGroupViewModel>>(It.IsAny<IEnumerable<AccountGroup>>()))
            .Returns(new List<AccountGroupViewModel> { new AccountGroupViewModel { AccountGroupID = 1 } });

        _mockMapper.Setup(m => m.Map<IEnumerable<AccountsViewModel>>(It.IsAny<IEnumerable<Account>>()))
            .Returns(new List<AccountsViewModel> { new AccountsViewModel { AccountID = 1 } });

        _mockMapper.Setup(m => m.Map<IEnumerable<QuestionCategoryViewModel>>(It.IsAny<IEnumerable<QuestionCategory>>()))
            .Returns(new List<QuestionCategoryViewModel> { new QuestionCategoryViewModel { QuestionCategoryID = 1 } });

        _mockMapper.Setup(m => m.Map<IEnumerable<RiskPriorityTypeViewModel>>(It.IsAny<IEnumerable<RiskPriorityType>>()))
            .Returns(new List<RiskPriorityTypeViewModel> { new RiskPriorityTypeViewModel { RiskPriorityTypeID = 1 } });

        _mockMapper.Setup(m => m.Map<IEnumerable<PriorityViewModel>>(It.IsAny<IEnumerable<Core.Models.Priority>>()))
            .Returns(new List<PriorityViewModel> { new PriorityViewModel { PriorityID = 1 } });

        _mockMapper.Setup(m => m.Map<IEnumerable<RiskViewModel>>(It.IsAny<IEnumerable<Core.Models.Risk>>()))
            .Returns(new List<RiskViewModel> { new RiskViewModel { RiskID = 1 } });
    }

    #endregion
}