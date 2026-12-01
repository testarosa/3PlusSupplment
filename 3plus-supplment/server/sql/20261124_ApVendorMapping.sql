USE [PLUSSupplment];
GO
SET XACT_ABORT ON;
IF OBJECT_ID(N'dbo.ApVendorMapping', N'U') IS NOT NULL
BEGIN
    RAISERROR('dbo.ApVendorMapping already exists; inspect before changing it.', 16, 1);
    RETURN;
END;
BEGIN TRANSACTION;
CREATE TABLE dbo.ApVendorMapping (
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ApVendorMapping PRIMARY KEY,
    VendorName nvarchar(255) NOT NULL,
    PlusVendorId int NULL,
    PlusVendorName nvarchar(255) NULL,
    DefaultBillingCode nvarchar(50) NULL,
    CONSTRAINT UQ_ApVendorMapping_VendorName UNIQUE (VendorName)
);
COMMIT TRANSACTION;
GO
