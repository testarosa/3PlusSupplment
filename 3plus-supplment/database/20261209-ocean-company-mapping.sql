IF DB_NAME() <> 'PlusSupplment'
BEGIN
 RAISERROR ('Run only on PlusSupplment.',16,1);
 RETURN;
END;
IF OBJECT_ID('dbo.OceanCompanyMapping','U') IS NULL
BEGIN
 CREATE TABLE dbo.OceanCompanyMapping (
  Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OceanCompanyMapping PRIMARY KEY,
  CompanyType varchar(20) NOT NULL,
  SourceName nvarchar(250) NOT NULL,
  SourceKey nvarchar(250) NOT NULL,
  PlusCompanyId int NOT NULL,
  PlusCompanyFullName nvarchar(500) NOT NULL,
  PlusCompanyName nvarchar(250) NOT NULL,
  Version int NOT NULL CONSTRAINT DF_OceanCompanyMapping_Version DEFAULT(1),
  UpdatedBy varchar(10) NOT NULL,
  UpdatedAt datetime NOT NULL,
  CONSTRAINT UQ_OceanCompanyMapping_Source UNIQUE(CompanyType,SourceKey),
  CONSTRAINT CK_OceanCompanyMapping_Type CHECK(CompanyType IN ('agent','carrier')),
  CONSTRAINT CK_OceanCompanyMapping_Port CHECK(PlusCompanyId>0)
 );
END;
