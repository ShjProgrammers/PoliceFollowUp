-- ConvictFile: add الحكم، اسم ولي الامر، رقم ولي الامر، البريد الالكتروني
-- Safe to run more than once. New SP parameters default to NULL so older callers keep working.
USE [PoliceFollowup];
GO

IF COL_LENGTH('dbo.ConvictFile', 'Judgment') IS NULL
    ALTER TABLE [dbo].[ConvictFile] ADD [Judgment] NVARCHAR(MAX) NULL;
IF COL_LENGTH('dbo.ConvictFile', 'GuardianName') IS NULL
    ALTER TABLE [dbo].[ConvictFile] ADD [GuardianName] NVARCHAR(MAX) NULL;
IF COL_LENGTH('dbo.ConvictFile', 'GuardianPhone') IS NULL
    ALTER TABLE [dbo].[ConvictFile] ADD [GuardianPhone] NVARCHAR(MAX) NULL;
IF COL_LENGTH('dbo.ConvictFile', 'Email') IS NULL
    ALTER TABLE [dbo].[ConvictFile] ADD [Email] NVARCHAR(MAX) NULL;
GO

ALTER PROCEDURE [dbo].[SP_ConvictFile_Add]
(
	@Name NVARCHAR(MAX),
	@FakeName NVARCHAR(MAX),
	@Gender NVARCHAR(MAX),
    @Nationality NVARCHAR(MAX),
    @BirthDate DATETIME,
    @Age int,
	@EducationalLevel NVARCHAR(MAX),
	@Disability NVARCHAR(MAX),
    @MaritalStatus NVARCHAR(MAX),
    @Profession NVARCHAR(MAX),
    @Residence NVARCHAR(MAX),
	@UnifiedNo NVARCHAR(MAX),
    @EmiratesID NVARCHAR(MAX),
	@Phone NVARCHAR(MAX),
    @Notes NVARCHAR(MAX),
	@Attachments NVARCHAR(MAX),
	@CreatedBy NVARCHAR(MAX),
    @CreatedDate DATETIME,
    @EditedBy NVARCHAR(MAX),
    @EditDate DATETIME,
    @EditNote NVARCHAR(MAX),
    @Status NVARCHAR(MAX),
	@ApprovedBy NVARCHAR(MAX),
    @ApproveDate DATETIME,
    @ApproveNotes NVARCHAR(MAX),
    @Judgment NVARCHAR(MAX) = NULL,
    @GuardianName NVARCHAR(MAX) = NULL,
    @GuardianPhone NVARCHAR(MAX) = NULL,
    @Email NVARCHAR(MAX) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [ConvictFile]
    (
        [Name],
		[FakeName],
		[Gender],
        [Nationality],
        [BirthDate],
        [Age],
		[EducationalLevel],
        [Disability],
        [MaritalStatus],
        [Profession],
		[Residence],
		[UnifiedNo],
		[EmiratesID],
		[Phone],
		[Notes],
        [Attachments],
        [CreatedBy],
		[CreatedDate],
        [EditedBy],
        [EditDate],
        [EditNote],
        [Status],
		[ApprovedBy],
		[ApproveDate],
        [ApproveNotes],
        [Judgment],
        [GuardianName],
        [GuardianPhone],
        [Email]
    )
    VALUES
    (
    @Name,
	@FakeName,
	@Gender,
    @Nationality,
    @BirthDate,
    @Age,
	@EducationalLevel,
    @Disability,
    @MaritalStatus,
    @Profession,
    @Residence,
	@UnifiedNo,
    @EmiratesID,
	@Phone,
    @Notes,
	@Attachments,
	@CreatedBy,
    @CreatedDate ,
    @EditedBy,
    @EditDate,
    @EditNote,
    @Status,
	@ApprovedBy,
    @ApproveDate,
    @ApproveNotes,
    @Judgment,
    @GuardianName,
    @GuardianPhone,
    @Email
    );
END;
GO

ALTER PROCEDURE [dbo].[SP_ConvictFile_Update]
(
	@ReportID int,
    @Name NVARCHAR(MAX),
	@FakeName NVARCHAR(MAX),
	@Gender NVARCHAR(MAX),
    @Nationality NVARCHAR(MAX),
    @BirthDate DATETIME,
    @Age int,
	@EducationalLevel NVARCHAR(MAX),
	@Disability NVARCHAR(MAX),
    @MaritalStatus NVARCHAR(MAX),
    @Profession NVARCHAR(MAX),
    @Residence NVARCHAR(MAX),
	@UnifiedNo NVARCHAR(MAX),
    @EmiratesID NVARCHAR(MAX),
    @Phone NVARCHAR(MAX),
	@Notes NVARCHAR(MAX),
    @Attachments NVARCHAR(MAX),
	@CreatedBy NVARCHAR(MAX),
    @CreatedDate DATETIME,
    @EditedBy NVARCHAR(MAX),
    @EditDate DATETIME,
    @EditNote NVARCHAR(MAX),
    @Status NVARCHAR(MAX),
	@ApprovedBy NVARCHAR(MAX),
    @ApproveDate DATETIME,
    @ApproveNotes NVARCHAR(MAX),
    @Judgment NVARCHAR(MAX) = NULL,
    @GuardianName NVARCHAR(MAX) = NULL,
    @GuardianPhone NVARCHAR(MAX) = NULL,
    @Email NVARCHAR(MAX) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [ConvictFile]
    SET
        [Name] = @Name,
		[FakeName] = @FakeName,
		[Gender] = @Gender,
        [Nationality] = @Nationality,
        [BirthDate] = @BirthDate,
        [Age] = @Age,
		[EducationalLevel] = @EducationalLevel,
        [Disability] = @Disability,
        [MaritalStatus] = @MaritalStatus,
        [Profession] = @Profession,
		[Residence] = @Residence,
		[UnifiedNo] = @UnifiedNo,
		[EmiratesID] = @EmiratesID,
		[Phone] = @Phone,
		[Notes] = @Notes,
        [Attachments] = @Attachments,
        [CreatedBy]  = @CreatedBy,
		[CreatedDate] = @CreatedDate,
        [EditedBy] = @EditedBy,
        [EditDate] = @EditDate,
        [EditNote] = @EditNote,
        [Status] = @Status,
		[ApprovedBy] = @ApprovedBy,
		[ApproveDate] = @ApproveDate,
        [ApproveNotes] = @ApproveNotes,
        [Judgment] = @Judgment,
        [GuardianName] = @GuardianName,
        [GuardianPhone] = @GuardianPhone,
        [Email] = @Email
    WHERE [ReportID] = @ReportID;
END;
GO
