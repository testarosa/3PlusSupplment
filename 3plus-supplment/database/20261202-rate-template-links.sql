SET XACT_ABORT ON;
IF DB_NAME() <> N'PlusSupplment' BEGIN RAISERROR ('Run only on PlusSupplment.',16,1); RETURN; END;
BEGIN TRANSACTION;
IF COL_LENGTH('dbo.RateCard','MatchKey') IS NULL ALTER TABLE dbo.RateCard ADD MatchKey varchar(64) NULL;
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.RateCard') AND name='IX_RateCard_MatchKey') CREATE INDEX IX_RateCard_MatchKey ON dbo.RateCard(MatchKey);
IF OBJECT_ID('dbo.RateTemplateLink') IS NULL
BEGIN
 CREATE TABLE dbo.RateTemplateLink(Id int IDENTITY PRIMARY KEY,RateCardId int NOT NULL REFERENCES dbo.RateCard(Id),TemplateId int NOT NULL,RateRevision int NOT NULL,TemplateVersion varchar(64) NOT NULL,IsCurrent bit NOT NULL,AppliedBy nvarchar(100) NOT NULL,AppliedAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME());
 CREATE UNIQUE INDEX UX_RateTemplateLink ON dbo.RateTemplateLink(RateCardId,TemplateId);
 CREATE UNIQUE INDEX UX_RateTemplateCurrent ON dbo.RateTemplateLink(TemplateId) WHERE IsCurrent=1;
END;
IF OBJECT_ID('dbo.RateTemplateAudit') IS NULL
BEGIN
 CREATE TABLE dbo.RateTemplateAudit(Id int IDENTITY PRIMARY KEY,OperationId uniqueidentifier NOT NULL,RequestHash varchar(64) NOT NULL,RateCardId int NOT NULL REFERENCES dbo.RateCard(Id),RateRevision int NOT NULL,TemplateId int NOT NULL,Operator nvarchar(100) NOT NULL,OccurredAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),BeforeSnapshot nvarchar(max) NULL,AfterSnapshot nvarchar(max) NOT NULL,Result nvarchar(max) NOT NULL);
 CREATE UNIQUE INDEX UX_RateTemplateOperation ON dbo.RateTemplateAudit(OperationId);
END;
COMMIT;
