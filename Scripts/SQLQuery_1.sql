CREATE TABLE Kategoriler (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Ad NVARCHAR(100) NOT NULL,
    UstKategoriId INT NULL,
    FOREIGN KEY (UstKategoriId) REFERENCES Kategoriler(Id)
);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Kredi Kartı', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('İnternet Bankacılığı', NULL);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Banka Kartı', NULL);

-- Kredi Kartı alt kategorileri 
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Şifre Hatası', 1);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Limit Sorunu', 1);

-- İnternet Bankacılığı alt kategorileri 
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Giriş Sorunu', 2);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('SMS Gelmiyor', 2);

-- Banka Kartı alt kategorileri 
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Kart Şifresi Unutuldu', 3);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('ATM Kartı Yutma', 3);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Temassız İşlem Sorunu', 3);
INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES ('Kart Basımı Gecikmesi', 3);


SELECT * FROM Kategoriler;

SELECT Id, Ad, UstKategoriId FROM Kategoriler;

