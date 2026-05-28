using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.BusinessTypes;

/// <summary>
/// Wrapper ViewModel for the business type editor partial view
/// </summary>
public class BusinessTypeEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    public BusinessTypeResponse? Response { get; init; }
    public CreateBusinessTypeRequest? CreateRequest { get; init; }
    public UpdateBusinessTypeRequest? UpdateRequest { get; init; }
    
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int BusinessTypeID => Response?.BusinessTypeID 
        ?? UpdateRequest?.BusinessTypeID 
        ?? 0;

    public string BusinessTypeName => Response?.BusinessTypeName
        ?? UpdateRequest?.BusinessTypeName
        ?? CreateRequest?.BusinessTypeName ?? string.Empty;

    public int? ParentBusinessTypeID => Response?.ParentBusinessTypeID 
        ?? UpdateRequest?.ParentBusinessTypeID 
        ?? CreateRequest?.ParentBusinessTypeID;

    public string ParentBusinessTypeName => Response?.ParentBusinessTypeName
        ?? String.Empty;

    public bool LogIncidents => Response?.LogIncidents 
        ?? UpdateRequest?.LogIncidents 
        ?? CreateRequest?.LogIncidents ?? false;

    public bool LogIncidentsClosed => Response?.LogIncidentsClosed 
        ?? UpdateRequest?.LogIncidentsClosed 
        ?? CreateRequest?.LogIncidentsClosed ?? false;

    public bool? LogIncidentsByDepartment => Response?.LogIncidentsByDepartment 
        ?? UpdateRequest?.LogIncidentsByDepartment 
        ?? CreateRequest?.LogIncidentsByDepartment;
    public bool AutoApprove => Response?.AutoApprove ?? UpdateRequest?.AutoApprove ?? CreateRequest?.AutoApprove ?? false;
    public bool AutoMailAuditor => Response?.AutoMailAuditor ?? UpdateRequest?.AutoMailAuditor ?? CreateRequest?.AutoMailAuditor ?? false;
    public bool AutoMailAccountMain => Response?.AutoMailAccountMain ?? UpdateRequest?.AutoMailAccountMain ?? CreateRequest?.AutoMailAccountMain ?? false;
    public bool AutoMailSiteMain => Response?.AutoMailSiteMain ?? UpdateRequest?.AutoMailSiteMain ?? CreateRequest?.AutoMailSiteMain ?? false;
    public bool AutoMailSiteList => Response?.AutoMailSiteList ?? UpdateRequest?.AutoMailSiteList ?? CreateRequest?.AutoMailSiteList ?? false;
    public bool SiteScheduledNotification => Response?.SiteScheduledNotification ?? UpdateRequest?.SiteScheduledNotification ?? CreateRequest?.SiteScheduledNotification ?? false;
    public bool AuditIncompleteNotification => Response?.AuditIncompleteNotification ?? UpdateRequest?.AuditIncompleteNotification ?? CreateRequest?.AuditIncompleteNotification ?? false;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    public static BusinessTypeEditorViewModel ForView(BusinessTypeResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static BusinessTypeEditorViewModel ForEdit(BusinessTypeResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateBusinessTypeRequest
            {
                BusinessTypeID = response.BusinessTypeID,
                ParentBusinessTypeID = response.ParentBusinessTypeID,
                BusinessTypeName = response.BusinessTypeName,
                LogIncidents = response.LogIncidents,
                LogIncidentsClosed = response.LogIncidentsClosed,
                LogIncidentsByDepartment = response.LogIncidentsByDepartment,
                AutoApprove = response.AutoApprove,
                AutoMailAuditor = response.AutoMailAuditor,
                AutoMailAccountMain = response.AutoMailAccountMain,
                AutoMailSiteMain = response.AutoMailSiteMain,
                AutoMailSiteList = response.AutoMailSiteList,
                SiteScheduledNotification = response.SiteScheduledNotification,
                AuditIncompleteNotification = response.AuditIncompleteNotification,
                Active = response.Active
            }
        };
    
    public static BusinessTypeEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateBusinessTypeRequest() };
}
