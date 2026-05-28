SELECT * FROM [Audit] WHERE AuditTitle = 'Cargo'
SELECT TOP (10) *
FROM [AuditComplete].[dbo].[Section] WHERE AuditID = 393
SELECT TOP (10) *
FROM [AuditComplete].[dbo].[SubSection] WHERE SectionID IN (1686, 1687, 1688, 1689, 1690, 1696)
SELECT TOP (10) *
FROM [AuditComplete].[dbo].[Paragraph] WHERE SubSectionID IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10)
SELECT TOP (10) *
FROM [AuditComplete].[dbo].[Clause] WHERE ParagraphID IN (2, 3, 4, 5, 6, 7, 8, 9, 10, 11)
SELECT TOP (10) *
FROM [AuditComplete].[dbo].Question WHERE ClauseID IN (2, 3, 4, 5, 6, 7, 8, 9, 10, 11)

Save Audit
--1. sproc_AuditCheckSectionActive
--2. sproc_AuditSelectCheckExist
--3. sproc_AuditSelectCheckExistInGroup
--4. sproc_AuditInsert or sproc_AuditUpdate

Save Section
--1. sproc_SectionCheckSubSectionActive
--2. sproc_SectionSelectCheckExist
--3. sproc_SectionInsert or sproc_SectionUpdate

Save Clause
--1. sproc_ClauseCheckQuestionActive
--2. sproc_ClauseSelectCheckExist
--3. sproc_ClauseInsert or sproc_ClauseUpdate