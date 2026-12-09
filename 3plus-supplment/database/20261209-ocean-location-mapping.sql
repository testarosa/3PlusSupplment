IF DB_NAME() <> 'PlusSupplment'
BEGIN
 RAISERROR ('Run only on PlusSupplment.',16,1);
 RETURN;
END;
IF OBJECT_ID('dbo.OceanLocationMapping','U') IS NULL
BEGIN
 CREATE TABLE dbo.OceanLocationMapping (
  Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OceanLocationMapping PRIMARY KEY,
  LocationType varchar(20) NOT NULL,
  SourceName nvarchar(250) NOT NULL,
  SourceKey nvarchar(250) NOT NULL,
  PlusPortId int NOT NULL,
  PlusPortCode nvarchar(100) NOT NULL,
  PlusPortName nvarchar(250) NOT NULL,
  Version int NOT NULL CONSTRAINT DF_OceanLocationMapping_Version DEFAULT(1),
  UpdatedBy varchar(10) NOT NULL,
  UpdatedAt datetime NOT NULL,
  CONSTRAINT UQ_OceanLocationMapping_Source UNIQUE(LocationType,SourceKey),
  CONSTRAINT CK_OceanLocationMapping_Type CHECK(LocationType IN ('loading','discharge','destination')),
  CONSTRAINT CK_OceanLocationMapping_Port CHECK(PlusPortId>0)
 );
END;
