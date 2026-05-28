using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AuditNow.Services.Audits.Models;

public record AuditDetailsDto(
    [property: JsonPropertyName("auditID")] int AuditID,
    [property: JsonPropertyName("auditGroupID")] int? AuditGroupID,
    [property: JsonPropertyName("auditTitle")] string AuditTitle,
    [property: JsonPropertyName("font")] string Font,
    [property: JsonPropertyName("fontSize")] int FontSize,
    [property: JsonPropertyName("fontBold")] bool FontBold,
    [property: JsonPropertyName("fontItalic")] bool FontItalic,
    [property: JsonPropertyName("fontUnderline")] bool FontUnderline,
    [property: JsonPropertyName("fontColour")] decimal FontColour,
    [property: JsonPropertyName("textAlignment")] string? TextAlignment,
    [property: JsonPropertyName("totalAuditScore")] int? TotalAuditScore,
    [property: JsonPropertyName("auditRepresentativeRequired")] bool? AuditRepresentativeRequired,
    [property: JsonPropertyName("auditSignOffRequired")] bool AuditSignOffRequired,
    [property: JsonPropertyName("userSignsOffAudit")] bool UserSignsOffAudit,
    [property: JsonPropertyName("representativeIsContact")] bool? RepresentativeIsContact,
    [property: JsonPropertyName("signOffIsContact")] bool? SignOffIsContact,
    [property: JsonPropertyName("signOffDeclaration")] string? SignOffDeclaration,
    [property: JsonPropertyName("refusalDeclaration")] string? RefusalDeclaration,
    [property: JsonPropertyName("objective")] string? Objective,
    [property: JsonPropertyName("expectedDuration")] int ExpectedDuration,
    [property: JsonPropertyName("passmark")] decimal? Passmark,
    [property: JsonPropertyName("isPassMarkPercent")] bool IsPassMarkPercent,
    [property: JsonPropertyName("approved")] bool? Approved,
    [property: JsonPropertyName("author")] string? Author,
    [property: JsonPropertyName("approvedID")] int? ApprovedID,
    [property: JsonPropertyName("coverLetterID")] int? CoverLetterID,
    [property: JsonPropertyName("dateApproved")] DateTime? DateApproved,
    [property: JsonPropertyName("isAllowAutoApprove")] bool? IsAllowAutoApprove,
    [property: JsonPropertyName("isAllowApproveNoSampling")] bool? IsAllowApproveNoSampling,
    [property: JsonPropertyName("autoNumber")] bool AutoNumber,
    [property: JsonPropertyName("allowApproveQuestionChange")] bool AllowApproveQuestionChange,
    [property: JsonPropertyName("useSectionWeights")] bool? UseSectionWeights,
    [property: JsonPropertyName("useImage")] bool? UseImage,
    [property: JsonPropertyName("autoComplete")] bool? AutoComplete,
    [property: JsonPropertyName("reportProfileID")] int? ReportProfileID,
    [property: JsonPropertyName("lastUpdated")] DateTime LastUpdated,
    [property: JsonPropertyName("updatedBy")] string UpdatedBy,
    [property: JsonPropertyName("active")] bool Active,
    [property: JsonPropertyName("replID")] Guid ReplID
);


