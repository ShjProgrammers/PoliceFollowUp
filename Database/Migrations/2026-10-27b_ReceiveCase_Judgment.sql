-- «الحكم» moves from ConvictFile to ReceiveCase (استمارة استقبال حالة).
-- Run AFTER 2026-10-27_ConvictFile_NameEn_PersonInquiry.sql. Safe to run more than once.
-- ConvictFile.Judgment is kept (not dropped) so no data is lost; the application no longer uses it.
USE [PoliceFollowup];
GO

IF COL_LENGTH('dbo.ReceiveCase', 'Judgment') IS NULL
    ALTER TABLE [dbo].[ReceiveCase] ADD [Judgment] NVARCHAR(MAX) NULL;
GO

-- carry existing values over: each file's value goes to its latest intake form that has none yet
UPDATE r
SET r.Judgment = c.Judgment
FROM [dbo].[ReceiveCase] r
JOIN [dbo].[ConvictFile] c ON c.ReportID = r.FileNo
WHERE c.Judgment IS NOT NULL AND c.Judgment <> N''
  AND (r.Judgment IS NULL OR r.Judgment = N'')
  AND r.ReportID = (SELECT MAX(r2.ReportID) FROM [dbo].[ReceiveCase] r2 WHERE r2.FileNo = r.FileNo);
GO

ALTER PROCEDURE [dbo].[SP_ReceiveCase_Add]
(
	@FileNo int,
    @StatusType NVARCHAR(MAX),
    @Decision NVARCHAR(MAX),
    @ImplementingAuthority NVARCHAR(MAX),
	@JudgmentSource NVARCHAR(MAX),
	@StartDate DATETIME= NULL,
	@EndDate DATETIME= NULL,
	@Info1 NVARCHAR(MAX)= NULL,
	@Info2 NVARCHAR(MAX)= NULL,
	@Info3 NVARCHAR(MAX)= NULL,
	@Info4 NVARCHAR(MAX)= NULL,
	@Info5 NVARCHAR(MAX)= NULL,
	@Info6 NVARCHAR(MAX)= NULL,
	@Info7 NVARCHAR(MAX)= NULL,
	@CreatedBy NVARCHAR(MAX)= NULL,
    @CreatedDate DATETIME= NULL,
    @EditedBy NVARCHAR(MAX)= NULL,
    @EditDate DATETIME= NULL,
    @EditNote NVARCHAR(MAX)= NULL,
    @Status NVARCHAR(MAX)= NULL,
	@ApprovedBy NVARCHAR(MAX)= NULL,
    @ApproveDate DATETIME= NULL,
    @ApproveNotes NVARCHAR(MAX)= NULL,
    @Judgment NVARCHAR(MAX)= NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [ReceiveCase]
    (
		[FileNo], [StatusType], [Decision], [ImplementingAuthority], [JudgmentSource], [StartDate], [EndDate],
		[Info1], [Info2], [Info3], [Info4], [Info5], [Info6], [Info7],
        [CreatedBy], [CreatedDate], [EditedBy], [EditDate], [EditNote], [Status], [ApprovedBy], [ApproveDate], [ApproveNotes],
        [Judgment]
    )
    VALUES
    (
	@FileNo, @StatusType, @Decision, @ImplementingAuthority, @JudgmentSource, @StartDate, @EndDate,
	@Info1, @Info2, @Info3, @Info4, @Info5, @Info6, @Info7,
	@CreatedBy, @CreatedDate, @EditedBy, @EditDate, @EditNote, @Status, @ApprovedBy, @ApproveDate, @ApproveNotes,
    @Judgment
    );
END;
GO

ALTER PROCEDURE [dbo].[SP_ReceiveCase_Update]
(
	@ReportID int,
	@FileNo int,
	@StatusType NVARCHAR(MAX),
    @Decision NVARCHAR(MAX),
    @ImplementingAuthority NVARCHAR(MAX),
	@JudgmentSource  NVARCHAR(MAX),
	@StartDate DATETIME,
	@EndDate DATETIME,
	@Info1 NVARCHAR(MAX),
	@Info2 NVARCHAR(MAX),
	@Info3 NVARCHAR(MAX),
	@Info4 NVARCHAR(MAX),
	@Info5 NVARCHAR(MAX),
	@Info6 NVARCHAR(MAX),
	@Info7 NVARCHAR(MAX),
	@CreatedBy NVARCHAR(MAX),
    @CreatedDate DATETIME,
    @EditedBy NVARCHAR(MAX),
    @EditDate DATETIME,
    @EditNote NVARCHAR(MAX),
    @Status NVARCHAR(MAX),
	@ApprovedBy NVARCHAR(MAX),
    @ApproveDate DATETIME,
    @ApproveNotes NVARCHAR(MAX),
    @Judgment NVARCHAR(MAX) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [ReceiveCase]
    SET
		[FileNo] = @FileNo,
		[StatusType] = @StatusType,
        [Decision] = @Decision,
        [ImplementingAuthority] = @ImplementingAuthority,
		[JudgmentSource] = @JudgmentSource,
		[StartDate] = @StartDate,
        [EndDate] = @EndDate,
        [Info1] = @Info1,
		[Info2] = @Info2,
        [Info3] = @Info3,
        [Info4] = @Info4,
		[Info5] = @Info5,
        [Info6] = @Info6,
		[Info7] = @Info7,
        [CreatedBy]  = @CreatedBy,
		[CreatedDate] = @CreatedDate,
        [EditedBy] = @EditedBy,
        [EditDate] = @EditDate,
        [EditNote] = @EditNote,
        [Status] = @Status,
		[ApprovedBy] = @ApprovedBy,
		[ApproveDate] = @ApproveDate,
        [ApproveNotes] = @ApproveNotes,
        [Judgment] = @Judgment
    WHERE [ReportID] = @ReportID;
END;
GO

-- External API: «الحكم» now comes from the file's latest non-cancelled intake form
ALTER PROCEDURE [dbo].[SP_ConvictFile_GetByAuthority]
(
    @AuthorityPattern NVARCHAR(200),
    @UpdatedSince DATETIME = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.*,
           (SELECT TOP 1 r.Judgment FROM [dbo].[ReceiveCase] r
             WHERE r.FileNo = c.ReportID AND ISNULL(r.Status, N'') <> N'ملغي'
             ORDER BY r.ReportID DESC) AS ReceiveCaseJudgment
    FROM [dbo].[ConvictFile] c
    WHERE
        (
            EXISTS (SELECT 1 FROM [dbo].[ReceiveCase] r
                    WHERE r.FileNo = c.ReportID
                      AND r.ImplementingAuthority LIKE @AuthorityPattern
                      AND ISNULL(r.Status, N'') <> N'ملغي')
            OR EXISTS (SELECT 1 FROM [dbo].[CommunityService] s
                       WHERE s.FileNo = c.ReportID
                         AND s.CommunityServicePlaces LIKE @AuthorityPattern)
        )
        AND (@UpdatedSince IS NULL OR c.CreatedDate >= @UpdatedSince OR c.EditDate >= @UpdatedSince)
    ORDER BY c.ReportID;
END
GO
