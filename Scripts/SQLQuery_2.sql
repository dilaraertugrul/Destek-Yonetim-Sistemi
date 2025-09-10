ALTER TABLE Talep DROP COLUMN TemsilYaniti;
SELECT COLUMN_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Talep';
ALTER TABLE Talep
DROP COLUMN TemsilYaniti, Yanitlandi;
SELECT COLUMN_NAME 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Talep';
ALTER TABLE Talep
DROP COLUMN TemsilciYaniti, Yanitlandi;
ALTER TABLE Talep
DROP COLUMN TemsilciYaniti;
SELECT name
FROM sys.default_constraints
WHERE parent_object_id = OBJECT_ID('Talep')
  AND parent_column_id = (
    SELECT column_id FROM sys.columns
    WHERE object_id = OBJECT_ID('Talep') AND name = 'Yanitlandi'
);
ALTER TABLE Talep
DROP CONSTRAINT DF__Talep__Yanitland__5AEE82B9;
ALTER TABLE Talep
DROP COLUMN Yanitlandi;
ALTER TABLE Talep
ADD TemsilciYaniti NVARCHAR(MAX) NULL,
    Yanitlandi BIT NOT NULL DEFAULT 0;
    