CREATE TABLE Cozumler (
    Id INT PRIMARY KEY IDENTITY(1,1), -- Otomatik artan benzersiz kimlik
    Baslik NVARCHAR(200) NOT NULL,    -- Çözümün başlığı (örn: "Şifre Sıfırlama Adımları")
    Aciklama NVARCHAR(MAX) NOT NULL   -- Çözümün detaylı açıklaması
);

CREATE TABLE TalepCozumleri (
    TalepId INT NOT NULL,  -- Talepler tablosundaki talep ID'si
    CozumId INT NOT NULL,  -- Cozumler tablosundaki çözüm ID'si
    PRIMARY KEY (TalepId, CozumId), -- Bileşik anahtar

    -- Foreign Key kısıtlamaları
    FOREIGN KEY (TalepId) REFERENCES Talepler(Id) ON DELETE CASCADE,
    FOREIGN KEY (CozumId) REFERENCES Cozumler(Id) ON DELETE CASCADE
);
