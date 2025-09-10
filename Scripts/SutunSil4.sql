SELECT name 
FROM sys.default_constraints 
WHERE parent_object_id = OBJECT_ID('dbo.Talep') AND COL_NAME(parent_object_id, parent_column_id) = 'Yanitlandi';
ALTER TABLE Talep DROP CONSTRAINT DF__Talep__Yanitland__5BE2A6F2;
ALTER TABLE Talep DROP COLUMN TemsilciYaniti, Yanitlandi;
SELECT COLUMN_NAME 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Talep';