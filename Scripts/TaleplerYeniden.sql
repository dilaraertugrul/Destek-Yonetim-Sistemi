DROP TABLE Talepler

CREATE TABLE Talepler(
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Baslik NVARCHAR(MAX) NOT NULL,
    Aciklama NVARCHAR(MAX) NOT NULL,
    DosyaYolu NVARCHAR(MAX) NULL,
    KullaniciId INT NOT NULL,
    Tarih DATETIME2(7) NOT NULL,
    KategoriId INT NOT NULL,
    CONSTRAINT FK_Talepler_Kategoriler FOREIGN KEY (KategoriId) REFERENCES dbo.Kategoriler (Id)
);