SELECT AG.AuditGroupID     [Audit Group ID]
,      AG.AuditGroup       [Audit Group Name]
,      A.AuditTitle        [Audit Title]
,      AC.AccountName      [Account Name]
,      SA.Active           [Site Audit Active]
,      SA.AuditComments    [Site Audit Comments]
,      SE.SectionTitle     [Section Title]
,      SE.SectionNumber    [Section Number]
,      SS.SubSectionTitle  [Sub Section Title]
,      SS.SubSectionNumber [Sub Section Number]
,      P.ParagraphTitle    [Paragraph Title]
,      P.ParagraphNumber   [Paragraph Number]
,      C.ClauseTitle       [Clause Title]
,      C.ClauseNumber      [Clause Number]
,      Q1.Question         [Main Question]
,      Q2.Question         [Linked Question]
FROM       AuditGroup   AG
INNER JOIN [Audit]      A  ON AG.AuditGroupID = A.AuditGroupID
INNER JOIN SiteAudit    SA ON SA.AuditID = A.AuditID
INNER JOIN Account      AC ON AC.AccountID = SA.AccountID
INNER JOIN [Section]    SE ON SA.AuditID = SE.AuditID
		AND SA.AuditID = A.AuditID
INNER JOIN [SubSection] SS ON SE.SectionID = SE.SectionID
INNER JOIN [Paragraph]  P  ON SS.SubSectionID = P.SubSectionID
INNER JOIN [Clause]     C  ON P.ParagraphID = C.ParagraphID
INNER JOIN [Question]   Q1 ON C.ClauseID = Q1.ClauseID
INNER JOIN [Question]   Q2 ON Q1.QuestionID = Q2.ParentQuestionID
WHERE AG.AuditGroupID = 12
	AND A.AuditID = 393


SELECT
    sa.SiteAuditID,
    sa.AuditID,
    a.AuditGroupID,
    a.AuditTitle,
    a.TotalAuditScore,
    a.Passmark,
    sa.AccountID,
    acc.AccountName,       -- Assuming such a field exists
    sa.SiteID,
    s.SiteName,            -- Assuming such a field exists
    sa.AuditScore,
    sa.AuditPercentage,
    sa.AuditPassmark,
    sa.IsComplete
FROM
    SiteAudit sa
    INNER JOIN Audit a ON sa.AuditID = a.AuditID
    INNER JOIN Site s ON sa.SiteID = s.SiteID
    INNER JOIN Account acc ON sa.AccountID = acc.AccountID
WHERE
    sa.AuditID = 2
ORDER BY
    sa.SiteAuditID