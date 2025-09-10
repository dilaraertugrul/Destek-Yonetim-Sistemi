DELETE FROM Talepler
WHERE KategoriId IN (
    SELECT Id FROM Kategoriler WHERE Ad IN ('Kredi Karti', 'Internet Bankaciligi', 'Banka Karti')
);


INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Mevduat Hesapları', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Krediler', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Yatırım ve Fonlar', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Sigortalar', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Döviz ve Dış Ticaret', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Ödemeler ve Faturalar', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Şube ve ATM Hizmetleri', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Müşteri Destek', NULL);

SELECT Id FROM Kategoriler WHERE Ad = 'Kredi Karti';

INSERT INTO Kategoriler (Ad, UstKategoriId)
VALUES ('Kart Başvurusu', 1);

INSERT INTO Kategoriler (Ad, UstKategoriId)
VALUES ('Kart İptali', 1);

SELECT Id, Ad FROM Kategoriler WHERE UstKategoriId IS NULL;

INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES
('Vadeli Mevduat', 1002),
('Vadesiz Mevduat', 1002),
('Mevduat Hesap Özeti', 1002);


INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES
('İhtiyaç Kredisi', 1003),
('Taşıt Kredisi', 1003),
('Konut Kredisi', 1003),
('Kredi Başvurusu', 1003);

INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES
('Hisse Senetleri', 1004),
('Yatırım Fonları', 1004),
('Tahviller', 1004),
('Emtia Yatırımları', 1004);

INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES
('Kasko Sigortası', 1005),
('Sağlık Sigortası', 1005),
('Konut Sigortası', 1005),
('Seyahat Sigortası', 1005);

INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES
('Döviz Alım-Satımı', 1006),
('Dış Ticaret Finansmanı', 1006),
('SWIFT İşlemleri', 1006);

INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES
('Fatura Ödeme', 1007),
('Kredi Kartı Ödeme', 1007),
('EFT ve Havale', 1007);

INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES
('Şube Bul', 1008),
('ATM Lokasyonları', 1008),
('Çalışma Saatleri', 1008);

INSERT INTO Kategoriler (Ad, UstKategoriId)
VALUES ('Kart İptali', 1009);

