DELETE FROM [dbo].[MusteriDetay];

DELETE FROM [dbo].[Talepler];

DELETE FROM [dbo].[Kullanicilar];

DBCC CHECKIDENT ('[dbo].[Kullanicilar]', RESEED, 0);
