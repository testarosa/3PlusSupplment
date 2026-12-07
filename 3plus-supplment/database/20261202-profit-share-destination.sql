IF DB_NAME() <> 'PlusSupplment'
BEGIN
 RAISERROR ('Run only on PlusSupplment.',16,1);
 RETURN;
END;
IF COL_LENGTH('dbo.CrdrDetailTemplate','IsProfitShareDestination') IS NULL
 ALTER TABLE dbo.CrdrDetailTemplate ADD IsProfitShareDestination bit NOT NULL CONSTRAINT DF_CrdrDetailTemplate_ProfitShareDestination DEFAULT (0) WITH VALUES;
