--SELECT *
--FROM AuditGroup;
--SELECT TOP 10 *
--FROM [Audit]
--WHERE Active = 1
--	AND AuditGroupID = 12
--SELECT *
--FROM [Section]
--WHERE AuditID = 393

SELECT AG.AuditGroupID
,      AG.AuditGroup
,      A.*
,      S.*
,      SS.*
,      P.*
,      MQ.*
,      LQ.*
FROM       AuditGroup   AG
INNER JOIN [Audit]      A  ON AG.AuditGroupID = A.AuditGroupID
INNER JOIN SiteAudit SA ON SA.AuditID = A.AuditID
INNER JOIN [Section]    S  ON SA.AuditID = S.AuditID AND SA.AuditID = A.AuditID
INNER JOIN [SubSection] SS ON S.SectionID = S.SectionID
INNER JOIN [Paragraph]  P  ON SS.SubSectionID = P.SubSectionID
INNER JOIN [Clause]     C  ON P.ParagraphID = C.ParagraphID
INNER JOIN [Question]   MQ ON C.ClauseID = MQ.ClauseID
INNER JOIN [Question]   LQ ON MQ.QuestionID = LQ.ParentQuestionID
WHERE AG.AuditGroupID = 12
	AND A.AuditID = 393