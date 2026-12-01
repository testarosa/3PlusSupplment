IF COL_LENGTH('dbo.CrdrDetailTemplate', 'PerHbl') IS NULL
BEGIN
 ALTER TABLE dbo.CrdrDetailTemplate ADD PerHbl bit NOT NULL CONSTRAINT DF_CrdrDetailTemplate_PerHbl DEFAULT (0) WITH VALUES;
END;
SELECT name, TYPE_NAME(user_type_id) AS DataType, is_nullable FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CrdrDetailTemplate') AND name='PerHbl';
