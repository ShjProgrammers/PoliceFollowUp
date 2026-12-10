-- ConvictFile: add الاسم بالإنجليزي (NameEn) + PersonInquiry audit for MOI Emirates ID lookups.
-- Run AFTER 2026-10-20_ConvictFile_AddJudgmentGuardianEmail.sql. Safe to run more than once.
USE [PoliceFollowup];
GO

IF COL_LENGTH('dbo.ConvictFile', 'NameEn') IS NULL
    ALTER TABLE [dbo].[ConvictFile] ADD [NameEn] NVARCHAR(MAX) NULL;
GO

IF OBJECT_ID('dbo.PersonInquiry', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PersonInquiry]
    (
        [InquiryId]             INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [EmirateId]             NVARCHAR(50)  NULL,
        [UnifiedId]             NVARCHAR(50)  NULL,
        [NameAr]                NVARCHAR(400) NULL,
        [NameEn]                NVARCHAR(400) NULL,
        [MobileNo]              NVARCHAR(200) NULL,
        [CountryCode]           NVARCHAR(20)  NULL,
        [DateOfBirth]           DATE          NULL,
        [IsInsideCountry]       BIT           NULL,
        [EmiratesExpiryDate]    DATE          NULL,
        [RetrievedByUsername]   NVARCHAR(100) NULL,
        [RetrievedByFullName]   NVARCHAR(400) NULL,
        [RetrievedByDepartment] NVARCHAR(400) NULL,
        [RetrievedFromIp]       NVARCHAR(64)  NULL,
        [RetrievedAt]           DATETIME      NOT NULL CONSTRAINT DF_PersonInquiry_RetrievedAt DEFAULT (GETDATE())
    );
END
GO

IF OBJECT_ID('dbo.SP_PersonInquiry_Add', 'P') IS NULL
    EXEC('CREATE PROCEDURE [dbo].[SP_PersonInquiry_Add] AS RETURN 0');
GO

ALTER PROCEDURE [dbo].[SP_PersonInquiry_Add]
(
    @EmirateId NVARCHAR(50),
    @UnifiedId NVARCHAR(50),
    @NameAr NVARCHAR(400),
    @NameEn NVARCHAR(400),
    @MobileNo NVARCHAR(200),
    @CountryCode NVARCHAR(20),
    @DateOfBirth DATE,
    @IsInsideCountry BIT,
    @EmiratesExpiryDate DATE,
    @RetrievedByUsername NVARCHAR(100),
    @RetrievedByFullName NVARCHAR(400),
    @RetrievedByDepartment NVARCHAR(400),
    @RetrievedFromIp NVARCHAR(64)
)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO [dbo].[PersonInquiry]
        (EmirateId, UnifiedId, NameAr, NameEn, MobileNo, CountryCode, DateOfBirth, IsInsideCountry, EmiratesExpiryDate,
         RetrievedByUsername, RetrievedByFullName, RetrievedByDepartment, RetrievedFromIp)
    VALUES
        (@EmirateId, @UnifiedId, @NameAr, @NameEn, @MobileNo, @CountryCode, @DateOfBirth, @IsInsideCountry, @EmiratesExpiryDate,
         @RetrievedByUsername, @RetrievedByFullName, @RetrievedByDepartment, @RetrievedFromIp);
END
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
    @Email NVARCHAR(MAX) = NULL,
    @NameEn NVARCHAR(MAX) = NULL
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
        [Email],
        [NameEn]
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
    @Email,
    @NameEn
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
    @Email NVARCHAR(MAX) = NULL,
    @NameEn NVARCHAR(MAX) = NULL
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
        [Email] = @Email,
        [NameEn] = @NameEn
    WHERE [ReportID] = @ReportID;
END;
GO
