SELECT Id FROM Kategoriler WHERE Ad = 'Şube ve ATM Hizmetleri';
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('ATM Para Çekme/Yatırma Sorunları', 7);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('ATM Kart Yutması', 7);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Şube İşlem Süreleri Şikayeti', 7);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Şube Personel Şikayeti/Övgü', 7);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Yeni ATM Talebi', 7);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Gişe İşlem Problemi', 7);


SELECT Id FROM Kategoriler WHERE Ad = 'Müşteri Bilgi Güncelleme';
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Adres Güncelleme', 8);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Telefon Numarası Güncelleme', 8);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('E-posta Adresi Güncelleme', 8);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Kimlik Bilgileri Güncelleme', 8);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('İletişim Tercihleri', 8);


SELECT Id FROM Kategoriler WHERE Ad = 'Döviz ve Dış Ticaret İşlemleri';
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Döviz Alım/Satım Sorunları', 9);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Transfer Döviz İşlemleri', 9);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('İthalat/İhracat Finansmanı Bilgi Talebi', 9);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Akreditif İşlemleri', 9);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Gümrük İşlemleri Destek', 9);


SELECT Id FROM Kategoriler WHERE Ad = 'Teknik Destek ve Hata Bildirimi';
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Sistem Hatası Bildirimi', 10);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Uygulama Donması/Çökmesi', 10);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Yavaşlık Şikayeti', 10);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Erişim Sorunları (Web sitesi, Mobil Uygulama)', 10);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Güvenlik Açığı Bildirimi', 10);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Diğer Teknik Sorunlar', 10);




