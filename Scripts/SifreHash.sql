DELETE FROM [dbo].[Talepler];
DELETE FROM [dbo].[Kullanicilar];

-- Sifre sütununu SifreHash olarak yeniden adlandır ve boyutunu değiştir
EXEC sp_rename 'Kullanicilar.Sifre', 'SifreHash', 'COLUMN';
ALTER TABLE Kullanicilar ALTER COLUMN SifreHash NVARCHAR(100) NOT NULL;

-- SifreTuzu sütununu ekle
ALTER TABLE Kullanicilar ADD SifreTuzu NVARCHAR(100) NOT NULL DEFAULT '';