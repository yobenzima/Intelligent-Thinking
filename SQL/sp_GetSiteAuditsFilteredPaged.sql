 /* ============================
    2) PAGED VERSION
  dbo.sp_GetSiteAuditsFilteredPaged
============================ */

/* ============================
   TOP DOWN STRUCTURE

	SELECT *
	FROM Account -- 1 = O.R. Tambo International Airport

	SELECT *
	FROM Site

	WHERE AccountID = 1
	SELECT *
	FROM AuditGroup
	WHERE AuditGroupID = 3 -- Ground Handling Audits

	SELECT *
	FROM Audit
	WHERE AuditGroupID = 3

	=============================
	-- SITE AUDIT & CHILD TABLES
	==============================
	SELECT *
	FROM SiteAudit
	WHERE AccountID = 1
		AND SiteID = 13
		--AND AuditID IN (176, 337, 338)
		--AND AssignedUserID = 173
		AND AuditStartDate >= '2016-01-01 00:00:00' -- AND ISNULL(AuditEndDate, '9999-12-31') <= '2018-12-31 23:59:59'
		AND (
			AuditEndDate <= '2018-12-31 23:59:59'
			OR AuditEndDate IS NULL
		)
	ORDER BY
		SiteAuditID DESC;

	SELECT *
	FROM Section
	WHERE AuditID IN (176, 337, 338)
	ORDER BY SectionID, SectionNumber, AuditID DESC

	SELECT *
	FROM SubSection
	WHERE SectionID IN (780, 781, 782, 837, 1480, 1481)
	ORDER BY SectionID
	,        SubSectionNumber
	,        SubSectionID

	SELECT *
	FROM Paragraph
	WHERE SubSectionID IN (3181, 3182, 3183, 3284, 1315795, 1315793, 1315794, 1315796, 1315798, 1315797, 1315799, 1315800, 1315802, 1315801, 1315803)
	ORDER BY ParagraphID
	,        ParagraphNumber
	,        SubSectionID DESC

	SELECT *
	FROM Clause
	WHERE ParagraphID IN (3429, 3430, 3431, 3532, 6345, 6346, 6347, 6348, 6349, 6350, 6351, 6352, 6353, 6354, 6355, 6356)
	ORDER BY ClauseID
	,        ClauseNumber
	,        ParagraphID DESC

	SELECT S.SectionTitle, SectionNumber, *
	FROM Question Q
	INNER JOIN Section S ON S.SectionID = Q.SectionID 
	WHERE Q.ClauseID IN (1507461, 1507463, 1507465, 1507466, 1507467, 1507469, 1507470, 1507471, 1507472, 1507473, 1507474, 1507475, 1507476, 1507477, 1507478, 1507479, 1507480, 1507481, 1507482, 1507483, 1507484, 1507485, 1507486, 1507487, 1507488, 1507489, 1507490, 1507491, 1508091, 1508092, 1508093, 1508096, 1537100, 1537101, 1537102, 1537103, 1537104, 1537105, 1537106, 1537107, 1537108, 1537109, 1537110, 1537111, 1537112, 1537113, 1537114, 1537115, 1537116, 1537117, 1537118, 1537119, 1537120, 1537121, 1537122, 1537123, 1537124, 1537125, 1537126, 1537127, 1537128, 1537129, 1537130, 1537131, 1537132, 1537133, 1537134, 1537135, 1537136, 1537137, 1537138, 1537139, 1537140, 1537141, 1537142, 1537143, 1537144, 1537145, 1537146, 1537147, 1537148, 1537149, 1537150, 1537151, 1537152, 1537153, 1537154, 1537155, 1537156, 1537157, 1537158, 1537159, 1537160, 1537161, 1537162, 1537163, 1537164, 1537165, 1537166, 1537167, 1537168, 1537169, 1537170, 1537171, 1537172, 1537173, 1537174, 1537175, 1537176, 1537177, 1537178, 1537179, 1537180, 1537181, 1537182, 1537183, 1537184, 1537185, 1537186, 1537187, 1537188, 1537189, 1537190, 1537191, 1537192, 1537193, 1537194, 1537195, 1537196, 1537197, 1537198, 1537199, 1537200, 1537201, 1537202, 1537203, 1537204, 1537205, 1537206, 1537207, 1537208, 1537209, 1537210, 1537211, 1537212, 1537213, 1537214, 1537215, 1537216, 1537217, 1537218, 1537219, 1537220, 1544783)
	AND Q.SectionID IN (780, 781, 782)
	AND Q.SubSectionID IN (3181, 3182)
	ORDER BY Q.QuestionID
	,        Q.QuestionNumber
	,        Q.ClauseID DESC
   
============================ */

 /* ============================
EXEC dbo.sp_GetSiteAuditsFilteredPaged
    @IsComplete        = NULL,                    -- BIT: 0/1 or NULL
    @AuditStartDate    = '2018-01-01 00:00:00',
    @AuditEndDate      = '2018-12-31 23:59:59',
    @AuditActiveStatus = NULL,                    -- BIT: 0/1 or NULL
    @AccountID         = 1, 
    @SiteID            = 13,
    @AuditGroupID      = 3,
    @AuditID           = 337,
    @AssignedUserID    = 173,
    @Skip              = 0,                    -- first page start
    @Take              = 50;                   -- page size
GO
============================ */

