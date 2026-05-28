-- ================================================
-- Template generated from Template Explorer using:
-- Create Procedure (New Menu).SQL

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Yobe
-- Create date: 2026/04/01
-- Description:	Inserts a Distribution List item
-- =============================================
CREATE PROCEDURE sp_DistributionListInsert
(
	@DistributionList varchar(200), 
	@Description varchar(400), 
	@LastUpdated datetime, 
	@UpdatedBy varchar(25),
	@Active bit,	
	@DistributionListID int out
)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	INSERT INTO DistributionList
	(
		DistributionList, 
		[Description], 
		LastUpdated, 
		UpdatedBy,
		Active
	)
	VALUES
	(
		@DistributionList, 
		@Description, 
		@LastUpdated, 
		@UpdatedBy,
		@Active
	)
	SET @DistributionListID = Scope_Identity()
END
