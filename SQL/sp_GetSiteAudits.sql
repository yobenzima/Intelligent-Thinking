

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- EXEC sp_GetSiteAudits @MaxRecords = 1000, @IsComplete = null, @AuditStartDate = '2016-02-01', @AuditEndDate= '2026-04-30', @AccountID = null, @SiteID = null, @AuditID = null, @AssignedUserID = null, @AuditStatus = 1, @AuditGroupID = null;
-- =============================================
CREATE PROCEDURE sp_GetSiteAudits
( 
    @MaxRecords  Int = NULL,  
	@IsComplete bit = NULL,
	@AuditStartDate DATETIME = NULL,
	@AuditEndDate DATETIME = NULL,
	@AccountID Int = NULL,
	@SiteID Int = NULL,	
	@AuditID Int = NULL,	
	@AssignedUserID Int = NULL,	
    @AuditStatus Bit = NULL,
	@AuditGroupID Int = NULL
)	
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from interfering with SELECT statements.
	SET NOCOUNT ON;

	SELECT TOP (@MaxRecords)
        sa.SiteAuditID,
        sa.AuditID,
        a.AuditGroupID,
        a.AuditTitle,
        ISNULL(a.TotalAuditScore,0) AS TotalAuditScore,
        ISNULL(a.Passmark,0) AS Passmark,
        sa.AccountID,
        acc.AccountName,
        sa.SiteID,
        sa.AssignedUserID,
        s.SiteName,
        sa.AuditScore,
        ISNULL(sa.AuditPercentage,0) AS AuditPercentage,
        ISNULL(sa.AuditPassmark,0) AS AuditPassmark,
        a.ApprovedID,
        a.Author,
        sa.AuditComments,
        sa.AuditStartDate,
        sa.AuditEndDate,
        sa.IsComplete,
        sa.DateComplete,
        sa.Active,
        a.ReportProfileID,
        ag.AuditGroup,
        CASE 
            WHEN u.UserID IS NOT NULL 
            THEN u.FirstName + ' ' + u.LastName
            ELSE NULL
        END AS ApprovedUserName
    FROM SiteAudit sa
    INNER JOIN Audit a 
        ON sa.AuditID = a.AuditID
    INNER JOIN Site s 
        ON sa.SiteID = s.SiteID
    INNER JOIN Account acc 
        ON sa.AccountID = acc.AccountID
    LEFT JOIN AuditGroup ag 
        ON a.AuditGroupID = ag.AuditGroupID
    LEFT JOIN [User] u 
        ON a.ApprovedID = u.UserID
    WHERE
        (
            @IsComplete IS NULL 
            OR sa.IsComplete = @IsComplete
        )
        AND (
            @AuditStartDate IS NULL
            OR sa.AuditStartDate >= @AuditStartDate
        )
        AND (
            @AuditEndDate IS NULL 
            OR sa.AuditEndDate <= @AuditEndDate
        )

        AND (
            @AccountID IS NULL 
            OR sa.AccountID = @AccountID
        )

        AND (
            @SiteID IS NULL 
            OR sa.SiteID = @SiteID
        )

        AND (
            @AuditID IS NULL 
            OR sa.AuditID = @AuditID
        )

        AND (
            @AssignedUserID IS NULL 
            OR sa.AssignedUserID = @AssignedUserID
       )

        AND (
            @AuditStatus IS NULL
            OR sa.Active = @AuditStatus
       )

        AND (
            @AuditGroupID IS NULL 
            OR a.AuditGroupID = @AuditGroupID
      )

    ORDER BY sa.AuditStartDate DESC --Latest first
END
GO
