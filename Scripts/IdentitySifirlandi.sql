-- Önce bağımlı tabloları silin (eğer varsa)
DELETE FROM Talepler; -- Talepler, Kullanicilar ve Kategoriler'e bağlı olabilir.
DELETE FROM MusteriDetay; -- MusteriDetay, Kullanicilar'a bağlı olabilir.

-- Sonra ana tabloları silin
DELETE FROM Kullanicilar;
DELETE FROM Kategoriler;

-- IDENTITY değerlerini sıfırlama (0, bir sonraki değerin 1 olmasını sağlar)
DBCC CHECKIDENT ('Kullanicilar', RESEED, 0);
DBCC CHECKIDENT ('Talepler', RESEED, 0);
DBCC CHECKIDENT ('Kategoriler', RESEED, 0);
DBCC CHECKIDENT ('MusteriDetay', RESEED, 0);