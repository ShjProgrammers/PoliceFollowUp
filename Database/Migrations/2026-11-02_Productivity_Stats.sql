-- Productivity page (إنتاجية المستخدمين): every create / edit / approve, per user, activity and month. Safe to run more than once.
-- Users are identified by the employee name saved in CreatedBy / EditedBy / ApprovedBy.
-- 'Admin' rows are the migrated legacy data and are left out.
USE [PoliceFollowup];
GO

IF OBJECT_ID('dbo.SP_Productivity_Stats', 'P') IS NULL
    EXEC('CREATE PROCEDURE [dbo].[SP_Productivity_Stats] AS RETURN 0');
GO

ALTER PROCEDURE [dbo].[SP_Productivity_Stats]
    @From DATE = NULL,
    @To   DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH a AS (
        -- created records
        SELECT CreatedBy AS u, 'convictFile' AS k, CreatedDate AS d FROM ConvictFile
        UNION ALL SELECT CreatedBy, 'receiveCase', CreatedDate FROM ReceiveCase
        UNION ALL SELECT CreatedBy, 'em', CreatedDate FROM ElectronicMonitoring
        UNION ALL SELECT CreatedBy, 'cs', CreatedDate FROM CommunityService
        UNION ALL SELECT CreatedBy, 'visit', CreatedDate FROM Visit
        UNION ALL SELECT CreatedBy, 'finalReport', CreatedDate FROM FinalReports
        UNION ALL SELECT CreatedBy, 'pledge', CreatedDate FROM PledgeHandcuff
        UNION ALL SELECT CreatedBy, 'pledge', CreatedDate FROM CommunityServicePledge
        UNION ALL SELECT CreatedBy, 'attachment', CreatedDate FROM Attachment
        -- edits (each record keeps its last editor)
        UNION ALL SELECT EditedBy, 'edit', EditDate FROM ConvictFile
        UNION ALL SELECT EditedBy, 'edit', EditDate FROM ReceiveCase
        UNION ALL SELECT EditedBy, 'edit', EditDate FROM ElectronicMonitoring
        UNION ALL SELECT EditedBy, 'edit', EditDate FROM CommunityService
        UNION ALL SELECT EditedBy, 'edit', EditDate FROM Visit
        UNION ALL SELECT EditedBy, 'edit', EditDate FROM FinalReports
        UNION ALL SELECT EditedBy, 'edit', EditDate FROM PledgeHandcuff
        UNION ALL SELECT EditedBy, 'edit', EditDate FROM CommunityServicePledge
        UNION ALL SELECT EditedBy, 'edit', EditDate FROM Attachment
        -- approvals (migrated rows, CreatedBy = 'Admin', hold status text in ApprovedBy, so they are skipped)
        UNION ALL SELECT ApprovedBy, 'approve', ApproveDate FROM ConvictFile WHERE ISNULL(CreatedBy, N'') <> N'Admin'
        UNION ALL SELECT ApprovedBy, 'approve', ApproveDate FROM ReceiveCase
        UNION ALL SELECT ApprovedBy, 'approve', ApproveDate FROM ElectronicMonitoring WHERE ISNULL(CreatedBy, N'') <> N'Admin'
        UNION ALL SELECT ApprovedBy, 'approve', ApproveDate FROM CommunityService WHERE ISNULL(CreatedBy, N'') <> N'Admin'
        UNION ALL SELECT ApprovedBy, 'approve', ApproveDate FROM Visit
        UNION ALL SELECT ApprovedBy, 'approve', ApproveDate FROM FinalReports
        UNION ALL SELECT ApprovedBy, 'approve', ApproveDate FROM PledgeHandcuff
        UNION ALL SELECT ApprovedBy, 'approve', ApproveDate FROM CommunityServicePledge
        UNION ALL SELECT ApprovedBy, 'approve', ApproveDate FROM Attachment
    ), f AS (
        SELECT LTRIM(RTRIM(u)) AS u, k, d FROM a
        WHERE d IS NOT NULL
          AND LTRIM(RTRIM(ISNULL(u, N''))) NOT IN (N'', N'Admin')
          AND (@From IS NULL OR d >= @From)
          AND (@To IS NULL OR d < DATEADD(DAY, 1, @To))
    )
    SELECT u AS UserName, k AS Activity, CONVERT(CHAR(7), d, 126) AS Ym, COUNT(*) AS Cnt, MAX(d) AS LastDate
    FROM f
    GROUP BY u, k, CONVERT(CHAR(7), d, 126);
END
GO
