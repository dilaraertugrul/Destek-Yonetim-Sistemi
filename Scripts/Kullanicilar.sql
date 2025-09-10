DELETE FROM Talepler;
DELETE FROM Kullanicilar;
DBCC CHECKIDENT ('Talepler', RESEED, 0);
DBCC CHECKIDENT ('Kullanicilar', RESEED, 0);

SELECT COUNT(*) FROM Talepler;
SELECT COUNT(*) FROM Kullanicilar;

DBCC CHECKIDENT ('Talepler', RESEED, 0);
DBCC CHECKIDENT ('Kullanicilar', RESEED, 0);

INSERT INTO Kullanicilar (TcNo, Sifre, KullaniciTipi)
VALUES ('12345678900', '1234', 'Bireysel');

INSERT INTO Kullanicilar (TcNo, Sifre, KullaniciTipi)
VALUES
('23908745760', '2345', 'Bireysel'),
('23456789012', '5678', 'Bireysel'),
('34567890123', '8900', 'Kurumsal'),
('45678901234', '1223', 'Kurumsal');


INSERT INTO Kullanicilar (TcNo, Sifre, KullaniciTipi)
VALUES
('10000000001', '1234', 'Bireysel'),
('10000000002', '5648', 'Bireysel'),
('10000000003', '9012', 'Bireysel'),
('10000000004', '3456', 'Bireysel'),
('10000000005', '7890', 'Bireysel'),
('20000000001', '4321', 'Kurumsal'),
('20000000002', '8765', 'Kurumsal'),
('20000000003', '2109', 'Kurumsal'),
('20000000004', '6543', 'Kurumsal'),
('20000000005', '0987', 'Kurumsal');
SELECT * FROM Kullanicilar;


SELECT Id, TcNo, KullaniciTipi FROM Kullanicilar;
