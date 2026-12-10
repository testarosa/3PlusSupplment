IF DB_NAME() <> 'PlusSupplment'
BEGIN
 RAISERROR ('Run only on PlusSupplment.',16,1);
 RETURN;
END;
IF OBJECT_ID('dbo.OceanCompanyMapping','U') IS NULL
BEGIN
 RAISERROR ('Create OceanCompanyMapping before extending its roles.',16,1);
 RETURN;
END;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID('dbo.CK_OceanCompanyMapping_Type','C') IS NOT NULL
 ALTER TABLE dbo.OceanCompanyMapping DROP CONSTRAINT CK_OceanCompanyMapping_Type;
ALTER TABLE dbo.OceanCompanyMapping WITH CHECK ADD CONSTRAINT CK_OceanCompanyMapping_Type
 CHECK(CompanyType IN ('agent','carrier','customer','shipper','consignee','notify','broker'));
COMMIT TRANSACTION;
