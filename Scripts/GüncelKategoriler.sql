INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Hesap İşlemleri', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Krediler ve Kredi Kartları', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Para Transferleri ve Ödemeler', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Dijital Bankacılık Hizmetleri', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Yatırım ve Fon İşlemleri', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Sigorta ve Emeklilik', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Şube ve ATM Hizmetleri', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Müşteri Bilgi Güncelleme', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Döviz ve Dış Ticaret İşlemleri', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Teknik Destek ve Hata Bildirimi', NULL);


SELECT Id FROM Kategoriler WHERE Ad = 'Hesap İşlemleri'
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Hesap Açma/Kapatma', 1);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Vadesiz Mevduat Hesabı Sorunları', 1);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Vadeli Mevduat Hesabı Sorunları', 1);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Hesap Bakiyesi Sorgulama', 1);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Hesap Hareketleri Sorgulama', 1);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Bloke Kaldırma Talebi', 1);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('IBAN Sorgulama/Değişiklik', 1);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Haciz/Bloke Sorgulama', 1);

SELECT Id FROM Kategoriler WHERE Ad = 'Krediler ve Kredi Kartları';
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Kredi Başvurusu Durumu', 2);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Kredi Başvurusu İptali', 2);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Kredi Ödeme Sorunları', 2);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Kredi Kartı Başvurusu', 2);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Kredi Kartı Limit Artırımı/Azaltımı', 2);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Kredi Kartı Harcama İtirazı', 2);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Kredi Kartı Bloke/İptal', 2);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Kredi Kartı Borç Sorgulama', 2);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Kredi Kartı Şifre İşlemleri', 2);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Banka Kartı Sorunları', 2);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Taksitli Nakit Avans', 2);

SELECT Id FROM Kategoriler WHERE Ad = 'Para Transferleri ve Ödemeler';
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Havale/EFT Sorunları', 3);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('FAST İşlemleri', 3);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('SWIFT İşlemleri', 3);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Fatura Otomatik Ödeme Talimatı', 3);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Fatura Hatası Bildirimi', 3);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Vergi Ödemeleri Sorunları', 3);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('QR Kod ile İşlem Sorunları', 3);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Kira Ödemesi Sorunları', 3);

SELECT Id FROM Kategoriler WHERE Ad = 'Dijital Bankacılık Hizmetleri';
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Mobil Bankacılık Uygulama Sorunları', 4);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('İnternet Bankacılığı Giriş Problemi', 4);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Şifre Oluşturma/Unutma (Dijital Kanal)', 4);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Güvenlik Doğrulama Sorunları (SMS gelmiyor)', 4);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Dijital Kanallardan İşlem Hatası', 4);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Biometrik Giriş (Parmak İzi, Yüz Tanıma) Sorunları', 4);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Push Bildirim Ayarları', 4);

SELECT Id FROM Kategoriler WHERE Ad = 'Yatırım ve Fon İşlemleri';
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Hisse Senedi İşlemleri', 5);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Forex İşlemleri', 5);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Fon İşlemleri', 5);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Varant İşlemleri', 5);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Yatırım Hesabı Açma/Kapatma', 5);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Piyasa Bilgileri Talebi', 5);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Altın/Gümüş Hesabı İşlemleri', 5);

SELECT Id FROM Kategoriler WHERE Ad = 'Sigorta ve Emeklilik';
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('BES Başvurusu', 6);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('BES Fon Değişikliği', 6);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('BES Katkı Payı Değişikliği', 6);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Sigorta Poliçe Bilgileri Talebi', 6);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Sigorta Hasar Bildirimi', 6);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Ferdi Kaza Sigortası', 6);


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




