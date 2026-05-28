using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.Audits;

/// <summary>
/// Wrapper ViewModel for the audit editor partial view
/// </summary>
public class AuditEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    public AuditResponse? Response { get; init; }
    public CreateAuditRequest? CreateRequest { get; init; }
    public UpdateAuditRequest? UpdateRequest { get; init; }
    
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int AuditID => Response?.AuditID ?? UpdateRequest?.AuditID ?? 0;
    public int? AuditGroupID => Response?.AuditGroupID ?? UpdateRequest?.AuditGroupID ?? CreateRequest?.AuditGroupID;
    public string? AuditTitle => Response?.AuditTitle ?? UpdateRequest?.AuditTitle ?? CreateRequest?.AuditTitle;
    public string? Font => Response?.Font ?? UpdateRequest?.Font ?? CreateRequest?.Font;
    public int? FontSize => Response?.FontSize ?? UpdateRequest?.FontSize ?? CreateRequest?.FontSize;
    public bool? FontBold => Response?.FontBold ?? UpdateRequest?.FontBold ?? CreateRequest?.FontBold;
    public bool? FontItalic => Response?.FontItalic ?? UpdateRequest?.FontItalic ?? CreateRequest?.FontItalic;
    public bool? FontUnderline => Response?.FontUnderline ?? UpdateRequest?.FontUnderline ?? CreateRequest?.FontUnderline;
    public decimal? FontColour => Response?.FontColour ?? UpdateRequest?.FontColour ?? CreateRequest?.FontColour;
    public string? TextAlignment => Response?.TextAlignment ?? UpdateRequest?.TextAlignment ?? CreateRequest?.TextAlignment;
    public int? TotalAuditScore => Response?.TotalAuditScore ?? UpdateRequest?.TotalAuditScore ?? CreateRequest?.TotalAuditScore;
    public bool? AuditRepresentativeRequired => Response?.AuditRepresentativeRequired ?? UpdateRequest?.AuditRepresentativeRequired ?? CreateRequest?.AuditRepresentativeRequired;
    public bool? AuditSignOffRequired => Response?.AuditSignOffRequired ?? UpdateRequest?.AuditSignOffRequired ?? CreateRequest?.AuditSignOffRequired;
    public bool? UserSignsOffAudit => Response?.UserSignsOffAudit ?? UpdateRequest?.UserSignsOffAudit ?? CreateRequest?.UserSignsOffAudit;
    public bool? RepresentativeIsContact => Response?.RepresentativeIsContact ?? UpdateRequest?.RepresentativeIsContact ?? CreateRequest?.RepresentativeIsContact;
    public bool? SignOffIsContact => Response?.SignOffIsContact ?? UpdateRequest?.SignOffIsContact ?? CreateRequest?.SignOffIsContact;
    public string? SignOffDeclaration => Response?.SignOffDeclaration ?? UpdateRequest?.SignOffDeclaration ?? CreateRequest?.SignOffDeclaration;
    public string? RefusalDeclaration => Response?.RefusalDeclaration ?? UpdateRequest?.RefusalDeclaration ?? CreateRequest?.RefusalDeclaration;
    public string? Objective => Response?.Objective ?? UpdateRequest?.Objective ?? CreateRequest?.Objective;
    public int? ExpectedDuration => Response?.ExpectedDuration ?? UpdateRequest?.ExpectedDuration ?? CreateRequest?.ExpectedDuration;
    public decimal? Passmark => Response?.Passmark ?? UpdateRequest?.Passmark ?? CreateRequest?.Passmark;
    public bool? IsPassMarkPercent => Response?.IsPassMarkPercent ?? UpdateRequest?.IsPassMarkPercent ?? CreateRequest?.IsPassMarkPercent;
    public string? Author => Response?.Author ?? UpdateRequest?.Author ?? CreateRequest?.Author;
    public bool? Approved => Response?.Approved ?? UpdateRequest?.Approved ?? CreateRequest?.Approved;
    public int? ApprovedID => Response?.ApprovedID ?? UpdateRequest?.ApprovedID ?? CreateRequest?.ApprovedID;
    public int? CoverLetterID => Response?.CoverLetterID ?? UpdateRequest?.CoverLetterID ?? CreateRequest?.CoverLetterID;
    public DateTime? DateApproved => Response?.DateApproved ?? UpdateRequest?.DateApproved ?? CreateRequest?.DateApproved;
    public bool? IsAllowAutoApprove => Response?.IsAllowAutoApprove ?? UpdateRequest?.IsAllowAutoApprove ?? CreateRequest?.IsAllowAutoApprove;
    public bool? IsAllowApproveNoSampling => Response?.IsAllowApproveNoSampling ?? UpdateRequest?.IsAllowApproveNoSampling ?? CreateRequest?.IsAllowApproveNoSampling;
    public bool AutoNumber => Response?.AutoNumber ?? UpdateRequest?.AutoNumber ?? CreateRequest?.AutoNumber ?? false;
    public bool AllowApproveQuestionChange => Response?.AllowApproveQuestionChange ?? UpdateRequest?.AllowApproveQuestionChange ?? CreateRequest?.AllowApproveQuestionChange ?? false;
    public bool? UseSectionWeights => Response?.UseSectionWeights ?? UpdateRequest?.UseSectionWeights ?? CreateRequest?.UseSectionWeights;
    public bool? UseImage => Response?.UseImage ?? UpdateRequest?.UseImage ?? CreateRequest?.UseImage;
    public bool? AutoComplete => Response?.AutoComplete ?? UpdateRequest?.AutoComplete ?? CreateRequest?.AutoComplete;
    public int? ReportProfileID => Response?.ReportProfileID ?? UpdateRequest?.ReportProfileID ?? CreateRequest?.ReportProfileID;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    public Guid? ReplID => Response?.ReplID;
    
    public static AuditEditorViewModel ForView(AuditResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static AuditEditorViewModel ForEdit(AuditResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateAuditRequest
            {
                AuditID = response.AuditID,
                AuditGroupID = response.AuditGroupID,
                AuditTitle = response.AuditTitle,
                Font = response.Font,
                FontSize = response.FontSize,
                FontBold = response.FontBold,
                FontItalic = response.FontItalic,
                FontUnderline = response.FontUnderline,
                FontColour = response.FontColour,
                TextAlignment = response.TextAlignment,
                TotalAuditScore = response.TotalAuditScore,
                AuditRepresentativeRequired = response.AuditRepresentativeRequired,
                AuditSignOffRequired = response.AuditSignOffRequired,
                UserSignsOffAudit = response.UserSignsOffAudit,
                RepresentativeIsContact = response.RepresentativeIsContact,
                SignOffIsContact = response.SignOffIsContact,
                SignOffDeclaration = response.SignOffDeclaration,
                RefusalDeclaration = response.RefusalDeclaration,
                Objective = response.Objective,
                ExpectedDuration = response.ExpectedDuration,
                Passmark = response.Passmark,
                IsPassMarkPercent = response.IsPassMarkPercent,
                Author = response.Author,
                Approved = response.Approved,
                ApprovedID = response.ApprovedID,
                CoverLetterID = response.CoverLetterID,
                DateApproved = response.DateApproved,
                IsAllowAutoApprove = response.IsAllowAutoApprove,
                IsAllowApproveNoSampling = response.IsAllowApproveNoSampling,
                AutoNumber = response.AutoNumber,
                AllowApproveQuestionChange = response.AllowApproveQuestionChange,
                UseSectionWeights = response.UseSectionWeights,
                UseImage = response.UseImage,
                AutoComplete = response.AutoComplete,
                ReportProfileID = response.ReportProfileID,
                Active = response.Active
            }
        };
    
    public static AuditEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateAuditRequest() };
}
