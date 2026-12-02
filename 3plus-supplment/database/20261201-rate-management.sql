SET XACT_ABORT ON;
IF DB_NAME() <> N'PlusSupplment' BEGIN RAISERROR ('Run only on PlusSupplment.',16,1); RETURN; END;
BEGIN TRANSACTION;
IF OBJECT_ID('dbo.RateCard') IS NULL
BEGIN
CREATE TABLE dbo.RateCard (
 Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_RateCard PRIMARY KEY,
 Customer nvarchar(255) NOT NULL, Destination nvarchar(500) NOT NULL, Via nvarchar(255) NOT NULL,
 Equipment nvarchar(80) NOT NULL, Currency char(3) NOT NULL,
 EffectiveFrom date NULL, EffectiveTo date NULL,
 Status varchar(12) NOT NULL CONSTRAINT DF_RateCard_Status DEFAULT 'Draft',
 Notes nvarchar(4000) NOT NULL, SourceFile nvarchar(255) NOT NULL, SourceSheet nvarchar(255) NOT NULL,
 SourceKey varchar(64) NULL, SourceDateText nvarchar(1000) NOT NULL,
 Warnings nvarchar(4000) NOT NULL, SourceTotal nvarchar(1000) NOT NULL,
 Revision int NOT NULL CONSTRAINT DF_RateCard_Revision DEFAULT 1,
 CreatedBy nvarchar(100) NOT NULL, UpdatedBy nvarchar(100) NOT NULL,
 CreatedAt datetime2 NOT NULL CONSTRAINT DF_RateCard_CreatedAt DEFAULT SYSUTCDATETIME(),
 UpdatedAt datetime2 NOT NULL CONSTRAINT DF_RateCard_UpdatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT CK_RateCard_Status CHECK(Status IN ('Draft','Published','Archived')),
 CONSTRAINT CK_RateCard_Dates CHECK(EffectiveFrom IS NULL OR EffectiveTo IS NULL OR EffectiveTo>=EffectiveFrom)
);
CREATE UNIQUE INDEX UX_RateCard_SourceKey ON dbo.RateCard(SourceKey) WHERE SourceKey IS NOT NULL;
CREATE INDEX IX_RateCard_Search ON dbo.RateCard(Status,EffectiveFrom,EffectiveTo);
END;
IF OBJECT_ID('dbo.RateCharge') IS NULL
BEGIN
CREATE TABLE dbo.RateCharge (
 Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_RateCharge PRIMARY KEY,
 RateCardId int NOT NULL CONSTRAINT FK_RateCharge_Card REFERENCES dbo.RateCard(Id),
 SortOrder int NOT NULL, Category nvarchar(255) NOT NULL, Description nvarchar(500) NOT NULL,
 BillingUnit nvarchar(255) NOT NULL, ValueKind varchar(20) NOT NULL, Amount decimal(19,4) NULL,
 SourceValue nvarchar(1000) NOT NULL, SourceCell nvarchar(30) NOT NULL,
 Conditional bit NOT NULL, Notes nvarchar(2000) NOT NULL,
 CONSTRAINT CK_RateCharge_Kind CHECK(ValueKind IN ('Fixed','AtCost','NotApplicable','Included','Unspecified','Text')),
 CONSTRAINT CK_RateCharge_Amount CHECK((ValueKind='Fixed' AND Amount IS NOT NULL) OR (ValueKind<>'Fixed' AND Amount IS NULL))
);
CREATE INDEX IX_RateCharge_Card ON dbo.RateCharge(RateCardId,SortOrder);
END;
IF OBJECT_ID('dbo.RateAudit') IS NULL
BEGIN
CREATE TABLE dbo.RateAudit (
 Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_RateAudit PRIMARY KEY,
 RateCardId int NOT NULL CONSTRAINT FK_RateAudit_Card REFERENCES dbo.RateCard(Id),
 Revision int NOT NULL, Action varchar(20) NOT NULL, Operator nvarchar(100) NOT NULL,
 OccurredAt datetime2 NOT NULL CONSTRAINT DF_RateAudit_Date DEFAULT SYSUTCDATETIME(),
 Snapshot nvarchar(max) NOT NULL
);
CREATE UNIQUE INDEX UX_RateAudit_Revision ON dbo.RateAudit(RateCardId,Revision);
END;
COMMIT;