/* ============================
 3) PAGED VERSION - example page 3
 (skip = (pageNumber - 1) * take)
 ============================ */

/* ============================
EXEC dbo.sp_GetSiteAuditsFilteredPaged
    @IsComplete        = NULL,                    -- BIT: 0/1 or NULL
    @AuditStartDate    = '2018-01-01 00:00:00',
    @AuditEndDate      = '2018-12-31 23:59:59',
    @AuditActiveStatus = NULL,                    -- BIT: 0/1 or NULL
    @AccountID         = 1, 
    @SiteID            = 13,
    @AuditGroupID      = 3,
    @AuditID           = 337,
    @AssignedUserID    = 173,
    @Skip              = 100,                  -- page 3 when @Take=50
    @Take              = 50;
GO
============================ */


CREATE OR ALTER PROCEDURE dbo.sp_GetSiteAuditsFilteredPaged
(
    @IsComplete        BIT            = NULL,
    @AuditStartDate    DATETIME2(0)   = NULL,
    @AuditEndDate      DATETIME2(0)   = NULL,
    @AuditActiveStatus BIT            = NULL,
    @AccountID         INT            = NULL,
    @SiteID            INT            = NULL,
    @AuditGroupID      INT            = NULL,
    @AuditID           INT            = NULL,
    @AssignedUserID    INT            = NULL,
    @Skip              INT            = 0,
    @Take              INT            = 50
)
AS
BEGIN
    SET NOCOUNT ON;

    IF (@Skip < 0) SET @Skip = 0;
    IF (@Take IS NULL OR @Take <= 0) SET @Take = 50;

    ;WITH Filtered AS
    (
        SELECT
		 sa.SiteAuditID,
		 sa.AccountID,
		 sa.SiteID,
		 a.AuditGroupID,
		 sa.AuditID,
		 sa.AuditScore,
		 sa.AuditPercentage,
		 sa.AuditPassmark,
		 sa.AuditRefNo,
		 sa.AssignedUserID,
		 sa.GeoLocationID,
		 sa.OriginalDateDue,
		 sa.DateDue,
		 sa.AuditStartDate,
		 sa.AuditEndDate,
		 sa.IsComplete,
		 sa.DateComplete,
		 sa.IsScheduled,
		 sa.AuditApproved,
		 sa.ApprovedBy,
		 sa.ApprovedDate,
		 sa.IsAuditReportSent,
		 sa.Published,
		 sa.PublishBy,
		 sa.PublishDate,
		 sa.PublishURL,
		 sa.SpecialInstructions,
		 sa.AuditComments,
		 sa.ActionsNotRequired,
		 sa.CommentsNotRequired,
		 sa.LaboratoryID,
		 sa.IncidentsLogged,
		 sa.LastUpdated,
		 sa.UpdatedBy,
		 sa.IsExpired,
		 sa.Active,
         COUNT(1) OVER() AS TotalCount
	FROM dbo.SiteAudit sa
	    INNER JOIN dbo.[Audit] a
        ON a.AuditID = sa.AuditID
    WHERE    
        (@IsComplete IS NULL OR sa.IsComplete = @IsComplete)
        AND (@AuditStartDate IS NULL OR sa.AuditStartDate >= @AuditStartDate)
        AND (@AuditEndDate IS NULL OR sa.AuditStartDate <= @AuditEndDate)
        AND (
            @AuditActiveStatus IS NULL
            OR (sa.Active = @AuditActiveStatus AND a.Active = @AuditActiveStatus)
        )
        AND (@AccountID IS NULL OR sa.AccountID = @AccountID)
        AND (@SiteID IS NULL OR sa.SiteID = @SiteID)
        AND (@AuditGroupID IS NULL OR a.AuditGroupID = @AuditGroupID)
        AND (@AuditID IS NULL OR sa.AuditID = @AuditID)
        AND (@AssignedUserID IS NULL OR sa.AssignedUserID = @AssignedUserID)
    )
    SELECT
		SiteAuditID,
		AccountID,
		SiteID,
		AuditGroupID,
		AuditID,
		AuditScore,
		AuditPercentage,
		AuditPassmark,
		AuditRefNo,
		AssignedUserID,
		GeoLocationID,
		OriginalDateDue,
		DateDue,
		AuditStartDate,
		AuditEndDate,
		IsComplete,
		DateComplete,
		IsScheduled,
		AuditApproved,
		ApprovedBy,
		ApprovedDate,
		IsAuditReportSent,
		Published,
		PublishBy,
		PublishDate,
		PublishURL,
		SpecialInstructions,
		AuditComments,
		ActionsNotRequired,
		CommentsNotRequired,
		LaboratoryID,
		IncidentsLogged,
		LastUpdated,
		UpdatedBy,
		IsExpired,
		Active,
		TotalCount
    FROM 
		Filtered
    ORDER BY 
		SiteAuditID DESC, AuditStartDate DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END;
GO