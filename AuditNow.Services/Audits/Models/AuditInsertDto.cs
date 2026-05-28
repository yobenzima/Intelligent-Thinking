using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Services.Audits.Models;

public record AuditInsertDto(
                              int AuditGroupID,
                              string AuditTitle,
                              string Font,
                              int FontSize,
                              bool FontBold,
                              bool FontItalic,
                              bool FontUnderline,
                              decimal FontColour,
                              string TextAlignment,
                              int TotalAuditScore,
                              bool AuditRepresentativeRequired,
                              bool AuditSignOffRequired,
                              bool UserSignsOffAudit,
                              bool RepresentativeIsContact,
                              bool SignOffIsContact,
                              string SignOffDeclaration,
                              string RefusalDeclaration,
                              string Objective,
                              int ExpectedDuration,
                              decimal Passmark,
                              bool IsPassMarkPercent,
                              bool Approved,
                              string Author,
                              int ApprovedID,
                              int CoverLetterID,
                              DateTime DateApproved,
                              bool IsAllowApproveNoSampling,
                              bool AutoNumber,
                              bool AllowApproveQuestionChange,
                              int ReportProfileID,
                              DateTime LastUpdated,
                              string UpdatedBy,
                              bool Active);


