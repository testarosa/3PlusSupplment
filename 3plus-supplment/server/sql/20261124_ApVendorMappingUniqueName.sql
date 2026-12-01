USE [PLUSSupplment];
GO
SET XACT_ABORT ON;
IF EXISTS (SELECT VendorName FROM dbo.ApVendorMapping GROUP BY VendorName HAVING COUNT(*) > 1)
BEGIN
    RAISERROR('Duplicate vendor names exist. Resolve their mappings before adding uniqueness.', 16, 1);
    RETURN;
END;
IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id = OBJECT_ID(N'dbo.ApVendorMapping') AND name = N'UQ_ApVendorMapping_VendorName')
    ALTER TABLE dbo.ApVendorMapping ADD CONSTRAINT UQ_ApVendorMapping_VendorName UNIQUE (VendorName);
GO
