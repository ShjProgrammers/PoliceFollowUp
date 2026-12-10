-- Master.Verdict: code table for «الحكم» on ConvictFile (managed from إدارة الرموز)
-- Safe to run more than once.
USE [PoliceFollowup];
GO

IF OBJECT_ID('Master.Verdict', 'U') IS NULL
BEGIN
    CREATE TABLE [Master].[Verdict]
    (
        [VerdictId]   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [VerdictName] NVARCHAR(MAX) NULL
    );
END
GO

IF OBJECT_ID('Master.SP_Verdict_GetList', 'P') IS NULL
    EXEC('CREATE PROCEDURE [Master].[SP_Verdict_GetList] AS RETURN 0');
GO

ALTER PROCEDURE [Master].[SP_Verdict_GetList]
AS
BEGIN
    SELECT * FROM [Master].[Verdict];
END
GO

IF OBJECT_ID('Master.SP_Verdict_GetById', 'P') IS NULL
    EXEC('CREATE PROCEDURE [Master].[SP_Verdict_GetById] AS RETURN 0');
GO

ALTER PROCEDURE [Master].[SP_Verdict_GetById](
    @VerdictId INT
)
AS
BEGIN
    SELECT * FROM [Master].[Verdict]
    WHERE VerdictId = @VerdictId;
END
GO

IF OBJECT_ID('Master.SP_Verdict_Add', 'P') IS NULL
    EXEC('CREATE PROCEDURE [Master].[SP_Verdict_Add] AS RETURN 0');
GO

ALTER PROCEDURE [Master].[SP_Verdict_Add](
    @VerdictName NVARCHAR(MAX)
)
AS
BEGIN
    INSERT INTO [Master].[Verdict] (VerdictName)
    VALUES (@VerdictName);
END
GO

IF OBJECT_ID('Master.SP_Verdict_Update', 'P') IS NULL
    EXEC('CREATE PROCEDURE [Master].[SP_Verdict_Update] AS RETURN 0');
GO

ALTER PROCEDURE [Master].[SP_Verdict_Update](
    @VerdictId INT,
    @VerdictName NVARCHAR(MAX)
)
AS
BEGIN
    UPDATE [Master].[Verdict]
    SET VerdictName = @VerdictName
    WHERE VerdictId = @VerdictId;
END
GO

IF OBJECT_ID('Master.SP_Verdict_Delete', 'P') IS NULL
    EXEC('CREATE PROCEDURE [Master].[SP_Verdict_Delete] AS RETURN 0');
GO

ALTER PROCEDURE [Master].[SP_Verdict_Delete](
    @VerdictId INT
)
AS
BEGIN
    DELETE FROM [Master].[Verdict]
    WHERE VerdictId = @VerdictId;
END
GO
