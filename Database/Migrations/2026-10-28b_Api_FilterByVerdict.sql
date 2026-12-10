-- External API: a student is returned only when an intake form (استقبال حالة, not cancelled) has
--   جهة التنفيذ = the Foundation  AND  الحكم = @Verdict (e.g. «حفظ القرآن»).
-- Run AFTER 2026-10-27b_ReceiveCase_Judgment.sql. Safe to run more than once.
USE [PoliceFollowup];
GO

ALTER PROCEDURE [dbo].[SP_ConvictFile_GetByAuthority]
(
    @AuthorityPattern NVARCHAR(200),
    @UpdatedSince DATETIME = NULL,
    @Verdict NVARCHAR(400) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.*,
           (SELECT TOP 1 r.Judgment FROM [dbo].[ReceiveCase] r
             WHERE r.FileNo = c.ReportID
               AND ISNULL(r.Status, N'') <> N'ملغي'
               AND r.ImplementingAuthority LIKE @AuthorityPattern
             ORDER BY r.ReportID DESC) AS ReceiveCaseJudgment
    FROM [dbo].[ConvictFile] c
    WHERE EXISTS (SELECT 1 FROM [dbo].[ReceiveCase] r
                  WHERE r.FileNo = c.ReportID
                    AND ISNULL(r.Status, N'') <> N'ملغي'
                    AND r.ImplementingAuthority LIKE @AuthorityPattern
                    AND (@Verdict IS NULL OR LTRIM(RTRIM(r.Judgment)) = @Verdict))
      AND (@UpdatedSince IS NULL OR c.CreatedDate >= @UpdatedSince OR c.EditDate >= @UpdatedSince)
    ORDER BY c.ReportID;
END
GO
