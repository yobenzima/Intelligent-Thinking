using System.Net.Http.Json;
using System.Text.Json;

namespace AuditNow.Web.Services;

public sealed class SiteAuditWorkflowApiClient
{
    private static readonly JsonSerializerOptions sJsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient mHttpClient;

    public SiteAuditWorkflowApiClient(HttpClient httpClient)
    {
        mHttpClient = httpClient;
    }

    public async Task<IReadOnlyList<WorkflowLevelDefinitionDto>> GetWorkflowLevelsAsync(string workflowSystemName, CancellationToken cancellationToken = default)
    {
        var url = $"/api/siteaudit/GetWorkflowLevelDefinitionsAsync?workflowSystemName={Uri.EscapeDataString(workflowSystemName)}";
        var levels = await mHttpClient.GetFromJsonAsync<List<WorkflowLevelDefinitionDto>>(url, sJsonOptions, cancellationToken).ConfigureAwait(false);
        return levels ?? [];
    }

    public async Task<WorkflowLevelDefinitionDto> UpdateWorkflowLevelAsync(UpdateWorkflowLevelDefinitionRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await mHttpClient.PostAsJsonAsync("/api/siteaudit/UpdateWorkflowLevelDefinitionAsync", request, sJsonOptions, cancellationToken).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            var detail = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            throw new InvalidOperationException($"Failed to update workflow level ({(int)response.StatusCode}): {detail}");
        }

        var payload = await response.Content.ReadFromJsonAsync<WorkflowLevelDefinitionDto>(sJsonOptions, cancellationToken).ConfigureAwait(false);
        return payload ?? throw new InvalidOperationException("Workflow level update returned an empty response.");
    }
}

public sealed class WorkflowLevelDefinitionDto
{
    public int WorkflowLevelDefinitionID { get; set; }
    public int WorkflowDefinitionID { get; set; }
    public string NodeType { get; set; } = string.Empty;
    public string? ParentNodeType { get; set; }
    public int LevelOrder { get; set; }
    public string AfterCreateSelectionMode { get; set; } = "SelectCreatedNode";
    public bool AllowBatchCreate { get; set; }
    public int DefaultBatchCreateCount { get; set; } = 1;
    public bool AllowManualNumberOverride { get; set; }
    public bool AutoRenumberOnInsert { get; set; }
    public bool IsEnabled { get; set; } = true;
}

public sealed record UpdateWorkflowLevelDefinitionRequest(
    int WorkflowLevelDefinitionID,
    string? AfterCreateSelectionMode,
    bool AllowBatchCreate,
    int DefaultBatchCreateCount,
    bool AllowManualNumberOverride,
    bool AutoRenumberOnInsert,
    bool IsEnabled);