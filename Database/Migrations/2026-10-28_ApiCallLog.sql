-- Audit log of every call to the external API (Quran Foundation). Safe to run more than once.
USE [PoliceFollowup];
GO

IF OBJECT_ID('dbo.ApiCallLog', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ApiCallLog]
    (
        [LogId]      INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [CalledAt]   DATETIME       NOT NULL CONSTRAINT DF_ApiCallLog_CalledAt DEFAULT (GETDATE()),
        [Consumer]   NVARCHAR(100)  NULL,
        [ClientIp]   NVARCHAR(64)   NULL,
        [Method]     NVARCHAR(10)   NULL,
        [Path]       NVARCHAR(400)  NULL,
        [StatusCode] INT            NULL,
        [Outcome]    NVARCHAR(100)  NULL
    );
    CREATE INDEX IX_ApiCallLog_CalledAt ON [dbo].[ApiCallLog] ([CalledAt]);
END
GO

IF OBJECT_ID('dbo.SP_ApiCallLog_Add', 'P') IS NULL
    EXEC('CREATE PROCEDURE [dbo].[SP_ApiCallLog_Add] AS RETURN 0');
GO

ALTER PROCEDURE [dbo].[SP_ApiCallLog_Add]
(
    @Consumer NVARCHAR(100),
    @ClientIp NVARCHAR(64),
    @Method NVARCHAR(10),
    @Path NVARCHAR(400),
    @StatusCode INT,
    @Outcome NVARCHAR(100)
)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO [dbo].[ApiCallLog] (Consumer, ClientIp, Method, Path, StatusCode, Outcome)
    VALUES (@Consumer, @ClientIp, @Method, LEFT(@Path, 400), @StatusCode, @Outcome);
END
GO
