DELETE FROM [dbo].[MusteriDetay];

-- 3. Talepler tablosundaki verileri sil
DELETE FROM [dbo].[Talepler];

-- 4. Kullanicilar tablosundaki verileri sil
DELETE FROM [dbo].[Kullanicilar];

DBCC CHECKIDENT ('[dbo].[Kullanicilar]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[MusteriDetay]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Talepler]', RESEED, 0);