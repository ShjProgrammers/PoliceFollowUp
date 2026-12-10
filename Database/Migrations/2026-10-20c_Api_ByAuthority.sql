-- External API: convict files (and their attachments) assigned to an implementing authority (جهة التنفيذ).
-- A file matches when its ReceiveCase (not cancelled) or CommunityService record names the authority.
-- @AuthorityPattern is a LIKE pattern, e.g. N'%للقر_ن%' for مؤسسة الشارقة للقرآن الكريم والسنة النبوية.
-- Safe to run more than once.
USE [PoliceFollowup];
GO

IF OBJECT_ID('dbo.SP_ConvictFile_GetByAuthority', 'P') IS NULL
    EXEC('CREATE PROCEDURE [dbo].[SP_ConvictFile_GetByAuthority] AS RETURN 0');
GO

ALTER PROCEDURE [dbo].[SP_ConvictFile_GetByAuthority]
(
    @AuthorityPattern NVARCHAR(200),
    @UpdatedSince DATETIME = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.*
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

IF OBJECT_ID('dbo.SP_Attachment_GetByAuthority', 'P') IS NULL
    EXEC('CREATE PROCEDURE [dbo].[SP_Attachment_GetByAuthority] AS RETURN 0');
GO

ALTER PROCEDURE [dbo].[SP_Attachment_GetByAuthority]
(
    @AuthorityPattern NVARCHAR(200)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.AttachmentID, a.FileNo, a.AttachmentName, a.Attachments
    FROM [dbo].[Attachment] a
    WHERE a.Attachments IS NOT NULL AND a.Attachments <> N''
      AND (
            EXISTS (SELECT 1 FROM [dbo].[ReceiveCase] r
                    WHERE r.FileNo = a.FileNo
                      AND r.ImplementingAuthority LIKE @AuthorityPattern
                      AND ISNULL(r.Status, N'') <> N'ملغي')
            OR EXISTS (SELECT 1 FROM [dbo].[CommunityService] s
                       WHERE s.FileNo = a.FileNo
                         AND s.CommunityServicePlaces LIKE @AuthorityPattern)
          );
END
GO
