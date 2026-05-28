namespace AuditNow.Core.Models.ViewModels.Audits;

public class AuditViewModel
{
    public int AuditID { get; set; }
    public int? AuditGroupID { get; set; }
    public string? AuditTitle { get; set; }
    public string? Font { get; set; }
    public int FontSize { get; set; }
    public bool FontBold { get; set; }
    public bool FontItalic { get; set; }
    public bool FontUnderline { get; set; }
    public decimal FontColour { get; set; }
    public string? TextAlignment { get; set; }
    public int? TotalAuditScore { get; set; }
    public bool AuditRepresentativeRequired { get; set; }
    public bool AuditSignOffRequired { get; set; }
    public bool UserSignsOffAudit { get; set; }
    public bool RepresentativeIsContact { get; set; }
    public bool SignOffIsContact { get; set; }
    public string? SignOffDeclaration { get; set; }
    public string? RefusalDeclaration { get; set; }
    public string? Objective { get; set; }
    public int ExpectedDuration { get; set; }
    public decimal? Passmark { get; set; }
    public bool IsPassMarkPercent { get; set; }
    public bool Approved { get; set; }
    public string? Author { get; set; }
    public int? ApprovedID { get; set; }
    public int? CoverLetterID { get; set; }
    public DateTime? DateApproved { get; set; }
    public bool IsAllowAutoApprove { get; set; }
    public bool IsAllowApproveNoSampling { get; set; }
    public bool AutoNumber { get; set; }
    public bool AllowApproveQuestionChange { get; set; }
    public bool UseSectionWeights { get; set; }
    public bool UseImage { get; set; }
    public bool AutoComplete { get; set; }
    public int? ReportProfileID { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool Active { get; set; }
    // Sections associated with the Audit
    public ICollection<SectionTreeDto> Sections { get; init; } = new List<SectionTreeDto>();

    // parameterless ctor required by Activator/CreateInstance and model binder
    public AuditViewModel() { }

    // keep your convenience ctor if you need it
    public AuditViewModel(int auditID, int? auditGroupID, string auditTitle, string font, int fontSize, bool fontBold,
                          bool fontItalic, bool fontUnderline, decimal fontColour, string? textAlignment, int? totalAuditScore,
                          bool auditRepresentativeRequired, bool auditSignOffRequired, bool userSignsOffAudit, bool representativeIsContact,
                          bool signOffIsContact, string? signOffDeclaration, string? refusalDeclaration, string? objective,
                          int expectedDuration, decimal? passmark, bool isPassMarkPercent, bool approved, string? author,
                          int? approvedID, int? coverLetterID, DateTime? dateApproved, bool isAllowAutoApprove, bool isAllowApproveNoSampling,
                          bool autoNumber, bool allowApproveQuestionChange, bool useSectionWeights, bool useImage, bool autoComplete,
                          int? reportProfileID, DateTime lastUpdated, string updatedBy, bool active)
    {
        AuditID = auditID;
        AuditGroupID = auditGroupID;
        AuditTitle = auditTitle;
        Font = font;
        FontSize = fontSize;
        FontBold = fontBold;
        FontItalic = fontItalic;
        FontUnderline = fontUnderline;
        FontColour = fontColour;
        TextAlignment = textAlignment;
        TotalAuditScore = totalAuditScore;
        AuditRepresentativeRequired = auditRepresentativeRequired;
        AuditSignOffRequired = auditSignOffRequired;
        UserSignsOffAudit = userSignsOffAudit;
        RepresentativeIsContact = representativeIsContact;
        SignOffIsContact = signOffIsContact;
        SignOffDeclaration = signOffDeclaration;
        RefusalDeclaration = refusalDeclaration;
        Objective = objective;
        ExpectedDuration = expectedDuration;
        Passmark = passmark;
        IsPassMarkPercent = isPassMarkPercent;
        Approved = approved;
        Author = author;
        ApprovedID = approvedID;
        CoverLetterID = coverLetterID;
        DateApproved = dateApproved;
        IsAllowAutoApprove = isAllowAutoApprove;
        IsAllowApproveNoSampling = isAllowApproveNoSampling;
        AutoNumber = autoNumber;
        AllowApproveQuestionChange = allowApproveQuestionChange;
        UseSectionWeights = useSectionWeights;
        UseImage = useImage;
        AutoComplete = autoComplete;
        ReportProfileID = reportProfileID;
        LastUpdated = lastUpdated;
        UpdatedBy = updatedBy;
        Active = active;
    }
}

