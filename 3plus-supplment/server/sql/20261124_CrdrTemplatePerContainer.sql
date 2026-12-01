-- Run against PLUSSupplment before deploying the template API.
IF COL_LENGTH('dbo.CrdrDetailTemplate', 'PerContainer') IS NULL
BEGIN
    ALTER TABLE dbo.CrdrDetailTemplate ADD PerContainer bit NOT NULL
        CONSTRAINT DF_CrdrDetailTemplate_PerContainer DEFAULT (0) WITH VALUES;
END;
SELECT c.name, TYPE_NAME(c.user_type_id) AS DataType, c.is_nullable
FROM sys.columns c WHERE c.object_id = OBJECT_ID('dbo.CrdrDetailTemplate') AND c.name = 'PerContainer';
