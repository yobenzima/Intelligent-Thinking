using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

using AuditNow.Web.Services;

namespace AuditNow.Web.Tests;

public class SiteAuditWorkflowApiClientTests
{
    [Fact]
    public async Task GetWorkflowLevelsAsync_ReturnsItemsFromApi()
    {
        var payload = JsonSerializer.Serialize(new[]
        {
            new WorkflowLevelDefinitionDto { WorkflowLevelDefinitionID = 11, NodeType = "Audit" }
        });

        using var httpClient = new HttpClient(new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(payload, Encoding.UTF8, "application/json")
            }))
        {
            BaseAddress = new Uri("https://localhost")
        };

        var sut = new SiteAuditWorkflowApiClient(httpClient);

        var result = await sut.GetWorkflowLevelsAsync("SiteAudit");

        Assert.Single(result);
        Assert.Equal(11, result[0].WorkflowLevelDefinitionID);
        Assert.Equal("Audit", result[0].NodeType);
    }

    [Fact]
    public async Task UpdateWorkflowLevelAsync_WhenApiFails_ThrowsWithStatusCode()
    {
        using var httpClient = new HttpClient(new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("bad request")
            }))
        {
            BaseAddress = new Uri("https://localhost")
        };

        var sut = new SiteAuditWorkflowApiClient(httpClient);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            sut.UpdateWorkflowLevelAsync(new UpdateWorkflowLevelDefinitionRequest(
                1,
                "SelectCreatedNode",
                false,
                1,
                false,
                false,
                true)));

        Assert.Contains("400", ex.Message);
        Assert.Contains("bad request", ex.Message);
    }

    [Fact]
    public async Task UpdateWorkflowLevelAsync_ReturnsDeserializedPayload()
    {
        var responseDto = new WorkflowLevelDefinitionDto
        {
            WorkflowLevelDefinitionID = 2,
            NodeType = "Site"
        };

        using var httpClient = new HttpClient(new StubHttpMessageHandler(_ =>
            JsonContent.Create(responseDto).ToHttpResponseMessage(HttpStatusCode.OK)))
        {
            BaseAddress = new Uri("https://localhost")
        };

        var sut = new SiteAuditWorkflowApiClient(httpClient);

        var updated = await sut.UpdateWorkflowLevelAsync(new UpdateWorkflowLevelDefinitionRequest(
            2,
            "SelectCreatedNode",
            true,
            2,
            false,
            true,
            true));

        Assert.Equal(2, updated.WorkflowLevelDefinitionID);
        Assert.Equal("Site", updated.NodeType);
    }

    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> handler) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(handler(request));
        }
    }
}

internal static class HttpContentExtensions
{
    public static HttpResponseMessage ToHttpResponseMessage(this HttpContent content, HttpStatusCode statusCode)
    {
        return new HttpResponseMessage(statusCode) { Content = content };
    }
}
