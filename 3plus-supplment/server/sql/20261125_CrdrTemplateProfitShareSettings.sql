IF COL_LENGTH('dbo.CrdrHeaderTemplate','ProfitShareMode') IS NULL
 ALTER TABLE dbo.CrdrHeaderTemplate ADD ProfitShareMode nvarchar(10) NULL;
IF COL_LENGTH('dbo.CrdrHeaderTemplate','ProfitShareValue') IS NULL
 ALTER TABLE dbo.CrdrHeaderTemplate ADD ProfitShareValue decimal(18,2) NULL;
SELECT name,TYPE_NAME(user_type_id) AS DataType FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CrdrHeaderTemplate') AND name IN ('ProfitShareMode','ProfitShareValue');
