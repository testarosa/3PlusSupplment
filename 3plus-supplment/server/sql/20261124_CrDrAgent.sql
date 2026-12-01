USE [PLUSSupplment];
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.CrDrAgent', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CrDrAgent (
        AgentName nvarchar(255) NOT NULL,
        PlusAgentId int NULL,
        PlusAgentName nvarchar(255) NULL
    );
END;
COMMIT TRANSACTION;
GO
